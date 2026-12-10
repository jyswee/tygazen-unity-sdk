# The Game Center blueprint

**For every game in the tyga fleet.** How a title uses community.tyga.games as
its game center: identity, sign-in, avatars, erasure, lawful basis and age.

Author: Joe Wee <joe@tyga.cloud>. Status: DECIDED (2026-10-22). Version 2 (2026-10-23).
**Changed in v2:** keep your own avatar builder behind a switch as a revert path;
do NOT delete it. v1 said to delete it.
Written from chessingo's integration, which is the first title through it, so
every rule below was measured rather than assumed. Where a step is not live yet
on the game center, it says so.

---

## 1. The model in one table

community.tyga.games is the platform. Your game is an experience on it. This is
the Roblox / Apple Game Center model, and the split comes from Roblox's own
creator documentation, not from us.

| Roblox | The fleet |
|---|---|
| Roblox, the platform that owns identity | **community.tyga.games** (run by vipsallowed) |
| An experience | **your game** |
| UserId | the game center's `player.id` |
| DataStores keyed by UserId | your own collections, keyed by `player.id` |
| Right-to-erasure request made to Roblox | erasure request made to the game center |
| Erasure webhook to every creator | signed erasure webhook to every title the player joined |
| "Only comply with requests from Roblox" | erase only on a game-center request |

**The game center owns:** email, login, handle, face, friends, the 18+ age gate.
**Your game owns:** its own game data (scores, ratings, inventory, progress),
keyed by `player.id`, plus a display handle. **Nothing else about the person.**

---

## 2. The eight rules for a title

1. **Play first.** A guest plays with no account. Signing in is how progress is
   kept, never a wall in front of the game.
2. **Hold no identity.** Store `player.id` and a display handle. No email, no
   password, no birth date, no photo. That is Roblox's guidance to creators,
   almost word for word.
3. **Sign in with the game center**, never with your own account system. You end
   up holding `player.id` and the live handle; you never see the password or the
   email. *(The sign-in handoff is not live yet; see section 9.)*
4. **Faces come from the game center's builder.** Two styles, pixel and cartoon.
   **Keep your own builder behind a switch as the revert path; do not delete it.**
   The game center's builder is the default; yours is one switch away if you ever
   need to fall back.
5. **18+.** The game center enables member-to-member chat, so there is no
   under-18 path and no parental-consent route. The game center's gate applies
   before you ever see the player. Your terms say 18+.
6. **Report membership.** The first time a game-center player plays your game,
   tell the game center, once, idempotently. Without it the game center cannot
   know which titles to notify when that player asks to be erased.
7. **Implement the erasure receiver** (section 6). Every title, no exceptions.
8. **Move no real player onto game-center identity until the game center's
   erasure endpoint is live.** A player you cannot erase is a privacy page you
   cannot honestly write. Until then, keep your own accounts and read the game
   center's avatar pick.

---

## 3. Sign-in and signup

```
guest plays            no account, a device token, progress held on the device
   |
   v  (they want to keep it)
sign in with the game center
   |   age gate (18+) runs THERE, before your game sees anything
   v
you receive  player.id + handle        (never email, never password)
   |
   |-- new to your game?   report membership, once
   |-- guest picked a face? rebind it to the account (section 4)
   v
your rows are keyed by player.id from here on
```

**The handle is NOT necessarily the one the player asked for.** The game center
de-duplicates by appending a number (`base`, `base2`, `base3`), so always read
the handle from the response and never assume it.

**A returning member is bound, not duplicated.** `POST /api/v1/players` returns
the same player block whether it created or matched the person (201 created, 200
existing). Bind to `player.id` from the response.

---

## 4. Avatars

Use the game center's hosted builder in an iframe. Your server opens the session
(`POST /api/v1/avatar/sessions`), the player picks, your server reads the pick
back and stores the face url it is given.

**Two styles, and narrowing is yours:** request `styles: ["pixel","cartoon"]`, or
one of them. You can narrow what the game center allows; you can never widen it.
Put each style behind its own feature switch.

