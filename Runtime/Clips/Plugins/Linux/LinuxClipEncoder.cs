using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using TygaZen.Clips.Internal;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;
using Debug = UnityEngine.Debug;
[assembly: AlwaysLinkAssembly]
namespace TygaZen.Clips.Linux
{
    [Preserve]
    public sealed class LinuxClipEncoder : IClipEncoder, IClipEncoderLive
    {
        public const string Credit = "Linux clip recorder contributed by the Nitro Renegade team";
        static string Ffmpeg;
        static volatile bool Quitting;
        [Preserve]
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Announce()
        {
            Quitting = false;
            if (Application.platform != RuntimePlatform.LinuxPlayer) return;
            Ffmpeg = Find("ffmpeg");
            if (Ffmpeg == null) { Debug.Log("[Tygazen] Linux clip recorder unavailable: no ffmpeg on PATH"); return; }
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;
            ClipEncoders.Register("linux-ffmpeg", () => new LinuxClipEncoder());
        }
        static void OnQuitting() => Quitting = true;
        static string Find(string exe)
        {
            foreach (var d in (Environment.GetEnvironmentVariable("PATH") ?? "/usr/bin").Split(':'))
                try { var f = Path.Combine(d, exe); if (File.Exists(f)) return f; } catch { }
            return null;
        }
        struct Pic { public double t; public byte[] jpg; }
        struct Raw { public double t; public byte[] rgba; }
        struct Snd { public double t; public float[] pcm; }
        readonly object gate = new object();
        readonly List<Pic> pics = new List<Pic>();
        readonly List<Snd> snd = new List<Snd>();
        readonly Queue<Raw> todo = new Queue<Raw>();
        readonly Stack<byte[]> pool = new Stack<byte[]>();
        readonly Dictionary<int, int> jobs = new Dictionary<int, int>();
        readonly HashSet<Process> writers = new HashSet<Process>();
        readonly Stopwatch clock = new Stopwatch();
        Thread worker; volatile bool running;
        int w, h, fps, keep, bitrate, nextJob, rate, channels, saving;
        string error = "";
        public int Dropped, Pushed, Sounds; double lastSay;
        bool Gone => !running || Quitting;
        public bool Start(int width, int height, int fps, int keepSeconds, int bitrate)
        {
            if (width < 16 || height < 16 || fps < 1 || keepSeconds < 1) { error = "bad recorder size, rate or length"; return false; }
            w = width; h = height; this.fps = fps; keep = keepSeconds; this.bitrate = bitrate;
            clock.Restart(); running = true;
            worker = new Thread(Encode) { IsBackground = true, Name = "TygaZenClipJpeg", Priority = System.Threading.ThreadPriority.BelowNormal };
            worker.Start();
            Debug.Log("[Tygazen] Linux clip recorder " + w + "x" + h + " @" + fps + " keep " + keep + " s");
            return true;
        }
        public void Stop()
        {
            if (!running) return;
            running = false;
            lock (gate)
            {
                Monitor.PulseAll(gate);
                foreach (var p in writers) { try { if (!p.HasExited) p.Kill(); } catch (Exception) { } }
            }
        }
        public double Now => running ? clock.Elapsed.TotalSeconds : 0;
        public string Live
        {
            get
            {
                var t = worker;
                int ff; lock (gate) ff = writers.Count;
                return "jpeg-thread=" + (t != null && t.IsAlive ? "alive" : "gone") + " saves=" + Volatile.Read(ref saving) + " ffmpeg=" + ff;
            }
        }
        public void PushFrame(IntPtr rgba, int stride, bool flip)
        {
            if (!running || rgba == IntPtr.Zero) return;
            if (++Pushed == 1) Debug.Log("[Tygazen] Linux clip recorder: first frame (stride " + stride + ", flip " + flip + ")");
            if (Now - lastSay > 15) { lastSay = Now; Debug.Log("[Tygazen] Linux clip recorder: frames " + Pushed + " kept " + pics.Count + " dropped " + Dropped + " audio chunks " + Sounds); }
            int row = w * 4; byte[] buf;
            lock (gate)
            {
                if (todo.Count >= 6) { Dropped++; return; }
                buf = pool.Count > 0 ? pool.Pop() : null;
            }
            if (buf == null || buf.Length != row * h) buf = new byte[row * h];
            for (int y = 0; y < h; y++)
                Marshal.Copy(rgba + (flip ? y : h - 1 - y) * stride, buf, y * row, row);
            lock (gate) { todo.Enqueue(new Raw { t = Now, rgba = buf }); Monitor.Pulse(gate); }
        }
        public void PushAudio(float[] samples, int frames, int channels, int sampleRate)
        {
            if (!running || samples == null || frames <= 0 || channels <= 0 || sampleRate <= 0) return;
            Sounds++;
            var c = new float[frames * channels]; Array.Copy(samples, c, c.Length);
            lock (gate)
            {
                rate = sampleRate; this.channels = channels;
                snd.Add(new Snd { t = Now - (double)frames / sampleRate, pcm = c });
                double oldest = Now - keep - 1.0; int n = 0; while (n < snd.Count && snd[n].t < oldest) n++;
                if (n > 0) snd.RemoveRange(0, n);
            }
        }
        void Encode()
        {
            while (!Gone)
            {
                Raw r;
                lock (gate) { while (!Gone && todo.Count == 0) Monitor.Wait(gate, 500); if (Gone) return; r = todo.Dequeue(); }
                byte[] jpg = null;
                try { jpg = ImageConversion.EncodeArrayToJPG(r.rgba, GraphicsFormat.R8G8B8A8_UNorm, (uint)w, (uint)h, 0, 85); }
                catch (Exception e) { error = "jpeg: " + e.Message; }
                lock (gate)
                {
                    pool.Push(r.rgba);
                    if (jpg != null) pics.Add(new Pic { t = r.t, jpg = jpg });
                    double oldest = r.t - keep - 1.0; int n = 0; while (n < pics.Count && pics[n].t < oldest) n++;
                    if (n > 0) pics.RemoveRange(0, n);
                }
            }
        }
        public int Save(double start, double duration, string path)
        {
            if (Gone || string.IsNullOrEmpty(path)) { error = "the recorder is not running"; return 0; }
            int job; lock (gate) { job = ++nextJob; jobs[job] = 0; }
            Debug.Log("[Tygazen] Linux clip recorder: save job " + job + " window " + start.ToString("0.0") + "+" + duration.ToString("0.0") + " (now " + Now.ToString("0.0") + ") -> " + Path.GetFileName(path));
            double end = start + duration;
            Interlocked.Increment(ref saving);
            ThreadPool.QueueUserWorkItem(_ =>
            {
                string problem;
                try
                {
                    for (int i = 0; i < 100 && !Gone && Now < end + 0.2; i++) Thread.Sleep(100);
                    problem = Gone ? "the recorder stopped before the save" : Write(start, end, path);
                }
                catch (Exception e) { problem = "the clip could not be written: " + e.Message; }
                finally { Interlocked.Decrement(ref saving); }
                lock (gate) { if (problem != null) error = problem; jobs[job] = problem == null ? 1 : -1; }
                if (problem != null) { try { File.Delete(path); } catch (Exception) { } }
                if (!Quitting) Debug.Log("[Tygazen] Linux clip recorder job " + job + (problem == null ? " saved " + new FileInfo(path).Length / 1024 + " KB" : " failed: " + problem));
            });
            return job;
        }
        string Write(double start, double end, string path)
        {
            List<Pic> v; List<Snd> a; int r, ch;
            lock (gate) { v = pics.FindAll(p => p.t >= start && p.t <= end); a = snd.FindAll(s => s.t >= start && s.t < end); r = rate; ch = channels; }
            if (v.Count < 2) return "nothing to keep: no pictures were recorded in that window";
            string dir = Path.Combine(Path.GetTempPath(), "tygazen-linuxclip-" + Guid.NewGuid().ToString("N").Substring(0, 8));
            try
            {
                Directory.CreateDirectory(dir);
                var list = new System.Text.StringBuilder();
                for (int i = 0; i < v.Count; i++)
                {
                    if (Gone) return "the recorder stopped before the save";
                    string f = Path.Combine(dir, i.ToString("D5") + ".jpg"); File.WriteAllBytes(f, v[i].jpg);
                    double d = i + 1 < v.Count ? v[i + 1].t - v[i].t : 1.0 / fps;
                    list.Append("file '").Append(f).Append("'\nduration ").Append(Math.Max(0.001, d).ToString("0.######", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
                }
                list.Append("file '").Append(Path.Combine(dir, (v.Count - 1).ToString("D5") + ".jpg")).Append("'\n");
                File.WriteAllText(Path.Combine(dir, "list.txt"), list.ToString());
                string audioArgs = "", map = "-map 0:v";
                if (a.Count > 0 && r > 0 && ch > 0)
                {
                    using (var fs = File.Create(Path.Combine(dir, "a.f32")))
                    using (var bw = new BinaryWriter(fs)) foreach (var s in a) foreach (var x in s.pcm) bw.Write(x);
                    double off = a[0].t - v[0].t;
                    audioArgs = "-itsoffset " + off.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + " -f f32le -ar " + r + " -ac " + ch + " -i \"" + Path.Combine(dir, "a.f32") + "\" ";
                    map = "-map 0:v -map 1:a -c:a aac -b:a 128k -shortest";
                }
                int kbps = Mathf.Clamp(bitrate > 0 ? bitrate / 1000 : 4000, 1000, 12000);
                string args = "-v error -y -f concat -safe 0 -i \"" + Path.Combine(dir, "list.txt") + "\" " + audioArgs +
                              "-vf \"scale=trunc(iw/2)*2:trunc(ih/2)*2,fps=" + fps + "\" -c:v libx264 -preset veryfast -b:v " + kbps + "k -pix_fmt yuv420p " +
                              map + " -movflags +faststart \"" + path + "\"";
                if (Gone) return "the recorder stopped before the save";
                var pi = new ProcessStartInfo(Ffmpeg, args) { UseShellExecute = false, RedirectStandardError = true, CreateNoWindow = true };
                using (var p = Process.Start(pi))
                {
                    lock (gate) writers.Add(p);
                    try
                    {
                        if (Gone) { try { p.Kill(); } catch { } return "the recorder stopped before the save"; }
                        string err = p.StandardError.ReadToEnd();
                        if (!p.WaitForExit(60000)) { try { p.Kill(); } catch { } return "ffmpeg took too long"; }
                        if (Gone) return "the recorder stopped before the save";
                        if (p.ExitCode != 0) return "ffmpeg " + p.ExitCode + ": " + err.Trim().Split('\n')[0];
                    }
                    finally { lock (gate) writers.Remove(p); }
                }
                return File.Exists(path) && new FileInfo(path).Length > 0 ? null : "the clip file is empty";
            }
            catch (Exception e) { return "the clip could not be written: " + e.Message; }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }
        public int Job(int job)
        {
            lock (gate)
            {
                if (!jobs.TryGetValue(job, out int s)) return -1;
                if (s != 0) jobs.Remove(job);
                return s;
            }
        }
        public string Error { get { lock (gate) return error; } }
    }
}
