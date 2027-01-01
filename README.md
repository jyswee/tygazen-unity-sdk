# TYGAZEN™ SDK (`com.tygazen`)

The ONE game-integration surface for the TYGA.GAMES game center at tygazen.com (= community.tyga.games):
native signup, the face/avatar wizard, and clip-moment telemetry. One tygazen (member), one face, every game.
Built for Cropsicles first, consumed by every sister Unity title.

As of 0.2.0 this package is the whole surface: `com.tyga.clips` was absorbed into it (Joe, 2026-10-26) and no longer
ships separately. If you are migrating from it, see MIGRATING below — the one breaking change is that the ingest key
is gone, by design.

TYGAZEN as a system, and the record of the mark: https://github.com/jyswee/tygazen

## Hook in (six lines)

```csharp
TygaZen.Init(config, theme);                            // GameCenterConfig asset (hub URL, title slug) + your look; no key, no backend
TygaZen.Signup.Show(p => Save(p.id, p.handle));        // the 7-step native wizard, themed
TygaZen.Avatar.Get(handle, 128, tex => Draw(tex));     // cached on the content hash, offline for pixel faces
TygaZen.Avatar.Mine();                                  // the signed-in player's own face, held locally after the claim
TygaZen.Avatar.GetMany(handles, 64, map => Draw(map)); // lobby, roster, scoreboard
TygaZen.Events.FaceChanged += h => Redraw(h);
TygaZen.Clips.Track("boss_down", meta);                 // telemetry: the game TELLS the OS a moment happened
TygaZen.Clips.ClipMoment("boss_down", meta);            // the standard clip: 5 s, the moment at second 3
TygaZen.Clips.ClipMoment("boss_down", -3f, 8f, meta);   // your own window: "it started 3s ago, keep 8s"
```

1. Add the package via `Window > Package Manager > + > Add package from git URL`, or in
   `Packages/manifest.json`, always pinned to a tag:
   `"com.tygazen": "https://github.com/jyswee/tygazen-unity-sdk.git#v0.36.0"`
   Pinning matters: an unpinned URL follows the default branch and will move under you.
2. Create ONE asset: Assets > Create > Tygazen > Game Center Config. It configures identity, avatars AND clip
   telemetry — there is no second config to create. Set `gameCenterUrl`, your `titleSlug`, and, to turn telemetry on,
   `clipsProxyUrl` (see Clip telemetry below).
3. Give the wizard your game's look: Assets > Create > Tygazen > Theme (or build a `TygaZenTheme` in code) and pass it to
   `Init`. The spec covers backdrop (dim over the live game or flat colour), card (colour, stroke, radius, shadow), text
   (ink, heading, muted, uppercase, shadow, fonts), buttons (accent, secondary, radius, height, candy gloss), fields and
   cells, and the community name. Without one the wizard uses the Default, which is the hub's own look. Cropsicles' theme
   (candy popup: navy rounded card, mint stroke, glossy pill buttons) is the reference for a game preset.

No C# edits inside the package. If your title needs one, the boundary is wrong and the fix goes here.

## What is inside

| Assembly | Holds | Depends on |
|---|---|---|
| TygaZen.Identity | GameCenterConfig, TygaZenSession (player.id + handle only), GameCenterClient (proxy routes) | UnityEngine |
| TygaZen.Avatar | Bundled pixel-art renderer (Core, no UnityEngine), AvatarFace, IAvatarRenderer slot, AvatarCache | UnityEngine |
| TygaZen.Clips | Clip-moment telemetry: crash-safe queue, idempotent batching, keyless transport. From 0.7.0 the recorder: footage for `ClipMoment` | Identity |
| TygaZen.Clips.Apple | The iOS and macOS encoder behind the recorder (imports only; ships as source in every form of the package) | Clips |
| TygaZen.Clips.Linux | Optional Linux player encoder (ffmpeg from PATH), contributed by the Nitro Renegade team; ships as source | Clips |
| TygaZen.Wizard | WizardController (pure state machine), WizardScreen (UI Toolkit default view), TygaZen facade | Identity, Avatar, Clips |
| TygaZen.Progress | ProgressClient: boards, nations, per-player progress, the achievement catalogue and a player's awards (read-only; awards are written by YOUR server) | Identity |