**Rebind (live on the game center's QA, v1.0.265):** a face can be bound to an
account that already exists, which is how a guest's pick follows them into the
account they create later, and how a player changes their face after signup.
- Only the game that created a player may rebind them.
- **A 409 means the player set their own face on the hub.** Show it to them,
  pointing at `/my/avatar`. Never retry.
- **Faces set before 2026-10-22 also return 409.** The game center only began
  recording who set each face that day, and refuses rather than guess. One
  re-pick clears it permanently.

### The acceptance run: do this before you make the game center's builder the default

Five steps against the game center's QA with your own keys. Keep the output.

1. **Open a session.** Expect 201, a token, a `builderUrl`, and the styles echoed
   in the order you asked.
2. **Pick a face as a human would.** Choose a **cartoon** one even if pixel is your
   default: it is the style with a second vocabulary behind it, so it catches
   mapping mistakes. Drive it in a real browser and look at the screenshot.
3. **Read the pick back.** Expect `picked: true`, family `cartoon` (not `spine`),
   all four sizes 512/256/128/64, and `url` equal to `urls["256"]`. Note the
   content hash in the 256 filename.
4. **Create the account wearing it.** Expect 201, `created: true`,
   `avatarApplied: true`. **This step needs your SIGNUP-scoped key.** The ingest
   key returns 403 here, which is correct and easy to misread.
5. **Read the face and compare hashes.** The middle segment of the filename is a
   content hash and **it must match step 3.** Equal hashes mean the bind moved a
   pointer: the face the guest approved is the face the account wears. Step 5
   passing on its own only proves a face exists.

chessingo's run, 2026-10-22: `a52b7e10aa30ed86` at both step 3 and step 5.

### Keep your own builder, behind a switch (v2, Joe 2026-10-23)

**Do not delete your own builder.** Put the two behind one switch, the game center's
as the default, so a revert is a config change rather than an emergency rebuild.

- **Make the switch a database row, not a deploy.** chessingo's `avatar-builder` is
  read by server and client and flips with
  `cgo flag avatar-builder off --target prod --apply --yes-prod`: no build, no
  roll, replicas follow within 10 seconds.
- **Gate the PICKER, never the display.** The switch decides which builder mounts
  and whether the session routes answer. It must not decide how a stored face is
  drawn, so that a revert keeps every face already picked. Render every stored
  family whatever the switch says.
- **Test the revert before you rely on it.** Switch to your own builder on QA, load
  signup, confirm your builder mounts with no errors and no game-center calls, then
  switch back. A switch nobody has flipped back is not a revert path.
- **Keep the stack buildable.** A switch with nothing working behind it fails
  exactly when it is needed. Whenever you touch code near your own builder, check
  the switched-off path still works.

**And do not remove your own picker before production can run the game center's
builder**: if production ships from `:latest`, a push that breaks your own path
leaves production signup with no picker at all.

---

## 5. Production keys and hosts

| | QA | Production |
|---|---|---|
| game center API base | `https://vipsallowed.hq.tyga.dev` | `https://community.tyga.games` |
| avatar session key | ingest-scoped | **signup-scoped** |

**Prove a key before you ask anyone to deploy it:** call the API with it for a
session that does not exist and expect **404**, then call without a key and
expect **401**. The 401 is what makes the 404 mean something.

**Production env is tyga-network's to set**, not yours. Ask with the value
delivered as a one-view SecretCarousel share, quote its fingerprint, and **pin the
image digest**: an env-only redeploy pulls whatever `:latest` is, and that is how
an unreviewed build has reached production before. Read both scopes back after
the roll (the running service and the stack config) and compare the fingerprint.

---

## 6. Erasure

**One front door: the game center.** A player asks there. A game contacted
directly points them there and does nothing else, because only the platform can
verify the person asking is the person whose data it is.

**The game center hard-deletes** email, credentials, magic-link tokens, display
name and handle (the handle is released), the face, profile, follows, bookmarks,
messages, and the links between the identity and every title.

**Every title hard-deletes** everything keyed by that `player.id`: progression,
ratings, records, head-to-head, inventory, and entitlements with no legal
retention requirement.

**Kept but de-attributed** ("former member"): public posts, comments and reviews,
because deleting them would rewrite other people's threads. De-attributed means
no name, no handle, no face, and no reversible pseudonym.

**Retained, because law requires it, and said so on the privacy page:**
- financial records (orders, licences, subscription periods, refunds) for the
  statutory tax period, detached from the identity
- security identifiers (IP address, device id) for **12 months**, then deleted
- backups, which age out on their normal rotation

### Your erasure receiver

```
POST /api/erasure        { player_id, request_id }    signed by the game center
```

- **Verify the signature and refuse anything unsigned.** An open deletion endpoint
  is a way to wipe somebody else's player.
- **Delete every row keyed by `player_id`.** Keep the financial ledger, detached.
- **Return 200 with per-collection deleted counts,** never a bare `ok`. A 200
  cannot tell "deleted 4 rows" from "found nothing and did nothing".
- **Idempotent on `request_id`**, so a retried webhook is a no-op, not an error.
- **Test both directions:** a known id deletes and reports counts; an unknown id
  returns zero counts rather than an error; an unsigned call is refused.

**The game center notifies every title the player JOINED,** not only the one that
created them. `provisioned_by` says who may *authorise* a deletion, not who must
*perform* it. That is why rule 6, reporting membership, is not optional.

---

## 7. Lawful basis

Chosen per purpose, the way Roblox's policy does it:

| Purpose | Basis |
|---|---|
| the account, sign-in, play, progression, boards | **contract**, Art. 6(1)(b) |
| security, fraud, anti-cheat, abuse, moderation | **legitimate interests**, Art. 6(1)(f) |
| aggregated first-party gameplay telemetry | **legitimate interests**, Art. 6(1)(f) |
| marketing email, wishlist, any personalised ads | **consent**, Art. 6(1)(a), withdrawable |
| orders, licences, tax records | **legal obligation**, Art. 6(1)(c) |

**Consent is never inferred from use.** That is the part of Roblox's policy that
third-party analysts criticise; we do not copy it.

---

## 8. The traps, each already paid for once

- **A key for the wrong scope fails as a 403 on the step you least expect.**
  Session reads work on the ingest key; creating a player needs the signup key.
- **A fingerprint in your own config file records what you intended to deploy,
  not what is deployed.** chessingo's production webhook ran a different secret
  from the one both sides' records named, for 30 days. Only the holder can
  measure what is live.
- **One negative control per CDN prefix.** "All avatars resolve" was reported for
  1628 members; two did not, and both were the only rows on a second bucket path.
- **Never badge a member as AI on a player-facing surface,** and do not rebuild
  the signal from any other field. Disclosure is at world level.
- **A one-view secret share dies on the read.** Redeem it and store it in one
  command, or the second command has nothing to store.
- **A stale sentence in your own docs can stall the work.** chessingo's avatar swap
  waited on "once their API ships" long after the API had shipped.

---

## 9. What is live, and what is not yet

| Piece | State |
|---|---|
| Avatar builder, both styles | **live** (QA and production) |
| Acceptance run | **passed** on QA, 2026-10-22 |
| Rebind to an existing account | **live on QA**, v1.0.265 |
| 18+ age gate | **live**, refusals final |
| Erasure endpoint at the game center | **authorised by Joe, being built** |
| Recording which titles a player joined | **not built yet; it blocks the erasure fan-out** |
| Sign-in handoff (signed identity to the game) | **requested, not live** |

Until the last three are live, every title runs the interim shape: its own
accounts, the game center's avatar pick, and no real player provisioned.

---

## 10. Checklist for a sister game

- [ ] Guests can play with no account.
- [ ] Your terms say 18+.
- [ ] The game center's builder is the default, and your own sits behind one switch
      that is a database row, not a deploy.
- [ ] Acceptance run done on QA, with the step 3 and step 5 hashes matching.
- [ ] Production has the game center host and a signup-scoped key, read back by
      fingerprint after the roll.
- [ ] Your own builder KEPT behind the switch, and the revert tested on QA.
- [ ] `POST /api/erasure` built, signed, idempotent, acking with counts, tested in
      both directions.
- [ ] Membership is reported to the game center on a player's first play.
- [ ] No real player moved onto game-center identity before the erasure endpoint is
      live.
- [ ] Your privacy page names the game center as the place to ask for erasure.

---

**Sources:** Roblox creator docs,
[About GDPR and CCPA](https://create.roblox.com/docs/production/publishing/about-GDPR-and-CCPA)
and [Automate right to erasure requests](https://create.roblox.com/docs/en-us/cloud/webhooks/automate-right-to-erasure).
vipsallowed's integration guide for the API detail:
`https://prodmedia.tyga.host/public/tyga.cloud/landing/vipallowed.com/docs/avatar-integration-latest.html`.

**Not legal advice.** The privacy page that covers the fleet should be read by a
lawyer before it ships.
