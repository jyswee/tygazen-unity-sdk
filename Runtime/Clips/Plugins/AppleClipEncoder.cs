using System;
using System.Runtime.InteropServices;
using System.Text;
using TygaZen.Clips.Internal;
using UnityEngine;
using UnityEngine.Scripting;
[assembly: AlwaysLinkAssembly]
namespace TygaZen.Clips.Apple
{
    [Preserve]
    internal sealed class AppleClipEncoder : IClipEncoder
    {
        [Preserve]
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Announce()
        {
            var p = Application.platform;
            if (p == RuntimePlatform.IPhonePlayer || p == RuntimePlatform.OSXPlayer || p == RuntimePlatform.OSXEditor)
                ClipEncoders.Register("apple", () => new AppleClipEncoder());
        }
#if UNITY_IOS && !UNITY_EDITOR
        const string Lib = "__Internal";
#else
        const string Lib = "TygaZenClipRecorder";
#endif
        [DllImport(Lib)] static extern int tzclip_start(int width, int height, int fps, int keepSeconds, int bitrate);
        [DllImport(Lib)] static extern void tzclip_stop();
        [DllImport(Lib)] static extern double tzclip_now();
        [DllImport(Lib)] static extern int tzclip_push_frame(IntPtr rgba, int stride, int flip);
        [DllImport(Lib)] static extern void tzclip_push_audio(float[] samples, int frames, int channels, int sampleRate);
        [DllImport(Lib)] static extern int tzclip_save(double start, double duration, [MarshalAs(UnmanagedType.LPUTF8Str)] string path);
        [DllImport(Lib)] static extern int tzclip_job(int job);
        [DllImport(Lib)] static extern int tzclip_error(byte[] into, int size);
        public bool Start(int width, int height, int fps, int keepSeconds, int bitrate) =>
            tzclip_start(width, height, fps, keepSeconds, bitrate) == 1;
        public void Stop() => tzclip_stop();
        public double Now => tzclip_now();
        public void PushFrame(IntPtr rgba, int stride, bool flip) => tzclip_push_frame(rgba, stride, flip ? 1 : 0);
        public void PushAudio(float[] samples, int frames, int channels, int sampleRate) =>
            tzclip_push_audio(samples, frames, channels, sampleRate);
        public int Save(double start, double duration, string path) => tzclip_save(start, duration, path);
        public int Job(int job) => tzclip_job(job);
        public string Error
        {
            get
            {
                var b = new byte[512];
                int n = tzclip_error(b, b.Length);
                return Encoding.UTF8.GetString(b, 0, Math.Max(0, Math.Min(n, b.Length)));
            }
        }
    }
}
