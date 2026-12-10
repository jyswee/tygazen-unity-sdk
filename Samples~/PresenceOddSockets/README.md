# Presence over OddSockets

Which friends are online, in which title, and whether they can be joined: `TygaZen.Presence` on the
OddSockets realtime client your game already uses.

`TygaZen.Presence` references no realtime SDK. It talks to `IPresenceTransport`, and
`OddSocketsPresenceTransport.cs` in this sample is that interface for `com.oddsockets.unity`. It is source in
your project on purpose, so it compiles against whichever form of either package you installed.

## What you need

- `com.oddsockets.unity` **1.1.0 or later**. Earlier versions do not subscribe their channels again after a
  dropped connection and do not say when they are back, and presence depends on both.
  Install line for the Package Manager (Add package from git URL):
  `https://github.com/jyswee/oddsockets-unity-sdk.git#v1.1.0`
- `com.unity.nuget.newtonsoft-json` (the OddSockets package already needs it).
- A realtime client initialised with a **`TokenProvider`**: your backend exchanges the player's sign-in for a
  short-lived token. No API key goes in a build, and this sample never asks for one.

## Hook it in

1. Window > Package Manager > TygaZen SDK > Samples > Import "Presence over OddSockets".
2. If your scripts live in an assembly definition, reference `TygaZen.Identity`, `TygaZen.Extensions`,
   `OddSockets.Unity` and `Newtonsoft.Json.dll` from it.
3. Once the player is signed in, add `PresenceOverOddSockets` to a GameObject and give it the config, the
   realtime client and the player's personaKey.

`PresenceOverOddSockets.cs` is the whole flow in one script: come online, ask `TygaZen.Graph` for the player's
friends, watch them, `Say("in-game", roomId, joinable: true)` when the player enters a room a friend could
join, `GoOffline()` on sign-out.

## `me` must be the identity in the token

`PresenceOptions.me` is the player's personaKey, and it must be the identity your backend put in the realtime
token. `Start` checks: it joins the player's own status channel and looks for `me` there. If the service lists
someone else, it answers `identity-mismatch` and leaves the channel, rather than leaving this player invisible
to every friend.

## Show these, do not swallow them

`Start`, `Watch`, `SetStatus`, `Refresh` and `Stop` answer a `PresenceResult`. When `ok` is false, `error` is
one of:

| `error` | It means |
|---|---|
| `me-required`, `personaKey-required` | The call was made without a personaKey. |
| `presence-not-configured` | No transport was passed as `client`. A set-up fault, not "no friends online". |
| `identity-mismatch` | The realtime token is for someone other than `me` (see above). |
| `transport` | The realtime client refused or timed out; `detail` carries its own words. |
| `stopped` | The session was stopped; start a new one. |

`Watch` answers once for the whole list. Friends it could not watch are in `failed`, each with its own
`error` and `detail`; the others are watched.

## Limits

- **Sign out while the connection is down: disconnect the realtime client too.** `Stop` leaves the status
  channels, and leaving is what tells friends this player is offline. If the connection is down at that moment
  the leave cannot be sent, and a client that reconnects later would join those channels again. Disconnecting
  the client on sign-out closes that.
- **A status channel your own code already subscribed keeps the options it was subscribed with.** If that was
  without presence, `Start` answers `identity-mismatch` for the player's own channel. Leave the status
  channels (`tz:st:` plus a personaKey, unless the game center gave you another prefix) to this module.
- **`meta` must be a JSON object.** `PresenceStatus.metaJson` that is not one is refused with `transport`
  and the previous status stands.
- **One status per Tygazen.** Signed in to two titles at once, the last status published wins.
- **A missed leave is corrected on the next read.** `Refresh` re-reads every watched friend;
  `PresenceOptions.reconcileMs` does it on a timer (off unless you set it: one read per friend each time).
