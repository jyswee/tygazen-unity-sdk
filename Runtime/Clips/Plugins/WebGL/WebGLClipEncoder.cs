using System;
using System.Runtime.InteropServices;
using TygaZen.Clips.Internal;
using UnityEngine;
using UnityEngine.Scripting;
[assembly: AlwaysLinkAssembly]
namespace TygaZen.Clips.WebGL
{
    [Preserve]
    internal sealed class WebGLClipEncoder : IClipEncoder, IClipSelfCapture
    {
        [Preserve]
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Announce()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
                ClipEncoders.Register("webgl", () => new WebGLClipEncoder());
        }
        [DllImport("__Internal")] static extern int TZRec_Start(int fps, int keepSeconds, int bitrate);
        [DllImport("__Internal")] static extern void TZRec_Stop();
        [DllImport("__Internal")] static extern double TZRec_Now();
        [DllImport("__Internal")] static extern int TZRec_Hold(double from, double until);
        [DllImport("__Internal")] static extern int TZRec_Save(double start, double duration, string path);
        [DllImport("__Internal")] static extern int TZRec_Job(int job);
        [DllImport("__Internal")] static extern double TZRec_TrimStart(int job);
        [DllImport("__Internal")] static extern string TZRec_ContentType(int job);
        [DllImport("__Internal")] static extern string TZRec_Error();
        public bool Start(int width, int height, int fps, int keepSeconds, int bitrate) =>
            TZRec_Start(fps, keepSeconds, bitrate) == 1;
        public void Stop() => TZRec_Stop();
        public double Now => TZRec_Now();
        public void PushFrame(IntPtr rgba, int stride, bool flip) { }
        public void PushAudio(float[] samples, int frames, int channels, int sampleRate) { }
        public void Hold(double from, double until) => TZRec_Hold(from, until);
        public int Save(double start, double duration, string path) => TZRec_Save(start, duration, path);
        public int Job(int job) => TZRec_Job(job);
        public double TrimStart(int job) => TZRec_TrimStart(job);
        public string ContentType(int job) => TZRec_ContentType(job) ?? "video/mp4";
        public string Error => TZRec_Error() ?? "";
    }
}
