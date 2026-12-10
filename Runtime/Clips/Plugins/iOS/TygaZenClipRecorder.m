#import <Foundation/Foundation.h>
#import <AVFoundation/AVFoundation.h>
#import <VideoToolbox/VideoToolbox.h>
#import <CoreMedia/CoreMedia.h>
#import <CoreVideo/CoreVideo.h>
#import <QuartzCore/QuartzCore.h>
#import <Accelerate/Accelerate.h>
#include <unistd.h>
#define TZ_EXPORT __attribute__((visibility("default")))
static const int32_t kScale = 90000;
@interface TZAudioChunk : NSObject
@property (nonatomic) double pts;
@property (nonatomic) int frames;
@property (nonatomic, strong) NSData *pcm;
@end
@implementation TZAudioChunk
@end
static NSLock *gLock;
static VTCompressionSessionRef gSession;
static NSMutableArray *gVideo;
static NSMutableArray<TZAudioChunk *> *gAudio;
static NSMutableDictionary<NSNumber *, NSNumber *> *gJobs;
static NSString *gError = @"";
static int gWidth, gHeight, gFps, gKeep, gNextJob;
static int gAudioRate, gAudioChannels;
static double gT0, gAudioNext;
static BOOL gRunning;
static void tz_init(void) {
    static dispatch_once_t once;
    dispatch_once(&once, ^{
        gLock = [NSLock new];
        gVideo = [NSMutableArray new];
        gAudio = [NSMutableArray new];
        gJobs = [NSMutableDictionary new];
    });
}
static void tz_fail(NSString *message) {
    [gLock lock]; gError = [message copy]; [gLock unlock];
}
static double tz_pts(CMSampleBufferRef sb) {
    return CMTimeGetSeconds(CMSampleBufferGetPresentationTimeStamp(sb));
}
static BOOL tz_is_key(CMSampleBufferRef sb) {
    CFArrayRef a = CMSampleBufferGetSampleAttachmentsArray(sb, false);
    if (!a || CFArrayGetCount(a) == 0) return YES;
    CFDictionaryRef d = CFArrayGetValueAtIndex(a, 0);
    CFBooleanRef notSync = CFDictionaryGetValue(d, kCMSampleAttachmentKey_NotSync);
    return !(notSync && CFBooleanGetValue(notSync));
}
TZ_EXPORT double tzclip_now(void) { return gRunning ? CACurrentMediaTime() - gT0 : 0; }
static void tz_trim(double now) {
    double oldest = now - gKeep - 1.0;
    for (;;) {
        NSUInteger next = NSNotFound;
        for (NSUInteger i = 1; i < gVideo.count; i++) {
            if (tz_is_key((__bridge CMSampleBufferRef)gVideo[i])) { next = i; break; }
        }
        if (next == NSNotFound) break;
        if (tz_pts((__bridge CMSampleBufferRef)gVideo[next]) > oldest) break;
        [gVideo removeObjectsInRange:NSMakeRange(0, next)];
    }
    while (gAudio.count && gAudio[0].pts < oldest - 1.0) [gAudio removeObjectAtIndex:0];
}
static void tz_encoded(void *refcon, void *frameRefcon, OSStatus status, VTEncodeInfoFlags flags, CMSampleBufferRef sb) {
    if (status != noErr || !sb || !CMSampleBufferDataIsReady(sb)) return;
    [gLock lock];
    if (gRunning) {
        [gVideo addObject:(__bridge id)sb];
        tz_trim(CACurrentMediaTime() - gT0);
    }
    [gLock unlock];
}
TZ_EXPORT void tzclip_stop(void) {
    tz_init();
    [gLock lock];
    gRunning = NO;
    VTCompressionSessionRef s = gSession;
    gSession = NULL;
    [gVideo removeAllObjects];
    [gAudio removeAllObjects];
    [gLock unlock];
    if (s) { VTCompressionSessionInvalidate(s); CFRelease(s); }
}
TZ_EXPORT int tzclip_start(int width, int height, int fps, int keepSeconds, int bitrate) {
    tz_init();
    tzclip_stop();
    if (width < 16 || height < 16 || (width & 1) || (height & 1) || fps < 1 || keepSeconds < 1) {
        tz_fail(@"bad recorder size, rate or length"); return 0;
    }
    NSDictionary *source = @{ (id)kCVPixelBufferPixelFormatTypeKey: @(kCVPixelFormatType_32BGRA),
                              (id)kCVPixelBufferWidthKey: @(width), (id)kCVPixelBufferHeightKey: @(height),
                              (id)kCVPixelBufferIOSurfacePropertiesKey: @{} };
    VTCompressionSessionRef s = NULL;
    OSStatus st = VTCompressionSessionCreate(NULL, width, height, kCMVideoCodecType_H264, NULL,
                                             (__bridge CFDictionaryRef)source, NULL, tz_encoded, NULL, &s);
    if (st != noErr || !s) { tz_fail([NSString stringWithFormat:@"no H.264 encoder (%d)", (int)st]); return 0; }
    VTSessionSetProperty(s, kVTCompressionPropertyKey_RealTime, kCFBooleanTrue);
    VTSessionSetProperty(s, kVTCompressionPropertyKey_AllowFrameReordering, kCFBooleanFalse);
    VTSessionSetProperty(s, kVTCompressionPropertyKey_ProfileLevel, kVTProfileLevel_H264_High_AutoLevel);
    VTSessionSetProperty(s, kVTCompressionPropertyKey_MaxKeyFrameIntervalDuration, (__bridge CFTypeRef)@(1.0));
    VTSessionSetProperty(s, kVTCompressionPropertyKey_ExpectedFrameRate, (__bridge CFTypeRef)@(fps));
    VTSessionSetProperty(s, kVTCompressionPropertyKey_AverageBitRate, (__bridge CFTypeRef)@(bitrate));
    VTCompressionSessionPrepareToEncodeFrames(s);
    [gLock lock];
    gSession = s; gWidth = width; gHeight = height; gFps = fps; gKeep = keepSeconds;
    gAudioRate = 0; gAudioChannels = 0; gAudioNext = 0;
    gT0 = CACurrentMediaTime(); gError = @""; gRunning = YES;
    [gLock unlock];
    return 1;
}
TZ_EXPORT int tzclip_push_frame(const uint8_t *rgba, int stride, int flip) {
    if (!gRunning || !rgba) return 0;
    VTCompressionSessionRef s = gSession;
    CVPixelBufferPoolRef pool = VTCompressionSessionGetPixelBufferPool(s);
    CVPixelBufferRef pb = NULL;
    if (!pool || CVPixelBufferPoolCreatePixelBuffer(NULL, pool, &pb) != kCVReturnSuccess || !pb) return 0;
    CVPixelBufferLockBaseAddress(pb, 0);
    uint8_t *dst = CVPixelBufferGetBaseAddress(pb);
    size_t dstStride = CVPixelBufferGetBytesPerRow(pb);
    const uint8_t toBGRA[4] = {2, 1, 0, 3};
    for (int y = 0; y < gHeight; y++) {
        vImage_Buffer from = { (void *)(rgba + (size_t)(flip ? gHeight - 1 - y : y) * stride), 1, (vImagePixelCount)gWidth, (size_t)stride };
        vImage_Buffer to = { dst + (size_t)y * dstStride, 1, (vImagePixelCount)gWidth, dstStride };
        vImagePermuteChannels_ARGB8888(&from, &to, toBGRA, kvImageNoFlags);
    }
    CVPixelBufferUnlockBaseAddress(pb, 0);
    CMTime pts = CMTimeMakeWithSeconds(CACurrentMediaTime() - gT0, kScale);
    OSStatus st = VTCompressionSessionEncodeFrame(s, pb, pts, CMTimeMake(kScale / gFps, kScale), NULL, NULL, NULL);
    CVPixelBufferRelease(pb);
    return st == noErr;
}
TZ_EXPORT void tzclip_push_audio(const float *samples, int frames, int channels, int sampleRate) {
    if (!gRunning || !samples || frames <= 0 || channels <= 0 || sampleRate <= 0) return;
    double now = CACurrentMediaTime() - gT0, length = (double)frames / sampleRate;
    TZAudioChunk *c = [TZAudioChunk new];
    c.frames = frames;
    c.pcm = [NSData dataWithBytes:samples length:(NSUInteger)frames * channels * sizeof(float)];
    [gLock lock];
    if (gAudioRate != sampleRate || gAudioChannels != channels) {
        [gAudio removeAllObjects];
        gAudioRate = sampleRate; gAudioChannels = channels; gAudioNext = now - length;
    }
    if (fabs(gAudioNext - (now - length)) > 0.25) gAudioNext = now - length;
    c.pts = gAudioNext;
    gAudioNext += length;
    [gAudio addObject:c];
    [gLock unlock];
}
static CMSampleBufferRef tz_audio_buffer(TZAudioChunk *c, int rate, int channels) CF_RETURNS_RETAINED {
    AudioStreamBasicDescription d = {0};
    d.mSampleRate = rate; d.mFormatID = kAudioFormatLinearPCM;
    d.mFormatFlags = kAudioFormatFlagIsFloat | kAudioFormatFlagIsPacked;
    d.mChannelsPerFrame = (UInt32)channels; d.mBitsPerChannel = 32;
    d.mBytesPerFrame = (UInt32)(channels * 4); d.mBytesPerPacket = d.mBytesPerFrame; d.mFramesPerPacket = 1;
    CMAudioFormatDescriptionRef fmt = NULL;
    if (CMAudioFormatDescriptionCreate(NULL, &d, 0, NULL, 0, NULL, NULL, &fmt) != noErr) return NULL;
    CMBlockBufferRef bb = NULL;
    CMSampleBufferRef sb = NULL;
    if (CMBlockBufferCreateWithMemoryBlock(NULL, NULL, c.pcm.length, NULL, NULL, 0, c.pcm.length,
                                           kCMBlockBufferAssureMemoryNowFlag, &bb) == noErr &&
        CMBlockBufferReplaceDataBytes(c.pcm.bytes, bb, 0, c.pcm.length) == noErr) {
        CMAudioSampleBufferCreateReadyWithPacketDescriptions(NULL, bb, fmt, c.frames,
            CMTimeMakeWithSeconds(c.pts, rate), NULL, &sb);
    }
    if (bb) CFRelease(bb);
    CFRelease(fmt);
    return sb;
}
static NSString *tz_write(double start, double duration, NSString *path) {
    double end = start + duration;
    NSMutableArray *video = [NSMutableArray new];
    NSMutableArray<TZAudioChunk *> *audio = [NSMutableArray new];
    int rate, channels;
    [gLock lock];
    NSUInteger first = NSNotFound;
    for (NSUInteger i = 0; i < gVideo.count; i++) {
        CMSampleBufferRef sb = (__bridge CMSampleBufferRef)gVideo[i];
        if (!tz_is_key(sb)) continue;
        if (first == NSNotFound || tz_pts(sb) <= start) first = i;
        if (tz_pts(sb) > start) break;
    }
    for (NSUInteger i = first; i != NSNotFound && i < gVideo.count; i++) {
        if (tz_pts((__bridge CMSampleBufferRef)gVideo[i]) > end) break;
        [video addObject:gVideo[i]];
    }
    rate = gAudioRate; channels = gAudioChannels;
    double from = video.count ? tz_pts((__bridge CMSampleBufferRef)video[0]) : 0;
    for (TZAudioChunk *c in gAudio) if (c.pts >= from && c.pts < end) [audio addObject:c];
    [gLock unlock];
    if (video.count < 2) return @"nothing to keep: no pictures were recorded in that window";
    [[NSFileManager defaultManager] removeItemAtPath:path error:nil];
    NSError *err = nil;
    AVAssetWriter *writer = [AVAssetWriter assetWriterWithURL:[NSURL fileURLWithPath:path] fileType:AVFileTypeMPEG4 error:&err];
    if (!writer) return err.localizedDescription ?: @"cannot open the clip file";
    writer.shouldOptimizeForNetworkUse = YES;
    CMSampleBufferRef head = (__bridge CMSampleBufferRef)video[0];
    AVAssetWriterInput *vin = [AVAssetWriterInput assetWriterInputWithMediaType:AVMediaTypeVideo outputSettings:nil
                                                               sourceFormatHint:CMSampleBufferGetFormatDescription(head)];
    vin.expectsMediaDataInRealTime = NO;
    [writer addInput:vin];
    AVAssetWriterInput *ain = nil;
    if (audio.count && rate > 0 && channels > 0) {
        AudioChannelLayout layout = {0};
        layout.mChannelLayoutTag = channels == 1 ? kAudioChannelLayoutTag_Mono : kAudioChannelLayoutTag_Stereo;
        NSMutableDictionary *as = [@{ AVFormatIDKey: @(kAudioFormatMPEG4AAC), AVSampleRateKey: @(rate),
                                      AVNumberOfChannelsKey: @(channels), AVEncoderBitRateKey: @(channels == 1 ? 96000 : 160000) } mutableCopy];
        if (channels <= 2) as[AVChannelLayoutKey] = [NSData dataWithBytes:&layout length:sizeof(layout)];
        if (channels <= 2 && [writer canApplyOutputSettings:as forMediaType:AVMediaTypeAudio]) {
            ain = [AVAssetWriterInput assetWriterInputWithMediaType:AVMediaTypeAudio outputSettings:as];
            ain.expectsMediaDataInRealTime = NO;
            [writer addInput:ain];
        }
    }
    if (![writer startWriting]) return writer.error.localizedDescription ?: @"cannot start the clip file";
    [writer startSessionAtSourceTime:CMSampleBufferGetPresentationTimeStamp(head)];
    dispatch_group_t feeding = dispatch_group_create();
    __block BOOL broke = NO;
    __block NSUInteger v = 0, a = 0;
    dispatch_group_enter(feeding);
    [vin requestMediaDataWhenReadyOnQueue:dispatch_queue_create("tygazen.clip.video", NULL) usingBlock:^{
        while (vin.readyForMoreMediaData) {
            if (v >= video.count || broke) { [vin markAsFinished]; dispatch_group_leave(feeding); return; }
            if (![vin appendSampleBuffer:(__bridge CMSampleBufferRef)video[v++]]) broke = YES;
        }
    }];
    if (ain) {
        dispatch_group_enter(feeding);
        [ain requestMediaDataWhenReadyOnQueue:dispatch_queue_create("tygazen.clip.audio", NULL) usingBlock:^{
            while (ain.readyForMoreMediaData) {
                if (a >= audio.count || broke) { [ain markAsFinished]; dispatch_group_leave(feeding); return; }
                CMSampleBufferRef ab = tz_audio_buffer(audio[a++], rate, channels);
                if (!ab) continue;
                if (![ain appendSampleBuffer:ab]) broke = YES;
                CFRelease(ab);
            }
        }];
    }
    if (dispatch_group_wait(feeding, dispatch_time(DISPATCH_TIME_NOW, 20 * NSEC_PER_SEC)) != 0 || broke) {
        [writer cancelWriting];
        return writer.error.localizedDescription ?: @"the clip could not be written";
    }
    double last = tz_pts((__bridge CMSampleBufferRef)video.lastObject);
    [writer endSessionAtSourceTime:CMTimeMakeWithSeconds(last + 1.0 / gFps, kScale)];
    dispatch_semaphore_t done = dispatch_semaphore_create(0);
    [writer finishWritingWithCompletionHandler:^{ dispatch_semaphore_signal(done); }];
    dispatch_semaphore_wait(done, dispatch_time(DISPATCH_TIME_NOW, 20 * NSEC_PER_SEC));
    if (writer.status != AVAssetWriterStatusCompleted) return writer.error.localizedDescription ?: @"the clip file did not finish";
    return nil;
}
TZ_EXPORT int tzclip_save(double start, double duration, const char *path) {
    tz_init();
    if (!gRunning || !path) { tz_fail(@"the recorder is not running"); return 0; }
    NSString *p = [NSString stringWithUTF8String:path];
    [gLock lock];
    int job = ++gNextJob;
    gJobs[@(job)] = @0;
    [gLock unlock];
    dispatch_async(dispatch_get_global_queue(QOS_CLASS_UTILITY, 0), ^{
        @autoreleasepool {
            NSString *problem = tz_write(start, duration, p);
            [gLock lock];
            if (problem) gError = [problem copy];
            gJobs[@(job)] = problem ? @(-1) : @1;
            [gLock unlock];
        }
    });
    return job;
}
TZ_EXPORT int tzclip_job(int job) {
    tz_init();
    [gLock lock];
    NSNumber *n = gJobs[@(job)];
    int state = n ? n.intValue : -1;
    if (state != 0) [gJobs removeObjectForKey:@(job)];
    [gLock unlock];
    return state;
}
TZ_EXPORT int tzclip_error(char *into, int size) {
    tz_init();
    if (!into || size < 1) return 0;
    [gLock lock];
    const char *s = gError.UTF8String ?: "";
    strlcpy(into, s, (size_t)size);
    [gLock unlock];
    return (int)strlen(into);
}
