// Friends presence in one script: come online, watch your friends, say where you are, go offline.
//
// Add it to a GameObject once the player is signed in, assign the config, give it the realtime client your
// game already connects with (TokenProvider, never an API key in a build) and the player's personaKey.
using System.Collections;
using System.Collections.Generic;
using OddSockets.Unity;
using TygaZen.Graph;
using TygaZen.Identity;
using TygaZen.Presence;
using UnityEngine;

// Inside namespace TygaZen.* for the reason MinimalHookIn.cs states (BUG-2026-1110-0028).
namespace TygaZen.Samples
{
public class PresenceOverOddSockets : MonoBehaviour
{
    public GameCenterConfig config;
    public OddSocketsClient realtime;
    [Tooltip("The signed-in player's personaKey. It must be the identity the realtime player token carries.")]
    public string personaKey;
    [Tooltip("lobbyChannel from the game center's presence token answer, as your backend handed it over. Joining it is what counts this player as online in your title. Empty = not counted.")]
    public string lobbyChannel;

    public PresenceSession Session { get; private set; }
    OddSocketsPresenceTransport transport;

    IEnumerator Start()
    {
        transport = new OddSocketsPresenceTransport(realtime);

        PresenceResult started = null;
        yield return new PresenceClient(config).Start(new PresenceOptions { me = personaKey, client = transport, lobbyChannel = lobbyChannel }, (ok, r) => started = r);
        if (!started.ok)
        {
            // Show this. "presence-not-configured" and "identity-mismatch" are set-up faults, not "no friends online".
            Debug.LogWarning("presence did not start: " + started.error + " " + started.detail);
            yield break;
        }
        Session = started.session;
        if (!Session.Lobby.joined) Debug.LogWarning("not in the title's lobby, so not counted as online: " + Session.Lobby.error + " " + Session.Lobby.detail);
        Session.On(friend => Debug.Log(friend.personaKey + (friend.online ? " is " + friend.status + (friend.joinable ? " (joinable: " + friend.roomId + ")" : "") : " went offline")));

        // Who to watch is the game center's answer, not this module's. It comes a page at a time: keep asking
        // while there is a nextCursor, or a player with more friends than one page watches only the first.
        var friends = new List<string>();
        var graph = new GraphClient(config);
        string cursor = null;
        bool more = true;
        while (more)
        {
            more = false;
            yield return graph.Friends(personaKey, (ok, list) =>
            {
                if (!ok) { Debug.LogWarning("could not read friends: " + graph.LastError); return; }
                if (list.items != null) foreach (var member in list.items) friends.Add(member.personaKey);
                cursor = list.nextCursor; more = list.HasMore;
            }, 0, cursor);
        }
        yield return Session.Watch(friends, (ok, r) =>
        {
            foreach (var f in r.failed) Debug.LogWarning("could not watch " + f.personaKey + ": " + f.error + " " + f.detail);
        });
    }

    /// <summary>Call from your game when the player enters or leaves a room a friend could join.</summary>
    public void Say(string status, string roomId = null, bool joinable = false)
    {
        if (Session != null) StartCoroutine(Session.SetStatus(new PresenceStatus { status = status, roomId = roomId, joinable = joinable }));
    }

    /// <summary>Call when the player signs out. Leaving is what tells friends this player is offline.</summary>
    public void GoOffline()
    {
        if (Session == null) return;
        var leaving = Session; Session = null;
        // The first step sends ONE leave: this player's own channel, the one that tells friends. The watched
        // channels follow as each leave is answered, and nothing here waits for them. If the object is being
        // destroyed with the app, only that first leave is sure to go; closing the connection covers the rest.
        leaving.Stop().MoveNext();
        if (transport != null) transport.Detach();
    }

    void OnDestroy() { GoOffline(); }
}
}