The pixel-art catalogue is bundled (DiceBear Pixel Art 9.4.3: code MIT, art CC0, about 27 KB as C# data).
Reroll, customise and preview run offline. The game center owns the saved face: the SDK posts config, the hub renders its PNGs.

## How it talks to the game center (the wesell pattern)

Directly and keyless, on the same public routes the hub's own join page uses (measured from tygazen.com/js/join-stage.js):
`GET /auth/join/handle?u=`, `POST /auth/join/claim {email, date_of_birth, handle, country, pixel:{seed,parts,colors}}`,
`POST /auth/join/resend`. The person's email is the credential, the hub mails the magic link, no vgk_ key exists in a
binary and no game backend sits in between, exactly like WeSellCloudAccount talks to wesell.cloud. Two routes a native
client needs are not public on the hub yet (FEAT-2026-1024-0133 asks: claim status for the poll, face by handle); the
client is wired to them and answers "not live" until they ship, never a fake success. `GameCenterConfig.gameCenterUrl`
picks production (https://tygazen.com) or your own staging host. The capture lane runs the real handle check
and claim against QA when `TYGAZEN_HUB` is set.

## Clip telemetry (absorbed from com.tyga.clips, 0.2.0)

The game TELLS the game center when a marketable moment happens. Nothing here inspects pixels, and nothing here holds
a key. Events are queued on disk (crash-safe), batched, and flushed with idempotent `event_id`s, so a retry can never
double-count. Event names must be `lower_snake_case` and are refused at the call site — base rates group on the exact
string, so `boss_down` and `BossDown` would silently become two moments.

Two transports, and both keep the secret off the device:

| Mode | Set | Goes to | Status |
|---|---|---|---|
| Backend proxy | `clipsProxyUrl` | `{clipsProxyUrl}/api/gc/clips/events`, your backend forwards with its own `vgk_` scope=ingest key | **works today** |
| Keyless client id | `publicClientId` | `{gameCenterUrl}/api/v1/clips/events` with `X-TygaZen-Client` | pending, FEAT-2026-1026-0027 |

Set neither and telemetry is OFF: `Init` says so once and identity/avatars carry on. Set both and the proxy wins,
because it is the one that works. While the keyless route is unshipped it reports `not_live` once per run and discards
rather than queueing forever against a route that does not exist — the same rule the identity client follows.

**Why there is no `ingestKey` field, and why we will not add one back.** The absorbed package kept a `vgk_` ingest key
in a ScriptableObject, which Unity serialises into a `.asset` — exactly what `Editor/ReleaseGate.cs` scans and fails
the build over. The gate is right: a key in a shipped binary is extractable, and an extracted ingest key can forge the
base rates that decide which moments are worth marketing, and push footage at asset upload. Forged telemetry there
would quietly void the one claim we want to be falsifiable.

## Clip footage (0.7.0): the recorder

Turn on `GameCenterConfig.clipsRecord` and `ClipMoment` sends footage as well as the event. The package keeps the
last `clipsRecordSeconds` of what the player sees and hears on the device, already encoded, and when a moment is
called it writes that window to an MP4 (H.264 and AAC), uploads it, and only then sends the event, carrying the
asset id as `source_asset`. Nothing is recorded to disk until a moment is called, and the file is deleted after
the upload whether it worked or not.

    TygaZen.Clips.ClipMoment("boss_down");            // the standard clip: 3 s back from now, 5 s long, ends 2 s from now
    TygaZen.Clips.ClipMoment("boss_down", -3f, 8f);   // your own window: 3 s back, 8 s long, ends 5 s from now

**The standard clip is 5.0 s with the moment at second 3.0**: 3 s of lead-in, 2 s of payoff, and the clip ends on
the payoff. GameKlipz takes one shape for every moment and every game, so call `ClipMoment(name)` without a window
unless you have a reason not to. For a long chain, call it at the last link. Keep `clipsRecordSeconds` at 5 or more.

| Platform | Recorder | Measured |
|---|---|---|
| iOS | VideoToolbox, `Plugins/iOS/TygaZenClipRecorder.m` (compiled into your Xcode project) | compiles and links are NOT yet measured on a device |
| macOS player and Editor | the same source, prebuilt `Plugins/macOS/TygaZenClipRecorder.bundle` (x86_64 + arm64) | Unity 6000.0.79f1 Editor, Apple silicon: 5.0 s clip, picture and sound |
| Linux player (optional) | `Plugins/Linux/LinuxClipEncoder.cs`, contributed by the Nitro Renegade team: JPEG ring on a background thread, each save written by `ffmpeg` from PATH (H.264 + AAC). Its own assembly, `TygaZen.Clips.Linux`: delete `Runtime/Clips/Plugins/Linux` (or exclude the assembly) if you do not want it. It registers only on a Linux player with `ffmpeg` on PATH | not measured here (no Linux player build on our side) |
| everything else | none yet | `ClipMoment` sends the event only and says so once |

**Your backend forwards two more paths.** Footage goes through `clipsProxyUrl`, like events, so the ingest key stays
on your server. There is no keyless footage route.

| The SDK calls | Your backend forwards to the game center, adding its `vgk_` ingest key | Reply to pass back unchanged |
|---|---|---|
| `POST {clipsProxyUrl}/api/gc/clips/assets/presign` `{content_type, size_bytes}` | `POST /api/v1/clips/assets/presign` | 201 `{key, upload_url, content_type, max_bytes}` |
| `PUT {upload_url}` (the file, straight to storage, not through you) | nothing | |
| `POST {clipsProxyUrl}/api/gc/clips/assets` `{key, filename}` | `POST /api/v1/clips/assets` | 201 `{asset: {id}}` |
| `POST {clipsProxyUrl}/api/gc/clips/events` (as before) | `POST /api/v1/clips/events` | |

The file itself never passes through your backend.

**Who is calling: the player token.** Your backend decides who the player is, so the SDK sends the game's OWN
player token (your guest or account JWT, never a game key) as `Authorization: Bearer` on every call to
`clipsProxyUrl` and to `progressProxyUrl` (and the other `*ProxyUrl` bases), and ONLY there: a request goes out with it
only when its URL is under one of your configured `*ProxyUrl` bases (same scheme, host and port, path at or under the
base's path). The game center (`gameCenterUrl`) and every other host never get it; the keyless reads (a guest's wishlist
tree, the public founders wall, the public title config) go without it (0.31.1). Give it a callback, which the SDK asks
on every request, so a token that arrives after boot or is refreshed later is picked up:

```csharp
TygaZen.Init(config, theme, playerToken: () => MyAuth.CurrentJwt);   // at boot
TygaZen.SetPlayerToken(() => MyAuth.CurrentJwt);                     // or later, once sign-in lands
```

**Consent first (GameKlipz policy).** Nothing is recorded until the signed-in member says yes, once per member per
game, and a guest is never recorded. The answer is kept per member (personaKey): on a shared device one member's yes
is never another's, each is asked for themselves, and switching back restores the first one's answer. Ask with the
GameKlipz card at a fitting moment (after sign-in), and give them a switch:

```csharp
TygaZen.Clips.AskConsent(yes => { /* recording runs only after yes */ });
TygaZen.Clips.SetRecording(false);   // your settings switch: off now, kept across runs
```

Your backend forwards one more route: `POST {clipsProxyUrl}/api/gc/clips/consent` `{granted, personaKey}` to
`POST /api/v1/clips/consent` with its ingest key (set personaKey from your own session). The game center publishes
a clip only with that yes, and only under the member named by the event's `meta.personaKey`: the SDK sets that on
every event while a member is signed in (you do not pass it; a different one you pass is replaced and logged once).
A guest's events carry none.

**Nothing is lost while your backend is not ready.** Clip events and footage are KEPT, in order, and sent once
your backend accepts them, when it answers:

- 404 or 405 (the clips routes are not forwarded yet), or
- 401 or 403 (it refused the player token, or got none yet).

A recording waiting this way stays on the device and is offered again every 30 seconds (at most 20 at once; past
that a clip goes without footage). Each case is said once per run. A 400 is a bad request and is dropped, said
once per run per status code. Otherwise footage never blocks or loses an event:

- an event waits for its footage for the length of its window plus 150 seconds, then goes without it;
- the footage is saved once the first picture at or past the window's end is in the recording, or 10 seconds
  after the window's end, so a slow device still keeps the moment;
- if the app is closed while an event waits, the event is still on disk and goes on the next run, without footage.

Why the event waits: the game center keeps one row per `event_id` and answers a second post of the same id as a
duplicate. Footage sent after its event would never be attached.

**Other platforms.** `TygaZen.Clips.Internal.IClipEncoder` is the whole seam: keep the last N seconds, write a
window to an MP4. A platform is one small assembly under `Runtime/Clips/Plugins` that implements it and calls
`ClipEncoders.Register` (see `AppleClipEncoder.cs`). Capture, the hold, the upload and the event are shared.
Quitting stops the recorder by itself (`Application.quitting`): the capture lets go of its frame loop, GPU
read-backs, audio tap and render textures, and your encoder's `Stop()` is called once. Keep `Stop()` quick: it
runs on the main thread during quit, so it must not wait on a thread or a pipe. Quitting also aborts and disposes
every clips request still out (events, consent, footage) and starts no new flush, upload or consent post; queued
events stay on disk for the next run. To see what was still live at quit on a player whose log stops early, name a
file: `TygaZen.Clips.QuitLogPath = "/tmp/clips-quit.log"` (or `-tygazen-clip-quit-log <path>`, or
`TYGAZEN_CLIP_QUIT_LOG`). One line is appended at quit (and sent to `Debug.Log`):

    [Tygazen] clips quit at=<UTC ISO> t=<s since start> via=<Application.quitting|Runner.OnApplicationQuit|...> platform=<p>
      telemetry=0|1 recording=0|1 | before: requests=N [events 1.2s, footage-put 0.4s] readbacks=N tap=N capture=0|1
      encoder=<name>:running (<what the encoder says>) flush=0|1 footage-waiting=N pool-busy=<workers>/<io>
      | after: <the same fields> | aborted=N taps-removed=N drained=N
      | footage: kept=N saved=N save-failed=N dropped=N uploads=N uploaded=N not-sent=N took=<ms>ms threads=<n>

(one line in the file; wrapped here). An encoder with threads or child processes can implement `IClipEncoderLive` to
say what of them is still running. At quit every audio tap the SDK added is removed (there is at most one, on the
listener hearing the game, moved when that listener changes), and GPU read-backs still out are settled with
`AsyncGPUReadback.WaitAllRequests()` (only when one is pending) so none is left into graphics teardown. Any render texture a capture made is released and destroyed at quit,
then the GPU queue is flushed (`GL.Flush`) and read-backs settled once more.

**Diagnostic switches (off unless named, one piece of the capture each, read at run time).** For telling which part
of the capture a platform does not like, one run per switch; the quit line lists the ones in force (`switches=`):

| Command line | or env | What it changes |
|---|---|---|
| `-tygazen-clip-no-readback` | `TYGAZEN_CLIP_NO_READBACK=1` | the screen is copied into the render textures, but no `AsyncGPUReadback` is issued (no pictures) |
| `-tygazen-clip-readback-sync` | `TYGAZEN_CLIP_READBACK_SYNC=1` | pictures read with `Texture2D.ReadPixels` (blocking) instead; no `AsyncGPUReadback` at all |
| `-tygazen-clip-no-audio` | `TYGAZEN_CLIP_NO_AUDIO=1` | no `OnAudioFilterRead` tap (footage without sound) |
| `-tygazen-clip-no-rt` | `TYGAZEN_CLIP_NO_RT=1` | no render texture, no screen capture, no read-back (no pictures; the audio tap still runs) |
| `-tygazen-clip-source-screencapture` | `TYGAZEN_CLIP_SOURCE_SCREENCAPTURE=1` | the picture's source is `ScreenCapture.CaptureScreenshotAsTexture` at end of frame instead of `CaptureScreenshotIntoRenderTexture`; the same downscale, read-back and encode follow. The quit line's `source=` (`blit`, `screencapture` or `none`) says which ran |

Footage goes up as soon as its save finishes: each moment logs "footage saved ... sending it now" and then
"footage sent" or a reason.

**Clip markers (Linux, CI).** Setting `TYGAZEN_CLIP_MARKERS` (or `-tygazen-clip-markers <path>`, or
`TygaZen.Clips.MarkerFile`) on a Linux player or in CI mode writes markers and turns footage off: each
`ClipMoment` appends one JSON line `{"at","t","moment","game"}` to that file for your ffmpeg cut, nothing is sent,
and the recorder is not started even with `clipsRecord` on and an encoder registered.

**Not handled yet.** An iOS app sent to the background while recording loses its hardware encoder session; the
recorder does not restart it, so moments after a return from the background go as events only until the next
`Init`. Rebuild the Mac bundle with `Runtime/Clips/Native~/build-mac.sh` after changing the `.m`.

### MIGRATING from com.tyga.clips 0.3.x

| Was | Now |
|---|---|
| `TygaClips.Init(clipsConfig)` | nothing — `TygaZen.Init(config)` starts it when a transport is set |
| `TygaClipsConfig` asset | fields on `GameCenterConfig` (`clipsProxyUrl`, `clipsFlushIntervalSeconds`, `clipsMaxBatch`, `clipsVerboseLogging`) |
| `TygaClipsConfig.ingestKey` | **removed.** Move the key to your backend and set `clipsProxyUrl` |
| `TygaClips.Track / ClipMoment / Flush` | `TygaZen.Clips.Track / ClipMoment / Flush` |
| `com.tyga.clips` in manifest.json | delete the line; this package replaces it |

Minimum Unity rises from 2021.3 to 2022.3 (the wizard is UI Toolkit). Delete the old `TygaClipsConfig.asset` — if you
leave one in Assets with a key in it, the release gate will fail your build, which is the gate doing its job.

## The adopted guest, "Not you?" and delete my account

A guest your server made (`POST /api/v1/players/guest`, a signup key, server side only) can carry its personaKey into
the sign-up. Hand the answer to the SDK; it is kept in memory only and never shown again:

```csharp
TygaZen.Session.AdoptGuest(JsonUtility.FromJson<GuestAnswer>(serverBody));   // false, and nothing changed, if not a guest
TygaZen.Session.Guest;                         // { PersonaKey, Handle, ExpiresAt } or null; never the token
TygaZen.SetGuestRefresh(answer => MyServer.NewGuest(body => answer(JsonUtility.FromJson<GuestAnswer>(body))));
TygaZen.Session.NotYou();                      // SignOut() and LastPlayer forgotten; Events.SignedOut once
TygaZen.Account.OpenDelete();                  // opens <gameCenterUrl>/account/delete, answers the URL; no sign-out
TygaZen.Account.OpenProfile();                 // opens <gameCenterUrl>/account/profile (Edit on Tygazen), answers the URL
```

**Stay signed in after a browser return (0.37.0, game center 1.0.549+).** A sign-in the game waited for leaves a renew
secret on the device, so `Session.Renew` re-links the next launch with no email. A player who came back to your web
page on `?tz_code=` has no such moment, so your SERVER asks for one when it redeems the code
(`POST /api/v1/players/exchange` with body `{ code, renew: true }` answers `renewSecret` and `renewExpiresAt`), sends
the secret to the game in its own response body (never in a URL, never in a log), and the game keeps it:

```csharp
TygaZen.Session.AdoptRenew(renewSecretFromYourServer);   // true when kept; false, nothing changed, when it is not a secret
TygaZen.Session.CanRenew;                                // true: Session.Renew now works on this device
```

The game center sends no secret for a same-screen seat's code, or for a code that already came with one (a waited
sign-in, a `Session.Renew`). Ask only when the code arrived on your `returnUrl`.

The wizard's claim and `Client.Claim` send the adopted token as `guest` whenever `GameCenterConfig.guestToken` is empty
(an explicit one wins). A claim that goes through, a claimed poll or code, and a sign-in clear it. The refresh hook is
asked only for the adopted token: before a claim when under 60 s are left, and once (one retry) when the hub answers
400 `field: guest, reason: expired`. Never on another reason, never a loop; no hook, a null or refused answer, or no
answer within 15 s leave the hub's own message.

## Seats (local multiplayer)

A second player on Player 1's screen (game center FEAT-2026-1217-0026). The rules:

- **P1 stays signed in.** A seat never touches `TygaZenSession`, the renew secret or any PlayerPrefs key of Player 1;
  it is an object you hold for the session and drop when it ends.
- **P2 is an invited Tygazen (email code) or a guest.**
- **A guest match earns nothing:** post nothing for it. A result posted with `guestMatch: true` gets 409 unless the
  title set `guestMatchEarns`.
- **Tag results `seating: "same-screen"`.**
- **A same-country 1v1 earns no country points, but ratings and badges count.**

```csharp
// An invited Tygazen: the hub mails them a 6-digit code (5 minutes, 3 tries). An address or a handle.
TygaZen.Seat.EmailCode("kaywren", TygaZen.Session.Player.personaKey, matchId, (seat, resp) =>
{
    if (seat == null) { /* resp.reason: Seat.SeatHostUnknown | Seat.SeatSelf, or the human check / cap, as on Login */ return; }
    ShowSentTo(seat.SentTo);                       // masked; then Player 2 types the code:
    seat.Redeem(typed, (ok, p2) =>
    {
        // ok: p2.handle, p2.personaKey, p2.avatarUrl (when given), p2.returnCode. returnCode is ONE use: send it to YOUR
        // server, which exchanges it with your title key at POST /api/v1/players/exchange. The exchange says who P2 is.
        // !ok: p2.reason is Seat.WrongCode (p2.triesLeft), Seat.TooManyTries or Seat.CodeExpired.
    });
}, checkToken: check.token, checkAnswer: tapped);   // the human check, exactly as Signup.Login takes it

// A guest: local, no network. guest.Avatar is the stock face (Avatar.Placeholder).
var guest = TygaZen.Seat.Guest("Blue Fox");        // IsGuest, Callsign
```

An address with no Tygazen gets the same answer as one with, and nothing is mailed: the code simply never comes. A seat
raises neither `Events.SignedIn` nor `Events.SignInCode` (they are Player 1's). The hub never gives a seat a renew secret;
if an answer ever carried one, `Redeem` retires it at the hub at once (`RevokeRenew`) and drops it.
`GameCenterClient.Login` has an overload with `seatHost` for a client of your own.

## CI mode (unattended runs)

For a build box with no window manager, no browser and no person (Linux standalone, IL2CPP or Mono): start the player
with `-tygazen-ci` on its command line, or with `TYGAZEN_CI=1` in its environment. `TygaZen.CiMode` is then true and:

- **Nothing opens.** No browser, no URL (`ExternalLinks` logs it instead), no wizard, no consent card. `Signup.Show`,
  `ShowLogin`, `Resume` and `Edit` hand the CI member to `onDone` with no screen; `Clips.AskConsent` answers no (nothing
  recorded, nothing kept).
- **It signs in a QA test member.** `TygaZen.Init` makes one on the hub's QA-only test surface
  (`POST /api/v1/players/test/member`: an adult throwaway on the reserved test domain) and signs it in exactly as the
  wizard does: the session, `Events.SignInCode` with the one-use `tz_code` for your server's exchange, then
  `Events.SignedIn`. The member this box signed in last is signed in again while the hub still knows it
  (`POST /api/v1/players/test/code`), so a box keeps one member across runs. `TygaZen.Ci.SignIn(done)` asks for it
  directly; `TygaZen.Ci.LastError` says why when it did not happen.
- **The key comes from the environment only:** `TYGAZEN_CI_KEY`, a key of your title scoped `players:provision`. It
  goes to the test surface as `Authorization: Bearer` and nowhere else (never to a join route), and is never logged.
  Never put it in a file in the repo or the build: the release gate fails a build that contains a key.
- **QA hubs only.** `GameCenterConfig.gameCenterUrl` must be https and its host must end in `.hq.tyga.dev`
  (e.g. `https://vipsallowed.hq.tyga.dev`). Against any other hub, prod included, CI mode logs ONE error
  (`CI mode REFUSED: ... is not a QA hub`), sends nothing and stays signed out (a session kept on the device is set
  aside, not revoked). The hub's test routes answer 404 off QA as well.
- **Seats with no person.** `Seat.EmailCode` seats a second test member (made on the test surface, invited by its
  handle with `seat: { host }`; `handleOrEmail` is not used), and `seat.Redeem` takes its code from
  `POST /api/v1/players/test/sign-in-code` (the code passed in is not used). A 2-player run needs nobody at a mailbox.
- **No focus needed.** CI mode sets `Application.runInBackground`; the claim poll, the resend countdown and the
  wishlist's motion run on real time and keep going with no window focus and with `Time.timeScale` 0.

```bash
TYGAZEN_CI=1 TYGAZEN_CI_KEY="$QA_PROVISION_KEY" ./MyGame.x86_64 -batchmode -nographics -tygazen-ci
```

```csharp
TygaZen.Init(config);                                   // config.gameCenterUrl = "https://vipsallowed.hq.tyga.dev"
TygaZen.Events.SignInCode += (p, code) => MyServer.Exchange(code);   // as for a person
TygaZen.Signup.Show(p => StartMatch(p));                 // CI: the test member, no wizard
TygaZen.Seat.EmailCode(null, TygaZen.Session.Player.personaKey, matchId, (seat, resp) =>
    seat.Redeem(null, (ok, p2) => AddPlayerTwo(p2)));     // CI: a second test member, no inbox
```

LINUX STANDALONE is a supported target. `Tests~/LinuxCompile/check-linux.sh` compiles every runtime assembly with the
Linux player's defines (Mono and IL2CPP) against player UnityEngine assemblies, and scans for a P/Invoke, `UnityEditor`
or `Application.OpenURL` a Linux player would carry; the EditMode `LinuxPlayerCompileTests` compiles the player scripts
for StandaloneLinux64 in the editor when Linux Build Support is installed (skipped otherwise, pointing at the script).
On Linux the clip recorder is the optional `TygaZen.Clips.Linux` assembly (needs `ffmpeg` on PATH); without it, or
without ffmpeg, `ClipMoment` sends the event, without footage.

## Progress: boards and achievements (read here, award from your server)

Tygazen is the achievement surface for every title. The hub holds the catalogue a title
REGISTERS (in its game spec on vipsallowed) and the one-way awards a title's SERVER asserts;
this package only READS both. Two reads, both on `TygaZen.Progress.ProgressClient`:

```csharp
var progress = new ProgressClient(config);
// The title's registered catalogue: definitions, not a player's awards. Served whole, no paging.
yield return progress.Catalogue(gameKey: null, (ok, cat) => { ... });            // -> AchievementCatalogue
// One player's awards in THIS title (key + earnedAt), with unlocked/total.
yield return progress.Achievements(personaKey, gameKey: null, (ok, mine) => { ... }); // -> PlayerAchievements
```

**Transport.** Either set `GameCenterConfig.progressProxyUrl` (your backend forwards the path and adds
the Authorization header; nothing in the binary) or pass a `gameKey` from editor/server code. A readonly
key in a shipped player build is still a key in a shipped binary: use the proxy for players. An
unconfigured call fails loudly with `progress-not-configured`; it never returns an empty catalogue.

**Writing an award is NOT in this package, on purpose.** Only the title's server knows the metric, so it
asserts the award with its `progress`-scope key: `POST /api/v1/progress/achievements/award {personaKey, key}`
with `Authorization: Bearer vgk_…`. The hub answers `{ok, key, earnedAt, duplicate}`; an unregistered key is
400; a repeat returns the FIRST earnedAt (one-way, retry-safe). The client then re-reads `Achievements`.

**Multi-step ("3 stars") achievements.** Register one key per step and describe the shape in the
catalogue with the optional fields `group`, `series`, `step`, `target` (the hub serves whatever the title
registered, byte for byte). 0.3.1 declares those fields on `AchievementDef`, because `JsonUtility` drops
undeclared ones, and adds the helpers a star UI needs: `catalogue.Series()`, `catalogue.InSeries(series)`,
`catalogue.Groups()`, `catalogue.Find(key)`, `mine.Has(key)`, `mine.StepsIn(series, catalogue)` and
`mine.Reveals(def)` (a `hidden` definition stays hidden until earned). Icons are plain URL strings on
the definition; host them on your CDN.

## Tygazen extensions: News, Care, Rooms (0.4.0, reads only)

Three more readers, one assembly (`TygaZen.Extensions`), the SAME names as the JS SDK, each
through a proxy BASE on `GameCenterConfig` so no `vgk_` key ships in a build:

| Module | Call | Proxy base appends | Branch on |
|---|---|---|---|
| `TygaZen.News.NewsClient` | `Recent(q)`, `Mine(personaKey, q)`, `Digest(personaKey, sinceIso)`, `Polls(q)`, `Poll(id)` | after `/api/v1/news` | `events[]`, `byKindList`, `polls[]` with `HasAuthor` / `HasWinner` |
| `TygaZen.Care.CareClient` | `Get(personaKey)` | `/<personaKey>/care` (after `/api/v1/players`) | `CareClient.MayWager(ok, read)` |
| `TygaZen.Founders.FoundersClient` (facade `TygaZen.Founders`) | `Of(personaKey)`, `IsFounder(personaKey)`, `Standing(personaKey)` | `/<personaKey>/standing` on `careProxyUrl` (after `/api/v1/players`) | `e.IsFounder`; `null` = not an early supporter (or unknown player) |
| `TygaZen.Rooms.RoomsClient` | `Open(personaKey)` | `/<personaKey>/room` (after `/api/v1/players`) | `read.pending`, then `room.joinUrl` |
| `TygaZen.Graph.GraphClient` | `Follow`, `Unfollow`, `Friends`, `Followers`, `Following`, `Relation`, `Changes` | everything after `/api/v1/graph` on `graphProxyUrl` (Follow/Unfollow are POSTs) | `list.items`, `list.HasMore`; `edge.friends` |

None of them writes. News facts are recorded by YOUR server with the progress-scoped key;
care limits are set by the member on the hub; rooms are minted by the hub's own outbox at
appoiint. A failed or unconfigured care read is never "no limits": `MayWager` is true only for
a successful read that says play is allowed. JsonUtility notes: it has no dictionaries (so the
digest maps come as lists) and cannot tell a null object from a default one (so care carries
flat mirrors and rooms carries `pending`); read those, not the nested objects.

## Your own UI: wishlist and founders as data

The SDK's screens (`TygaZen.Wishlist.Show`, `TygaZen.Founders.ShowWall`) are optional. A game that draws its own UI (as
Cropsicles does) reads the same data through the facade's statics and draws it however it likes. Every call is a
coroutine on the SDK's runner (call `TygaZen.Init` first) and answers through `done`; the answer types are public and keep
their field names in the obfuscated build. The names are the web SDK's (`TygaZen.Wishlist.count` = `Count`, and so on).

**Wishlist** (no key, and none is accepted: the title is `GameCenterConfig.titleSlug`)

| Call | Answers | What it gives you |
|---|---|---|
| `TygaZen.Wishlist.Count(done)` | `WishlistCount` | `count` (= `confirmed`), `goal` (0 when the title set none), `milestones[]` (`at`, `gate`, `reward`, `reached`), `next` |
| `TygaZen.Wishlist.Tree(node, done, viewer = null, cursor = null, limit = 0)` | `WishlistTree` | one node (null = the root): `node`, `path`, `children`, `harvesters[]` (each with `founder`, and `you` on a keyed read), `totals`, `copy`; the next page of supporters is `Tree(node, done, viewer, t.NextCursor)` until `NextCursor` is null; `limit` at most 200 (hub default 60) |
| `TygaZen.Wishlist.Me(id, done)` | `WishlistMe` | one signup's page by the 10-hex id `Signup` answered: `me`, `shareUrl`, `branch[]`, `totals` |
| `TygaZen.Wishlist.Signup(email, done, options = null)` | `WishlistSignup` | double opt-in: `status` "pending" (`mailed`) then "confirmed"; `id` |
| `TygaZen.Wishlist.SignupMember(personaKey, done, options = null)` | `WishlistSignup` | one tap for a signed-in Tygazen: the hub mails their own address; `sentTo` is masked |

`viewer` (a signed-in member's personaKey) makes the tree read keyed through `GameCenterConfig.wishlistProxyUrl`, so
their own row carries `you`; a guest passes null. A refused call sends nothing and answers `done(false, x)` with `x.error`
set to the local word (`title-required`, `email-required`, `id-invalid`, `persona-key-invalid`, ...).

**Founders**

| Call | Answers | What it gives you |
|---|---|---|
| `TygaZen.Founders.Of(personaKey, done)` | `EarlySupporter` or null | `tier` (founder or recruiter), `since`, `titles`; `IsFounder` |
| `TygaZen.Founders.IsFounder(personaKey, done)` | `bool` | false for anyone else and for any failed read |
| `TygaZen.Founders.Standing(personaKey, done)` | `PlayerStanding` | the whole standing block, with `EarlySupporter` |
| `TygaZen.Founders.Wall(q, done)` | `FoundersWall` | a page: `count` (`founders`, `recruiters`, `total`), `rows[]` (`personaKey`, `handle`, `avatarUrl`, `country`, `tier`, `since`), `copy`; the next page is `q.cursor = w.nextCursor` while `w.HasMore` |
| `TygaZen.Founders.Lookup(personaKeys, done)` | `FoundersLookup` | `byPersonaKey[pk]` = `EarlySupporter` or null, up to 200 keys a call (`foundersProxyUrl` or a gameKey; no keyless lookup) |
| `TygaZen.Founders.SetWallVisible(visible, done)` | `FoundersWallVisibility` | the signed-in member shown on or hidden from this game's wall, at their request |
| `TygaZen.Founders.Badge(tier, size)` / `BadgeTexture(tier, px)` | `VisualElement` / `Texture2D` | the gold founder badge for your own rows (UI Toolkit, or a uGUI `RawImage`); empty or null for any other tier |

Every call above also takes `gameKey` for editor or server code where the client does (the Founders reads); none goes in
a player build.

```csharp
TygaZen.Wishlist.Count((ok, c) =>
{
    if (!ok) { goalLabel.text = "Could not read the wishlist"; return; }        // never draw 0 for a failed read
    goalLabel.text = c.goal > 0 ? c.count + " / " + c.goal : c.count.ToString();   // the hub's numbers, as served
    if (c.next != null && c.next.at > 0) nextLabel.text = c.next.at + ": " + c.next.reward;
});
TygaZen.Founders.Wall(null, (ok, w) =>                                     // or a FoundersWallQuery: order, limit, cursor, test
{
    if (!ok || w.Failed) return;
    foreach (var row in w.rows)
    {
        var line = new VisualElement();
        line.Add(new Label(row.handle));
        line.Add(TygaZen.Founders.Badge(row.tier, 18f));                        // the founder badge on every founder row
        list.Add(line);
    }
});
```

**The copy rule.** Your own UI must still show the hub's numbers verbatim: the count, the goal and the milestones exactly
as `Count` (or a tree's `totals`) serves them, never rounded, padded or made up, and never 0 for a read that failed. A
founder is always shown with the founder badge (`Badge` or `BadgeTexture`), never a look-alike. Your own words, layout
and look are yours; the served `copy` blocks hold the title's own lines if you want them.

## TygaZen.Profile: change a member's face and handle from your game

A member's profile is ONE Tygazen profile, the same in every game. `TygaZen.Profile` writes it (hub 1.0.476):

| Call | Request | 200 |
|---|---|---|
| `Profile.Update(personaKey, new ProfileChanges { displayName, country, handle, clearCountry }, done)` | `PATCH /api/v1/players/<pk>/profile`, only the fields set | `result.profile { personaKey, handle, displayName, country, avatarUrl }` |
| `Profile.SetHandle(personaKey, handle, done)` | the same PATCH with `{ handle }` | as above |
| `Profile.SetFace(personaKey, pixelArtConfig, done)` | `PUT /api/v1/players/<pk>/profile/face` with `{ pixel: { seed, parts, colors } }` | as above |

A write needs a key scoped `profile:write`, and a key never ships in a build. Set `GameCenterConfig.profileProxyUrl` to
YOUR backend: a BASE, the client appends `/<personaKey>/profile` (PATCH) and `/<personaKey>/profile/face` (PUT) with the
game's own player token (`PlayerTokenSource`), never a key. Your proxy must refuse a personaKey that is not the player
your session signed in, forward the method and body to `/api/v1/players/...` with the key, and pass `Retry-After` back.
Editor/server code may pass a `gameKey` instead.

`done(ok, result)`: on a refusal `result.error` is `"http"`, `result.code` the hub's word (`handle_invalid`,
`handle_length`, `handle_reserved`, `handle_taken`, `face_invalid`, `face_family_not_offered`, `unknown_field`,
`nothing_to_change`, `not_a_member_of_this_title`, `guest_unverified`, `profile_rate_limited`, ...), `result.message`
its sentence and `result.retryAfter` the seconds to wait (429). Unconfigured: `profile-not-configured`, nothing sent.

The wizard's Save on a return visit (`Signup.Edit`) writes the face through `SetFace` when `profileProxyUrl` is set:
it closes when the hub took it (`Events.FaceSaved` hears every answer); a refusal keeps the screen open with one line
saying why. With no proxy the face is kept on this device only, as before.

## TygaZen.Presence: which friends are online, and where

`TygaZen.Presence.PresenceClient` (assembly `TygaZen.Extensions`) is the Unity half of `TygaZen.Presence` in the JS
SDK: same names, same fields, same refusals. Every Tygazen has one status channel. While your title has the player
signed in, the session holds that channel open and publishes `{ status, gameId, roomId, joinable, meta }` on it; a
friend's session reads whether the owner is on it (online) and the newest status the owner published since they
came online.

```csharp
var presence = new PresenceClient(config);
PresenceResult started = null;
yield return presence.Start(new PresenceOptions { me = personaKey, client = transport }, (ok, r) => started = r);
if (!started.ok) { ShowWhy(started.error, started.detail); yield break; }   // never "no friends online"
var session = started.session;
session.On(friend => Render(friend));                                    // online, status, gameId, roomId, joinable
yield return session.Watch(friendPersonaKeys);                            // from TygaZen.Graph
yield return session.SetStatus(new PresenceStatus { status = "in-game", roomId = "r42", joinable = true });
// on sign-out:
yield return session.Stop();
```

| Call | It does |
|---|---|
| `Start(options, done)` | Comes online, checks `me` is the identity the realtime token carries, publishes a first status. |
| `session.SetStatus(status)` | Says where the player is. `joinable` with a `roomId` is what a friend's Join button reads. |
| `session.Watch(keys)` / `Unwatch(key)` | Starts or stops reading friends. One answer per call; `failed[]` names each friend that could not be watched and why. |
| `session.Get(key)` / `List()` / `On(fn)` | The current view of a friend, of all of them, and a callback on every change. |
| `session.Refresh()` | Re-reads every watched friend (`PresenceOptions.reconcileMs` runs it on a timer). |
| `session.Stop()` | Leaves every channel. Leaving is what tells friends the player is offline. |

### Players online, per title

Your backend's call to the game center for the player's realtime token (`POST /api/v1/presence/token`) answers
`lobbyChannel` next to the token. Hand it to the build with the token and pass it through as given:

```csharp
yield return presence.Start(new PresenceOptions { me = personaKey, client = transport, lobbyChannel = lobbyChannel }, (ok, r) => started = r);
if (started.ok && !started.session.Lobby.joined) Debug.LogWarning("not counted as online: " + started.session.Lobby.error);
```

The session joins that channel with presence on and holds it until `Stop`. That is the whole signal: there is no
heartbeat to send. Your server reads the number from the game center (`GET /api/v1/presence/counts`, answering
`online` and `byCountry`). A lobby that could not be joined never stops friends presence; `session.Lobby` says why
(`no-lobby-channel`, or `transport` with the client's words in `detail`). Do not build the channel name yourself:
it differs between the QA and production game centers.

### Guests on players-online and the map

A player with no Tygazen account counts once your title joins them (`POST /api/v1/presence/guest`, hub 1.0.501):

```csharp
TygaZen.Presence.JoinAsGuest();          // a stable per-install id, the device's region; re-joins every rejoinSeconds
// ...when the guest stops playing, or signs in:
TygaZen.Presence.StopGuest();             // no leave call: the guest stops counting when its 120 s lease ends
```

The route is server side only, so a build posts `{ guestId, country }` to `GameCenterConfig.presenceProxyUrl` + `/guest`
and YOUR backend forwards it to `POST /api/v1/presence/guest` with a `progress` or `full` key, returning the body
unchanged. A gameKey (`JoinAsGuest(id, country, onJoin, gameKey)`) is for editor/server code only. `guestId` defaults
to an id kept in PlayerPrefs; pass your own install or session id instead (8 to 64 of `A-Z a-z 0-9 _ -`, never a
personaKey). `country` defaults to the device's region setting; none is sent when it is the invariant region, and the
hub counts that guest under `ZZ`. A signed-in Tygazen already counts: `JoinAsGuest` does nothing for them and logs
"[Tygazen] guest presence skipped: player is signed in". A failed join tries again on the next beat; a 400 `guestId_*`
stops the loop. Read `TygaZen.Presence.LastError`, `LastGuestJoin` (`expiresAt`, `rejoinSeconds`) and `GuestActive`.
Refusals: `presence-guest-not-configured`, `guestId_required`, `guestId_invalid`, `guestId_is_a_personaKey`, and the
hub's as `http <status> <error>` (`http 500 presence_guest_failed`).

It references no realtime SDK: `client` is an `IPresenceTransport`. The sample **Presence over OddSockets** is
that adapter for `com.oddsockets.unity` 1.1.0 or later, with a one-script example. No key goes in a build: the
realtime client carries a short-lived player token from your backend, and `me` must be the identity in it
(otherwise `Start` answers `identity-mismatch`). Who is whose friend is the game center's answer
(`TygaZen.Graph`); this module watches what it is given. A status is taken only when the service stamped it as
sent by the channel's owner, and only when it is from the owner's current session.

Refusals: `me-required`, `presence-not-configured`, `identity-mismatch`, `transport` (with the client's own
words in `detail`), `stopped`, `personaKey-required`. Channel names start with `tz:st:` unless
`GameCenterConfig.presenceChannelPrefix` says otherwise; every title must use the same one.

## Theme switches (the page over your game)

Set on your `TygaZenTheme` (code or asset) before `TygaZen.Init`, or served by the hub in the title's theme block
(`glassGrab` only; a game that passes its own whole theme keeps it whole).

| Key (code / served) | Default | What it does |
|---|---|---|
| `dimOverGame` / not served | `false` | `true`: the sign-up card and the founders board sit over your live game under a dim (`dimAlpha`) instead of a painted page |
| `dimAlpha` / not served | `0.55` | the dim over your game when `dimOverGame` is on |
| `glassGrab` / `glassGrab` (top level, `true` or `false`) | `true` | the light glass under the card (UI GDD 19.14). On: the page takes ONE blurred picture of your cameras when it opens and shows it under a white tint. **Off: no picture is taken; the card and the founders board draw the translucent white tint only, so your own live backdrop (or a frosted glass you draw yourself) shows through.** Turn it off when your backdrop is animated or drawn in your own UI (a film on an overlay canvas): a picture taken once is frozen for the page's life and can show whatever panel was up when it opened (BUG-2026-1231-0493). With it on, a grab that comes back as one flat colour (your cameras drew only their clear colour) is dropped and the tint is drawn instead, never an opaque slab. A live, per-frame source you supply is planned for 0.41.0 |

## Parity (the no-drift guarantee)

`Parity~/` (tilde: ignored by Unity) renders 200 seeds with the JavaScript reference and rasterises them in headless Chrome, then the C# core
renders the same seeds. Result on 2026-10-24: 200/200 resolve to the same parts and colours; 198 rasters within
1/255, 2 within 2/255 (beard masks go through Chrome's 8-bit layers), 0 differ. The same fixtures run in the Unity
test runner (Tests/Editor/PixelArtParityTests.cs) and must stay green before a tag.

```
cd Parity~ && npm install && npm run fixtures && npm run raster && npm run catalog && npm run parity
```

### Per-parameter regression (every tab, every option, every colour)

`npm run pins` in `Parity~/` pins each of the 127 part options and 54 colours of the seven customise tabs on three seeds
through the JS reference (564 fixtures), rasterises them in Chrome, and checks the C# port three ways per fixture:
same resolution as the hub, same pixels within 2/255, and the pin changed ONLY its own group. The same fixtures run in
Unity (`Tests/Editor/PixelArtPinParityTests.cs`), and `WizardTabRegressionTests.cs` drives the wizard's own verbs tab by
tab (508 option taps, 216 colour taps) checking the picked part is current, visible, in the pixels, and alone.
Result on 2026-10-24: ALL PASS. Two defects this lane caught and fixed: a picked hat or glasses stayed invisible
(the reference only shows them with 5% / 20% probability; a pick now forces 100, exactly as the hub's builder must),
and thumbnails kept the old colour after a colour pick (cache key now covers the whole config).

## Capture lane (the look is verified, not assumed)

`Tests/Runtime/WizardCaptureTests.cs` walks the seven screens and saves a PNG of each at phone portrait (390x844)
and desktop landscape (1280x720). It needs a rendering editor, not -batchmode:

```
TYGAZEN_CAPTURE_DIR=/tmp/tz Unity -projectPath <host> -runTests -testPlatform PlayMode -testResults r.xml
```

Verified captures from 2026-10-24 are in `Documentation~/captures/`. The default panel ships its own runtime theme
(`Runtime/Wizard/Resources/TygaZenRuntimeTheme.tss`), so a host project needs no UI Toolkit setup.

## Release gate

`Editor/ReleaseGate.cs` fails any player build whose Assets contain a `vgk_` key, and warns when a config has
`provisionOnGameCenter` on. Nothing to configure. It matches a key SHAPE (`vgk_` plus 20 or more characters), not the
bare prefix, so prose and comments that mention `vgk_` are fine — a dummy string like `vgk_definitely_not_a_real_key`
is not, and would fail the build. Keep fake keys short or drop the prefix.

## Endpoints the SDK calls (through your backend, see GDD section 3)

POST /api/gc/avatar/session, POST /api/gc/avatar/session/:token/pick (pending ask), GET /api/gc/avatar/session/:token,
GET /api/gc/handle/check, POST /api/gc/claim, GET /api/gc/claim/:token (pending ask), GET /api/gc/avatar/:handle.

Pending asks to vipsallowed (FEAT-2026-1024-0133): pick-by-config, claim status, public client id, batch avatar read,
curation config and parity fixtures. Until pick-by-config and claim status exist, the wizard reports a clear error at
Send magic link rather than pretending.

## Rules carried from the fleet blueprint

Play first (guests need no account). Hold no identity (player.id and handle only). Faces come from the game center.
18+. Keep your own avatar builder behind a switch as the revert path. No vgk_ key in a shipped binary.
Move no real player onto game-center identity until the erasure endpoint is live (`provisionOnGameCenter` stays false).

---

## Licence

The TYGAZEN SDK is **licensed commercially** and is not open source. No licence arises
from the publication of this repository, from a release attached to it, or from
installing it through a package manager — see [LICENSE.md](LICENSE.md) and the full
notice in [COPYRIGHT](COPYRIGHT). Studios integrating the TYGA game center hold a
separate written agreement; the SDK is published here so a contracted studio can pin a
version. Bundled third-party components are carved out and keep their own licences:
[Third Party Notices.md](Third%20Party%20Notices.md).

TYGAZEN™, TYGA.GAMES™ and the associated logos are trade marks of Tyga.Cloud Ltd,
asserted as unregistered marks. © 2026 Tyga.Cloud Ltd. All rights reserved.
