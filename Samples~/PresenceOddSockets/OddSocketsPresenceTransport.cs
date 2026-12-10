// The adapter between TygaZen.Presence and the OddSockets realtime client (com.oddsockets.unity 1.1.0 or
// later). TygaZen.Presence references no realtime SDK; this file is the only place the two meet, and it is
// source in your project so it compiles against whichever form of either package you installed.
//
//   var transport = new OddSocketsPresenceTransport(realtimeClient);   // on the main thread
//   yield return new PresenceClient(config).Start(new PresenceOptions { me = personaKey, client = transport }, ...);
//
// THE CLIENT YOU PASS IN IS YOURS. This adapter never creates one and never puts a key in it. In a player
// build the client is initialised with a TokenProvider (your backend exchanges the player's sign-in for a
// short-lived token); the identity in that token is what PresenceOptions.me must be.
//
// 1.1.0 OR LATER, because presence depends on two things earlier versions do not do: after a dropped
// connection the client subscribes its channels again by itself, and it raises OnReconnected once it has.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OddSockets.Unity;
using TygaZen.Presence;
using UnityEngine;

// Inside namespace TygaZen.* for the reason MinimalHookIn.cs states (BUG-2026-1110-0028).
namespace TygaZen.Samples
{
public sealed class OddSocketsPresenceTransport : IPresenceTransport
{
    // ConnectAsync answers at once when a connect is already under way. This is how long Connect waits for
    // that one to land before it answers with the state it found.
    const float ConnectWaitSeconds = 20f;

    readonly OddSocketsClient client;
    readonly SynchronizationContext main;
    readonly int mainThread;
    readonly Dictionary<string, Channel_> channels = new Dictionary<string, Channel_>(StringComparer.Ordinal);

    /// <summary>Construct on Unity's main thread: every answer is delivered on the thread this ran on.</summary>
    public OddSocketsPresenceTransport(OddSocketsClient realtime)
    {
        if (realtime == null) throw new ArgumentNullException(nameof(realtime));
        client = realtime;
        main = SynchronizationContext.Current;
        mainThread = Thread.CurrentThread.ManagedThreadId;
        client.OnReconnected += RaiseReconnected;
    }

    public bool Connected => client != null && client.State == ConnectionState.Connected;
    public string StateName => client == null ? "destroyed" : client.State.ToString().ToLowerInvariant();
    public event Action Reconnected;

    /// <summary>Stop listening to the client. The client itself is left as it is.</summary>
    public void Detach()
    {
        if (client != null) client.OnReconnected -= RaiseReconnected;
    }

    void RaiseReconnected()
    {
        if (main == null || Thread.CurrentThread.ManagedThreadId == mainThread) Reconnected?.Invoke();
        else main.Post(_ => Reconnected?.Invoke(), null);
    }

    public async void Connect(Action<string> done)
    {
        string err = null;
        try
        {
            await client.ConnectAsync();
            float end = Time.realtimeSinceStartup + ConnectWaitSeconds;
            while ((client.State == ConnectionState.Connecting || client.State == ConnectionState.Reconnecting) && Time.realtimeSinceStartup < end)
                await Task.Yield();
        }
        catch (Exception e) { err = Why(e); }
        done(err);
    }

    public IPresenceChannel Channel(string name)
    {
        Channel_ c;
        if (!channels.TryGetValue(name, out c)) channels[name] = c = new Channel_(client.Channel(name));
        return c;
    }

    // ---- one channel -----------------------------------------------------------------------------

    sealed class Channel_ : IPresenceChannel
    {
        readonly OddSocketsChannel ch;
        Action<ChannelMessageData> onMessage;
        Action<ChannelPresenceChangeData> onChange;

        public Channel_(OddSocketsChannel channel) { ch = channel; }

        // The client's own unsubscribe clears message listeners but not presence listeners, and a failed
        // leave clears neither, so both are removed here by hand.
        void DetachHandlers()
        {
            if (onMessage != null) ch.OnMessage -= onMessage;
            if (onChange != null) ch.OnPresenceChange -= onChange;
            onMessage = null; onChange = null;
        }

        public async void Subscribe(bool enablePresence, Action<PresenceWireMessage> message, Action<PresenceWireChange> change, Action<string> done)
        {
            string err = null;
            DetachHandlers();
            var m = onMessage = d => { var x = ToMessage(d); if (x != null) message(x); };
            onChange = d =>
            {
                if (d == null || d.User == null) return;
                change(new PresenceWireChange { action = d.Action, userId = d.User.UserId, joinedAt = Iso(d.User.JoinedAt) });
            };
            ch.OnPresenceChange += onChange;
            try
            {
                // A channel your title already subscribed keeps the options it was subscribed with: if that
                // was without presence, Start answers "identity-mismatch" for this player's own channel.
                await ch.SubscribeAsync(m, new SubscriptionOptions { EnablePresence = enablePresence });
            }
            catch (Exception e) { err = Why(e); DetachHandlers(); }
            done(err);
        }

        public async void Unsubscribe(Action<string> done)
        {
            string err = null;
            DetachHandlers();
            try { await ch.UnsubscribeAsync(); } catch (Exception e) { err = Why(e); }
            done(err);
        }

        public async void Publish(PresenceWireStatus body, Action<string> done)
        {
            string err = null;
            try
            {
                // meta that is not a JSON object is an error here, not a silent null: the caller asked to say it.
                var o = new JObject
                {
                    ["t"] = Text(body.t), ["v"] = body.v, ["status"] = Text(body.status), ["gameId"] = Text(body.gameId),
                    ["roomId"] = Text(body.roomId), ["joinable"] = body.joinable,
                    ["meta"] = string.IsNullOrEmpty(body.metaJson) ? JValue.CreateNull() : ParseObject(body.metaJson),
                };
                await ch.PublishAsync(o);
            }
            catch (Exception e) { err = Why(e); }
            done(err);
        }

        public async void GetPresence(Action<string, PresenceWireOccupant[]> done)
        {
            string err = null; PresenceWireOccupant[] answer = null;
            try
            {
                var roster = await ch.GetPresenceAsync();
                var list = new List<PresenceWireOccupant>();
                if (roster != null && roster.Occupants != null)
                    foreach (var u in roster.Occupants)
                        if (u != null) list.Add(new PresenceWireOccupant { userId = u.UserId, joinedAt = Iso(u.JoinedAt) });
                answer = list.ToArray();
            }
            catch (Exception e) { err = Why(e); }
            done(err, answer);
        }

        public async void GetHistory(int count, Action<string, PresenceWireMessage[]> done)
        {
            string err = null; PresenceWireMessage[] answer = null;
            try
            {
                var history = await ch.GetHistoryAsync(new HistoryOptions { Count = count });
                var list = new List<PresenceWireMessage>();
                if (history != null)
                    foreach (var d in history) { var x = ToMessage(d); if (x != null) list.Add(x); }
                answer = list.ToArray();
            }
            catch (Exception e) { err = Why(e); }
            done(err, answer);
        }
    }

    // ---- the wire, both ways ---------------------------------------------------------------------

    static PresenceWireMessage ToMessage(ChannelMessageData d)
    {
        if (d == null) return null;
        var o = d.Message as JObject;
        return new PresenceWireMessage
        {
            message = o == null ? null : new PresenceWireStatus
            {
                t = Str(o["t"]), v = o["v"] != null && o["v"].Type == JTokenType.Integer ? (int)o["v"] : 0,
                status = Str(o["status"]), gameId = Str(o["gameId"]), roomId = Str(o["roomId"]),
                joinable = o["joinable"] != null && o["joinable"].Type == JTokenType.Boolean && (bool)o["joinable"],
                metaJson = o["meta"] is JObject meta ? meta.ToString(Formatting.None) : null,
            },
            // The sender as the SERVICE stamped it. Never a field of the body, which the sender wrote.
            publisherUserId = d.Publisher != null ? d.Publisher.UserId : null,
            timestamp = Iso(d.Timestamp),
        };
    }

    static string Str(JToken t) => t != null && t.Type == JTokenType.String ? (string)t : null;

    static JToken Text(string v) => v == null ? JValue.CreateNull() : new JValue(v);

    // Dates inside meta stay the text the title wrote.
    static JObject ParseObject(string json)
    {
        using (var reader = new JsonTextReader(new StringReader(json)) { DateParseHandling = DateParseHandling.None })
            return JObject.Load(reader);
    }

    static string Iso(DateTime t)
    {
        if (t == default(DateTime)) return null;
        var utc = t.Kind == DateTimeKind.Local ? t.ToUniversalTime() : DateTime.SpecifyKind(t, DateTimeKind.Utc);
        return utc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
    }

    static string Why(Exception e)
    {
        var inner = e is AggregateException && e.InnerException != null ? e.InnerException : e;
        return string.IsNullOrEmpty(inner.Message) ? inner.GetType().Name : inner.Message;
    }
}
}
