# Changelog

All notable changes to the TygaZen SDK (`com.tygazen`).

## 0.40.2 — 2026-12-31

Clips quit round 5, a picture-source switch for black clips, faces on board rows, CLAIM's answers whole on a short
screen on its side, and the wishlist as data for a game's own UI.

- Light glass: a theme switch to turn the frozen picture off (BUG-2026-1231-0493, Cropsicles). The light glass under the
  sign-up card and the founders board was ONE blurred grab of the cameras taken when the page opened and kept for its
  life, so a panel that was up at that moment (YOUR TYGAZEN, MENU, a clan panel) showed blurred and still inside the card,
  and an animated backdrop the game draws in its own UI never moved behind it. `TygaZenTheme.glassGrab` (default `true`,
  as through 0.40.1; served as the theme block's top-level `glassGrab: true | false`) set `false` takes no picture: the
  card's glass and the founders board draw the translucent white tint only (its alpha by the text rule, never raised to
  hide a HUD, since the game draws its own glass under it) and no background image, so the game's own live backdrop
  shows through. The grab is also no longer trusted when it pictures nothing: a grab that comes back as one flat colour
  (the cameras drew only their clear colour, the opaque grey slab over the Founders board on Linux 1920x1080, whose
  backdrop is in no camera) is dropped and the tint is drawn instead, as on any other grab failure. A live per-frame
  source the game supplies is planned for 0.41.0 (UI GDD 21.3 path A). README: new "Theme switches" table.
- Tests: EditMode `TitleThemeTests` (the key read, mapped, its default, and that it survives `Legible()`; a flat grab is no
  picture); PlayMode `Ui040Tests` (glassGrab off on the founders wall and the first page: no picture taken, no grab
  element, no background image on the glass, a translucent white tint; a flat grey grab keeps the tint; control: on still
  frosts).
- Face builder focus (BUG-2026-1231-0096, reported on web 0.46.1): checked here, not affected. A pick by Enter redraws the
  card and focus is put back on the replacement of the picked cell or swatch (`KeepFocus` / `PlaceFocus`); PlayMode
  `KeyNavScreensTests.Bug_0096_a_picked_cell_or_swatch_keeps_focus_and_the_arrow_moves_on` now holds it, with the next
  arrow key moving on from the pick.
- Your own UI: wishlist and founders as data. `TygaZen.Wishlist` now carries the data calls beside `Show`, written as
  `TygaZen.Founders`' are (a `Coroutine` back, `done` as an `Action`, on the SDK's runner) and named as the web SDK's:
  `Count(done)` (`WishlistCount`), `Tree(node, done, viewer = null, cursor = null, limit = 0)` (`WishlistTree`), `Me(id,
  done)` (`WishlistMe`), `Signup(email, done, options = null)` and `SignupMember(personaKey, done, options = null)`
  (`WishlistSignup`). Each wraps the `WishlistClient` method of the same name on `TygaZen.Config`, so a game no longer
  builds the client itself. No key, as before. `Tree` keeps the answer's title look, as `Founders.Wall` does. The
  screens are optional: README's new section "Your own UI: wishlist and founders as data" lists every wishlist and
  founders data call, the badge art for your own rows, an example, and the copy rule (the hub's count, goal and
  milestones shown as served, and the founder badge on every founder).
- Tests: EditMode `WishlistDataTests` (the statics, their parameters and return type, one per `WishlistClient` read, the
  web SDK's names on both facades, every answer type public with public fields); PlayMode `WishlistFacadeRequestTests`
  (each static sends what the client sends, against a stand-in game center, and a refused call sends nothing).
- Clips quit, round 5 (BUG-2026-1230-0194): the quit line's `gpu-freed` counts every render texture and texture freed by
  any path (a capture's own stop freed both before the quit sweep ran, so it read 0 on Nitro's runs), and adds
  `gpu-swept` (what the quit sweep reached) and `gpu-live`. The recorder no longer leaves its scaled texture as the active
  render target after each frame, and every texture is detached (the active target, any camera's target) before it is
  released and destroyed.
- Clips: a fifth diagnostic switch, `-tygazen-clip-source-screencapture` (or `TYGAZEN_CLIP_SOURCE_SCREENCAPTURE=1`), for
  black pictures with real sound (BUG-2026-1231-0251, Linux Vulkan): the picture's source is
  `ScreenCapture.CaptureScreenshotAsTexture` at end of frame instead of `CaptureScreenshotIntoRenderTexture`; the same
  downscale, read-back and encode follow. Off unless named; the default is unchanged. The quit line now says which source
  ran (`source=blit`, `screencapture` or `none`, and `source-pictures=`). README's switch table lists it.
- `LeaderboardEntry.avatarUrl` (FEAT-2026-1231-0043): every board row carries the member's hub face on the CDN, null or
  empty for a key with no member (game center 1.0.599 and later; empty from an older one), as `NationContributor` already
  did. One image per row: no face read per row.
- CLAIM YOUR PLAYER on a short screen on its side (BUG-2026-1230-0521, Cropsicles at 844x390 in its framed card): when the
  human check's answers would end under the work column's fold at rest, the title line ("CLAIM YOUR PLAYER @handle")
  moves to the head of the player's column; if the answers still do not fit, the player's column narrows to 30% of the
  card so they take fewer lines. Email, date of birth and every answer then show whole without scrolling. The answers
  keep their 44-point height and candy padding, wrap balanced between words and are never cut with "...". A screen where
  they fit is unchanged. The limit: at 740x360 a framed card with a 16-point type floor still needs a third line of
  answers.
- CLAIM at 844x390, round 2 (BUG-2026-1230-0521, Cropsicles rc9: the 0.40.0 layout again, WHICH ONE IS A JOB? with the
  right answer on the line under the fold). The fit only checked when the answer row itself was laid out again. In the
  game's hud font, BACK and SEND MAGIC LINK did not fit side by side once measured and stacked after the answers were
  laid out, which took a button row's height from the work column while the answer row stayed where it was, so the
  check never ran again. The fit now compares the last answer's bottom (with the view scrolled to the top) with the foot
  of the scroller the answers are in, whatever card or frame holds it. It checks again when the answer row, any
  answer, that scroller, its viewport or the card moves, and at 0, 60, 250, 500 and 1000 ms after the page is drawn (a
  game font's metrics or a frame's art arriving late). The layout is not chosen in advance from the window's shape: a
  short wide screen whose answers fit keeps the title at the head of the work column (UI GDD 7d.4). The limit: at
  740x360, a framed card whose buttons stack does not fit even at level 2 (38 points over).
- Seat screens (Cryst-9 at 1920x1080 and 1688x780, its wide display face with UpperHeadings): TAKE YOUR SEAT wrapped to
  two lines in a box only as wide as the text measured on one line, with half the card empty either side. The box kept
  one line's height, so the heading ran over PLAYER 2 and the first line of the body. The heading of A, B (WHO'S
  PLAYING?) and C (CHECK YOUR EMAIL) now takes the card's full inner width with its words centred. It wraps only
  between words: a word wider than the line makes the size step down until it fits, never below the tier's floor and
  never cut with "...". Its box grows to hold every line, checked again after a game's font loads late (as the wizard's
  headings), so what comes after it moves down. The web SDK's seat heading was already full width on one line, scaled
  to fit.
- Tests: `WizardSpaceTests.Bug_0521` adds 4 and 6 answers and the framed card whose actions stack after the answers'
  last layout (the rc9 case). It failed on 0.40.2 before this fix (844x390: "CONTROL: the fit stepped in, was 0", and
  the last answer at 272 under the foot at 233). `SeatScreenTests.Seat_headings_take_the_full_width_and_push_the_body_down_when_they_wrap`
  at 1688x780 and 1920x1080 with a wide face and the long headings: the heading is the card's inner width, holds its
  lines, breaks only between words, is never ellipsed, and PLAYER 2, the heading and what follows do not overlap. It
  failed before this fix (the heading 220 wide in a 623 card).

## 0.40.1 — 2026-12-30

Lists that load themselves, a wishlist that never shows 0 when it could not be read, six fixes to the 0.40.0 screens, and a
clean quit with clips on.

- Founders wall: the next founders load by themselves as the player nears the end of the wall (FEAT-2026-1230-0043). A
  slim loading line shows while they come, a Retry row if a batch fails, and an end line once every founder is shown.
  Each founder has one card, and the wall keeps its place as cards are added. Nothing is read offline.
  `FoundersWallOptions.autoLoad` (default true); `autoLoad = false` keeps the Show more button as before.
- Wishlist people lists (a node's supporters, See all's list) load their next batch the same way, using the game
  center's paging (`WishlistTreeOptions.autoLoad`, default true; `false` draws a Show more button). A game center that
  does not page yet serves the whole list, as before.
- Wishlist paging: `WishlistClient.Tree` and `TreeUrl` take the game center's cursor for the next batch and an optional
  batch size (`limit`, at most 200), the same as the web SDK's `Wishlist.tree(node, { cursor, limit })`.
- A failed wishlist read never draws "0 supporters" (FEAT-2026-1230-0046): the last tree read this session is shown again
  with a note that it may be out of date and a Retry button; with nothing kept, the count and goal step aside for the
  reason (could not be read, or offline) and Retry. New lines for all of this are in the served copy and the options.
- Founders wall: the board behind the text is the frosted light glass over a blurred picture of the game, so the body
  copy, the count and the member rows read on every game background (BUG-2026-1230-0345).
- Sign-up first page: the glass stays inside the game's frame art, and the card never runs past its room; when it cannot
  fit, its content scrolls inside the card (BUG-2026-1230-0346).
- One scroll bar only: SDK scroll views never draw Unity's own scroller next to the SDK's (BUG-2026-1230-0347).
- Icons drawn as shapes, never as font glyphs a game's font may lack: the country chevron, EDIT COVER's pencil, the
  wishlist card's close mark and the breadcrumb separator (BUG-2026-1230-0348).
- MAKE IT YOURS: every option grid shows at least one whole row of tiles; when the card cannot hold everything the page
  scrolls as a whole (BUG-2026-1230-0349).
- Wishlist map on a short screen on its side: the goal card ("68 harvesters" and the next reward) is never narrower than
  its longest word, so no word breaks mid-word; when the room between Close and the sign-up card is too narrow, the goal
  card moves under Close and uses the whole left side (BUG-2026-1230-0435).
- No SDK text is ever cut with "...": EDIT COVER's card lines wrap at whole words (and the card takes the width they
  need), and the pad keyboard's echo of what is typed wraps instead of losing its start (BUG-2026-1230-0408).
- Clips: quitting the game with clips on now always exits (BUG-2026-1230-0194). At quit the recorder stops, the
  encoder's Stop is called once, the audio tap is removed, pending GPU read-backs are drained and every clips request
  still out is aborted; nothing new starts once the game is quitting.
- Clips: one quit line describing what was running before and after teardown, written to the log and, when set, to
  `TygaZen.Clips.QuitLogPath` (or `-tygazen-clip-quit-log <path>` / `TYGAZEN_CLIP_QUIT_LOG`). Encoders can report what
  they are running through the new optional `IClipEncoderLive`. Footage saves and uploads are logged per moment.
- Clips: at quit every render texture and texture the capture made is released, and pending GPU work is flushed and
  waited for once more. New diagnostic switches, off unless named, turn off one piece of the capture each to narrow down
  a quit problem: `-tygazen-clip-no-readback`, `-tygazen-clip-readback-sync`, `-tygazen-clip-no-audio` and
  `-tygazen-clip-no-rt` (or the matching `TYGAZEN_CLIP_*` environment variables; see the README table).
- Clips: an optional Linux recorder, contributed by the Nitro Renegade team (FEAT-2026-1230-0033), in its own assembly
  `TygaZen.Clips.Linux`. It registers only in a Linux player with ffmpeg on the PATH.

## 0.40.0 — 2026-12-30

The new sign-up and wall look, and clips that belong to the signed-in member.

- Sign-up first page: the Tygazen crowd as a wallpaper inside the card, with the faces sharp and the main face in the
  middle. The crowd pops in once when the page opens, then stays still.
- Light glass: the card is frosted glass over a blurred picture of the game behind it, light rather than dark, with the
  text colours adjusted so they stay readable over whatever the game shows.
- Candy buttons: buttons, chips, the customise tabs and the human-check answers are glossy 3D pills that press down when
  tapped. The fonts are bundled with the package (Chakra Petch for buttons, Luckiest Guy for page titles, Bangers), with
  their licences.
- Animated headings: page titles draw in the title look (or the game's own heading font) and pop in once when shown;
  they stay still when the player prefers reduced motion. Long step pages show a scroll bar and a fade at the foot.
  The letter-by-letter gradient and pop need Unity 6000.3 or newer; on an older Unity the titles keep the title look
  and draw as whole words. The package still supports Unity 2022.3 and up.
- Founders wall: the founders count is always a number in the heading face, and the "Early supporters" line keeps to
  one line inside the game's frame. Supporter chips on the wishlist are small candy pills.
- Layout fixes at 844x390: date-of-birth boxes show their placeholders whole, the EDIT COVER grid keeps whole tiles, and
  the report sheet and blocked list are drawn opaque so the game's HUD no longer shows through.
- Clips: every clip event now carries the signed-in member's personaKey, so the game center publishes the clip under
  that member (a guest's events carry none, and a different personaKey set by the game is replaced with the member's).
- Clip consent is kept per member: each member is asked once and never inherits another member's answer on the same
  device; switching back restores their own answer. A guest is never recorded. The old device-wide answer is cleared and
  the next member is asked again.
- Keyboard: the on-screen keyboard no longer closes on its own while a field is being typed in.

## 0.39.1 — 2026-12-28

The EDIT COVER sheet with a real catalogue (BUG-2026-1228-0580, Cropsicles on 0.39.0 against QA, a 1920x1080 Linux
window, 75 covers). Reproduced first in a bare host with no bridge (`CoverSheet0580Tests`: 75 covers in 7 tagged groups
at 1920x1080, 1280x720 and 390x844, the default theme and a framed Cropsicles-like one). GDD 17.2 as written; no new look.

- The sheet stays on the screen and SAVE / Cancel are always there (items 1 and 2, the SDK's). On 0.39.0 the whole
  sheet was one scrolling page: with 75 covers it ran 5,000 to 13,000 units down, so SAVE and Cancel sat at its very
  foot and a touch player had no way out. Now the sheet is one card inside `Screen.safeArea`, never taller than the
  screen: EDIT COVER and the preview fixed at the top, the grid of covers the only part that scrolls (its own
  `ScrollView`: wheel, touch drag, and a pad's focus brings a cell into view), the error line and SAVE / Cancel pinned
  at the foot. A centred card on a tablet or desktop (up to 960 wide, as before); on a phone a sheet that rises from
  the bottom, full width, rounded top. The preview never takes more than a quarter of the height, so the grid keeps
  rows even in a host that scales the page panel up 1.5x (measured). A tap on the dim outside the card is Cancel, as
  on the web sheet.
- The panel is one unit one point (item 5, the SDK's): the sheet used a fixed 1280x800 reference, so the 20-pt desktop
  floor drew at 18.9 px at 1920x1080 ("LEVEL 1 · 0 STARS", the group headings) and 12.6 px at 1280x720. It now takes
  `TygaZenTheme.PanelReference`, as the founders wall and the wizard; every text on the sheet measures at or above
  `TygaZenTheme.FleetFloor` at all three sizes, also under a theme that asks for 12.
- No pick and no face is never an empty box (item 4, the SDK's): the preview shows the cover worn, else the game's
  declared default (`TitleCoverCatalogue.defaultId`, or a cover marked `isDefault`), else the Tygazen default banner
  the SDK draws itself (`tz-cover-default`: a sky in the game's accent over a pixel skyline, stable per member, no
  network needed); the face shows the handle's initial (`tz-cover-initial`) until its picture is in. The game profile
  card (`Covers.BuildCard`) draws the same.
- A tap changes the sheet in place (item 3): on 0.39.0 the ring and the preview DID follow a tap in a bare host (tap by
  pointer at each size), but every tap rebuilt the whole sheet, all 75 cells and their pictures. Now a tap moves the
  ring and swaps the preview's banner only (`CoverCard.SetCover`), so the cell pressed stays the same element, the
  pictures stay loaded and the grid keeps its place. A host that loses the next release after a rebuild has no
  rebuild to lose it in.
- `TygaZen.Covers.SheetElementName` = `"tz-cover-picker"` (item 6): the root element of the EDIT COVER sheet and of
  the picker, now a documented public name (also `CoverPickerScreen.RootName`), in the XML docs of `ShowEditor`.
- Not reproduced in the SDK: the wheel. On 0.39.0 in a bare host ten wheel steps over a cell, and a touch drag, moved the sheet (it was
  one long `ScrollView`), and 0.39.1 moves the grid. 162 steps with no movement is the host's input path.

## 0.39.0 — 2026-12-28

Cropsicles' JUICE list (unity-demo-game, 28 Dec, iPhone XS / iPhone 17e simulator / iPad), the three items that are
rules already signed off; no new look.

- Founders wall on a phone: every line of text sits on glass (FEAT-2026-1228-0026). On a themed wall whose card lets
  what is under it show (the game's `panelFrame` art, or a `Panel` with alpha under 1) the body text sat straight on
  that board, un-dimmed. There the board is now dimmed inside the frame (`tz-founders-board`, the card's own colour at
  50%) and the heading, the count, the founders panel and the line under the call to action each sit on a glass
  sub-card (`tz-founders-glass`, the card's colour at 72%, raised toward opaque when a text colour cannot otherwise
  read). The text colours are nudged to 4.5:1 against what is really behind them: the glass over the dimmed board over
  the page, or over art, over its darkest and lightest (black and white), since the SDK cannot know the art's pixels. A
  wall on an opaque flat card draws exactly as 0.38.2 (the card is the glass there); `dimOverGame`, the page colour,
  the served card and the wall's own palette are unchanged.
- Text floors 14 phone / 18 tablet / 20 desktop on every SDK page whatever a theme says (FEAT-2026-1228-0027).
  `TygaZenTheme.MinText` now RAISES the fleet floor and never lowers it (a theme asset or a served `type.floors` of 12
  drew the wall's and the wishlist's body at 12 px in a 1920x1080 window); `TygaZenTheme.FleetFloor(tier)` is the fleet
  floor. No text is cut or ellipsed any more: the last ellipses (a board handle at the floor, the flag field's country
  name, the report sheet's name and pills, the blocked list's handles) wrap whole and their plate grows. Every
  auto-width pill on the founders wall (Show more, the call to action, Retry) and the wishlist (See all, Copy, Recentre)
  keeps its label at most 62% of the pill, as CLOSE (BUG-2026-1223-0930).
- Sign-up / log-in on a phone held upright (FEAT-2026-1228-0028): measured, the card in the game's panel frame has all
  four edges inside `Screen.safeArea` at 1125x2436 (132 / 102 px insets) and 720x1600, sign-up and log-in, framed and
  default; no layout change was needed. The SDK draws no corner buttons on that page (every button it draws is on the card).
  A game that hides its own corner buttons while the page is up does it between its `Signup.Show` / `ShowLogin` call and
  the `onDone` callback, which also fires (with null) when the player closes the page.
- Tests: PlayMode `JuiceRulesTests` (the floors in drawn pixels on the wall and the wizard at 390x844, 820x1180 and
  1920x1080 with a theme asking for 12; the wishlist in panel units; 62% on every wall pill; the wall's glass and its
  4.5:1 against what is behind each text at 1125x2436 and 390x844, frame art and a see-through card, with the opaque-card
  control; the sign-up / log-in card inside the safe area). `WizardLegibilityTests`: an extreme board handle at the floor
  now wraps whole instead of ellipsing. `verify.py` greps the built DLLs for `FleetFloor` and the glass names.
  Full PlayMode on 6000.3.20f1: 589, 558 pass, 27 skipped, 4 fail (CiRenderTests png and Fixes0353 390x667-notch fail the same on 0.38.2; WishlistPortraitTests Show_picks the same as 0.38.1; SoftKeyboardTests escape passes on its own, an order flake). EditMode 299 (298 pass, 1 skipped).

## 0.38.2 — 2026-12-28

- Esc is BACK in the shipped package (unity-demo-game BUG-2026-1226-0005: Esc on the Cropsicles WebGL sign-in page did
  nothing while the on-page BACK worked). The shipped DLLs are built once for every platform with no Unity scripting
  defines, so the per-frame Esc read behind `#if ENABLE_LEGACY_INPUT_MANAGER` was missing from 0.38.1.
  `NavPads.EscapeDown()` reads Esc at run time (the Input Manager, else the Input System keyboard) on the wizard (the
  Log in step with its field focused or not), seat, safety sheet, wishlist, founders wall and blocked list; one press is
  one back. The cover sheet takes Esc too: Cancel in the editor, Close in the picker.
- No `#if` in the precompiled package (BUG-2026-1228-0226): gamepads drive SDK navigation again (Input System pads by
  reflection, else the Input Manager), the macOS window scale and pad map follow `Application.platform`, the WebGL clip
  upload is chosen at run time, and the Unity 2023 members (field placeholders, `FocusController.IgnoreEvent`) are found
  by reflection. The iOS clip encoder ships as source under Plugins/ and was right already.
- A full-screen page's CLOSE closes on one tap anywhere on its drawn pill (BUG-2026-1228-0255, Cropsicles iPad):
  measured at iPad sizes (1640x2360, 2048x2732, both ways) in the default look and a framed game look, and with the page
  grown under the finger mid-press; the hit area is the drawn pill in every case (PlayMode `CloseHitTests`).
- Release check: `verify.py` fails on any `#if` outside Plugins/ not on its allow-list, and greps the built DLLs for the
  members these fixes need.

## 0.38.1 — 2026-12-27

- EDIT COVER sheet, Chessingo's six asks (27 Dec), all ruled yes and aligned with web and Godot:
  (a) `TygaZenTheme.CoverColumns` (1-4; 0 = by width, 3 / 2 / 1) and `CoverPickerOptions.columns`; a group never leaves
  a lone tile when fewer columns avoid it (4 covers at three columns lay out 2 x 2; `CoverPickerScreen.GroupCols`).
  (b) Cancel and SAVE are one width (the wider word; equal halves on a phone) and take `CoverButtonHeight`
  (0 = 52, never under 44). (c) A disabled SAVE reads: full opacity, its fill 45% of Accent over the card, its label
  `DisabledInk` (new), else AccentInk, else white or black, at 4.5:1 or better. (d) `TygaZenTheme.SecondaryStyle`
  (`PillStyle.Filled` | `PillStyle.Outline`: a 2-pt Ink border, no fill) for Cancel and Close. (e) The sheet opens at the
  worn cover's group when it sits below the first screen, with the fold fade at the list's foot. (f) A theme without a
  card (Panel alpha under 1) or a dim gets the SDK's dark card (`CoverPickerScreen.SheetPanel`) and the 0.55 dim, never a
  see-through backdrop. A served `colors.disabledInk` maps to `DisabledInk`.
- The Reveal keeps its one pill (7d.2's one-line caption on a phone): Skip while the morph plays; a Reveal still running
  after `WizardScreen.RevealWayOnSeconds` (6 s: a slow or stalled rig) turns it into Continue, the same action, so a player
  is never left with only Skip (BUG-2026-1227-0102 item 2; as web 0.43.1).
- Tests: PlayMode CoverSheetRulingTests (11) and WizardRevealScreenTests.Continue_beside_Skip_goes_on_to_done (fails on
  0.38.0: no Continue pill; CoverSheetRulingTests do not compile on 0.38.0).

## 0.38.0 — 2026-12-27

- COVER ART (hub FEAT-2026-1227-0088, UI GDD 17, Joe signed off 27 Dec; Chessingo's request): a player picks a 6:1
  banner for their game profile card, LinkedIn's cover-photo pattern. `Covers.BuildCard` / `CoverCard`: the banner across
  the top of the card, the face over its bottom-left edge, a pencil on the member's own card. `Covers.ShowEditor`: the
  EDIT COVER sheet, the card's preview over the game's catalogue grid (grouped by tag), a tap previews with the ring,
  SAVE writes and closes, Cancel writes nothing, a failed save keeps the sheet with the reason. `Covers.ShowPicker` /
  `BuildPicker`: the bare strip. Reads and writes: `TitleConfig.Covers` (the title's catalogue, or Tygazen's own set
  when the title has none: `source`), `TitleCover.UrlFor(px)` (768 / 1344 / 2688 by width), `Profile.Cover(pk)`,
  `Profile.SetCover(pk, id | null)` (PUT /api/v1/players/<pk>/profile/cover), `ProfileResult.cover` / `hasCover`.
  Covers, picks and defaults are per game: a game lists, stores and reads only its own. Needs game center 1.0.566+
  (QA today; prod with the next prod roll).
- Tests: EditMode CoverTests 6/6, ProfileWriteTests 9/9; PlayMode CoverPickerTests 6/6 (none compile on 0.37.1).

## 0.37.1 — 2026-12-27

- WISHLIST FIELD: ZOOMING OUT STOPS AT THE TEXT FLOOR (BUG-2026-1226-0287, Cropsicles Steam 1792x1120): a wheel or a
  pinch could zoom the field out to 0.35, which drew the pill names at about a third of the size they were laid out at,
  under the tier floor (20 pt on a desktop). GDD 11.1: the text never shrinks under the floor. Zooming out now stops
  where a pill's name reaches the tier floor (the minimum zoom is the floor over the pill font, so 1 when the field
  already draws its names at the floor); zooming in is unchanged (up to 2.2). Labels are never hidden: the field keeps
  its text and pans instead. Same rule in the web SDK (main, next web release).
- NO "No Theme Style Sheet set to PanelSettings" LOG (BUG-2026-1226-0286, Cropsicles Steam): the wishlist tree, the
  founders wall, the wizard, the consent card, the report / block sheet and the blocked list handed their UIDocument an
  empty PanelSettings and themed it a line later; the document makes its panel in between and logged the warning on
  every open. Each now builds a PanelSettings that already carries the package theme and then hands it over
  (`WizardScreen.ThemedPanel`, internal), as the seat screens always did.
- Tests (Unity 6000.3.20f1): WishlistTreeTests Zooming_out_never_draws_a_pill_name_under_the_desktop_floor (thirty wheel
  notches out at 1440x900: every pill name at least 20; on 0.37.0 the names are drawn at 7) and
  The_tree_and_the_founders_wall_open_without_the_no_theme_warning (with a control that proves the listener hears the
  warning; on 0.37.0 two warnings). EditMode 287 (286 pass, 1 skipped). PlayMode 554 (526 pass, 25 skipped, 3 fail:
  CiRenderTests png-per-screen (batch mode, known), Fixes0353Tests 390x667-notch rows (fails the same on 0.36.1),
  WishlistPortraitTests Show_picks_the_list "layout update is struggling" (fails the same on 0.37.0 under 6000.3.20f1)).

## 0.37.0 — 2026-12-27

- THE ROLL STEP RULING (FEAT-2026-1226-0104, Chessingo via unity2godot, ruled yes 26 Dec; as Godot v0.36.1 and web 0.43.0):
  - in the wizard's row of two pills the secondary (REROLL, BACK) is as wide as its MEASURED words (44 at least) and the
    primary (THAT'S ME, NEXT) takes the rest of the row; stacked (a phone in portrait) the primary keeps the full width
    and the secondary is centred at its own width. They were equal halves, or in proportion to the labels.
  - a selected cell (a face, a swatch, a flag) is the 3-pt Ink ring only: the check dot is gone.
  - the card's FACE is centred in the safe area: the card is lifted ShadowOffset off its shadow, so centring the pair
    left the face that far up and left (half that in portrait). Card and shadow now move together by the face's offset
    (the layout itself is unchanged); with a keyboard up the downward shift is dropped so the card keeps the room above
    the keys.
  - Tests: RollStepRulingTests (12: REROLL sized to its words, and the face centred, at 1280x800, 1024x1366 and 390x844
    with a notch and a home bar, default and candy; each of the 12 fails on 0.36.1); WizardTabUiTests now reads a ticked
    tile by its 3-pt ring and fails any tile that carries a dot (3 cases fail on 0.36.1). EditMode 287 (286 pass, 1
    skipped). PlayMode 552 (524 pass, 25 skipped, 3 fail: CiRenderTests png-per-screen (batch mode, known),
    Fixes0353Tests 390x667-notch rows shown (fails the same on 0.36.1's tree), SignInCodeScreenTests keyboard-stays-up
    (passes 22/22 on two reruns: timing)).
- QUIET ACTIONS ARE CHIPS, NEVER UNDERLINED WORDS (BUG-2026-1225-0534, Chessingo): the wizard's "Not now", "Already a
  player? Log in", "New here? Join", and CHECK YOUR EMAIL's "Send it again" and "Use another email" (also on the seat's
  code step) take the seat check's chip look: the field colour, a 2 stroke, fully round, 44 tall, as wide as the words,
  one centred row that wraps. The words keep their type role and weight. BACK and SIGN IN keep their widths.
  - Tests: QuietActionTests (6: SPAWN and LOG IN at 390 and 1440, default and candy; CHECK YOUR EMAIL default and candy;
    each fails on 0.36.1) plus a capture lane (TYGAZEN_CAPTURE_DIR). Wizard, seat, key-nav and type-slot classes: 170
    (166 pass, 4 skipped, 0 fail).
- `TygaZen.Account.OpenProfile()`: opens `<gameCenterUrl>/account/profile`, the "Edit on Tygazen" link, and answers the URL,
  exactly as `Account.OpenDelete()` does (nothing opened in CI mode). Signed in on the hub the member lands on the profile
  editor; signed out, the hub asks for their email or handle and the sign-in link lands there (it used to land on the
  feed). Needs game center 1.0.549 or later (BUG-2026-1225-0145).
- `TygaZen.Session.AdoptRenew(renewSecret)`: keeps the device renew secret your server got from
  `POST /api/v1/players/exchange { code, renew: true }`, so a player who came back on the browser redirect (`?tz_code=`)
  can `Session.Renew` next launch with no email. Until now only a sign-in the game waited for left a secret on the
  device. Kept as a claimed poll's is (file first, then PlayerPrefs). True when kept; false, nothing changed, when it is
  not a secret (the game center sends none for a seat's code or a code that already came with one); a different secret
  kept before is retired at the game center. Needs game center 1.0.549 or later (BUG-2026-1225-0146).
- Docs only: `Signup.Login` and `GameCenterClient.Login` / `Resend` say their `email` argument takes a username (the
  member's handle, a leading `@` allowed) or an email, as they always did (BUG-2026-1224-1234). The parameter keeps its
  name, so named arguments still compile.

## 0.36.1 — 2026-12-24

- NO PILL DRAWS A GLEAM (BUG-2026-1224-1220, the glass law of 5 Dec; the rest of BUG-2026-1223-0931): under `Gloss` the
  wizard's pill (a halo and a brighter core, `tz-gloss`, in the top 35%), the seat screens' pills, the report / block
  sheet's pills and the blocked list's pills each still drew a white bar across the top (8 to 38% opaque). None does now,
  done as 0.36.0 did it for the wishlist and the wall: the darker ring, the body in the theme's colour and the label's soft
  drop stay; only the gleam goes. The wizard keeps its ring and body structure (`PillInfo.body`); the disabled look no
  longer has a gloss to hide. No other pill in Runtime drew one (the wishlist's and the wall's went in 0.36.0).
  - Tests: NoGleamTests (4: the wizard, the seat screens, the safety sheet and the blocked list in a candy theme, every pill
    without an element named tz-gloss or filled translucent white; each fails on 0.36.0). WizardLegibilityTests' gloss
    band cases become `Candy_pills_draw_no_gleam_at_390x844` / `_1280x800`: no gleam, the ring, the theme face and the
    label's drop on every pill of spawn, customise and inbox.

## 0.36.0 — 2026-12-24

- SIGN IN SAYS USERNAME (BUG-2026-1224-0839, Joe 24 Dec): the log-in field is labelled "Username or email", the lead
  names the username, and an entry that is neither reads "Enter your username or your email". Nothing else changes: the
  game center already took a username (3-20 of a-z 0-9 _, a leading @ allowed) or an email on both sign-in doors.
- LOADING SKELETONS (FEAT-2026-1224-0160, Cropsicles 24 Dec; the same as @tygaria/tygazen 0.42.0).
  - THE WISHLIST: from the moment the screen is composed until the first tree answer is drawn (or the resting line, or
    the words' 1.5 s, as the web's data-copy="wait"), a faint field lies over the view (`WishlistTreeScreen.SkeletonName`,
    "tz-skeleton", takes no input): on the map three ring outlines and a small filled centre round the middle in the
    look's line colour, in portrait five row bars in the column instead; on both the goal card's two bars and the join
    panel's bars (kicker, heading, a line, two fields, the pill in the accent). The real goal card and panel wait under
    it, hidden. It was an empty box until the answer. A Redraw mid-boot (the title's look) composes it again.
  - THE FOUNDERS WALL: the count is a bar the count's height and 4.5 times its size wide (`tz-count-skeleton`), the label
    empty, until the first read answers or fails; it was "…". On one glass (a themed wall) the 12 skeleton cards have no
    fill, so each holds a faint fill bar in the cell line colour.
  - THE BARS PULSE their opacity 0.35 to 0.7 over 1.2 s and hold still at 0.5 under reduced motion: the wishlist's
    `reducedMotion` (now documented), and the new `FoundersWallOptions.reducedMotion` (default false; TygaZenTheme's
    ReducedMotion holds it too). Laid out by styles alone: nothing reads a size.
  - Tests: LoadingSkeletonTests (5: the map's and the portrait's skeleton while the read is held and gone after the
    answer, the resting path, the wall's count bar before the read and the count after, reduced motion holds the bars
    still over 1.5 s with a pulsing control).
  - THE SKELETON STANDS WHERE THE REAL CARDS WILL (the sign-off captures, 24 Dec): full screen, the skeleton's goal card
    lay over Close (portrait: the column started at the top; the map on a narrow screen: a centred 60% card). The skeleton's
    cards now follow the real cards laid out under them: portrait from where the header starts, under the top bar; the map's
    goal card in the real card's band (beside Close when narrow) and its panel at the real panel's left and width. The map's
    rings draw smaller, whole, 16 inside a view narrower than them. Nothing the skeleton stands for showed beside it before
    or after (no goal card words, panel frame, count, See all or crumbs). Tests: LoadingSkeletonTests 8 (the full-screen map
    at 1280x720 and 390x844 and portrait at 390x844: only Close's words beside the skeleton, the goal card clear of Close,
    the cards on the real ones, every bar and the rings 16 inside the sides); LoadingSkeletonCaptureTests (the capture lane,
    TYGAZEN_SKELETON_CAPTURE_DIR).

- THE FOUNDERS WALL AND THE WISHLIST, CROPSICLES' 23 DEC FINDINGS (unity-demo-game; the same in @tygaria/tygazen where the
  web draws it).
  - ONE GLASS LAYER (BUG-2026-1223-0932, 0933 its duplicate): in a game's theme the founders panel under the grid drew
    the theme's Field and each founder its CellBg, two darker panels inside the framed glass. Both draw no fill now
    (`FoundersWallScreen.OneGlass`): the frame's glass runs edge to edge and a founder keeps its CellStroke hairline. The
    texts already read on the frame's Panel. A wall whose colours the title sets (`FoundersWallOptions.colors`) is unchanged.
  - BACK ON THE WALL (BUG-2026-1223-1042): Escape, Android's back and a pad's cancel did nothing on the wall when nothing
    in it had focus (the wishlist got this in 0.32.5, the wall did not). New `FoundersWallScreen.SystemBack()`: the wall
    shown full screen closes, once a frame; Esc and the event system's cancel reach it from the wall's root, and the
    legacy Input Manager's Escape (Android's back key) is polled as the wishlist's is. Built into the game's own UI
    (`Build`) it does nothing: that back is the game's.
  - A FAILED READ KEEPS THE LAST WALL (BUG-2026-1223-0935; UI GDD 6.2 offline: the last copy): the wall read "--" over an
    empty band. The first page of the last answer the game read for the title (in memory, per game center, title and
    test mode; never stored) now opens the wall at once while it is read again, and a read that fails keeps the wall
    drawn with the reason and Retry over it (`tz-founders-stale`). With no wall read yet the count and its noun step
    aside (never "--", Q9) and the reason and Retry show as before. A Reload with a wall drawn keeps it until the answer.
  - A FACE WAITS AS THE HANDLE'S INITIAL (BUG-2026-1223-0935): a founder's ring was empty for about 5 s while its
    picture loaded (and for good with none); it now holds the handle's first letter in the Heading face, Muted, until
    the picture lands (WizardScreen.NeighbourRow's tile: never an invented face).
  - 16 FROM THE EDGES (BUG-2026-1223-0934, UI GDD 4): the wall's frame on a phone sat 8 from the screen's edges, now 16
    (two founders a row still fit at 390x844); the wishlist's signup card sat 12 from the window's right and bottom,
    now 16 (`WishlistTreeScreen.SignupEdge`; the web's card sits 16 to 19 from them), and 12 above a keyboard as before.
  - NO GLEAM ON THE WISHLIST'S AND THE WALL'S PILLS (BUG-2026-1223-0931): under `Gloss` their pills (WISHLIST, SEE ALL,
    CLOSE, Copy, Recentre, Join the wishlist, Show more) drew a white bar across the top; the web SDK's wishlist and wall
    never drew one, and the title's look has none. Gloss keeps the darker ring and the label's soft drop there. The
    wizard's pill is unchanged.
  - CLOSE WIDENS ITS PILL (BUG-2026-1223-0930): the wall's and the wishlist's CLOSE label took 64-72% of its pill (72.7%
    measured at 1280x720 and 1920x1080 in Cropsicles' theme). Once laid out, the pill's side padding grows until the label
    is at most 62% of its width (`FoundersWallScreen.FitLabelShare`, `LabelShare`); the word is never shrunk or cut.
  - THE MILESTONE BAR FILLS TOWARD THE NEXT MILESTONE (BUG-2026-1223-0936): it filled toward the last one (68 of 25,000
    on prod: 0.27%, an empty bar under "Next: ... at 1,000"); now toward the one its line names (6.8%), full once every
    milestone is reached (`WishlistTreeScreen.GoalFill`). The served goal copy itself is the hub's (fixed there).
  - Tests: CropsiclesWallWishlistTests (9: BACK with nothing focused and twice in a frame, built-in control; the kept
    wall with Retry, no "--" with none; the initials; the frame at 390x844; no gleam and CLOSE at most 62% at 1280x720 and
    1920x1080 on the wall and the wishlist; the signup card at 16; the bar's fill). FoundersWallCaptureTests also
    captures the wall opened again while its read fails (`founders-unity-failed-<size>.png`).

- THE REVEAL'S BODY HOLDS 0.70 OF THE CARD IN A SQUARE TILE (the Godot port's 1/30 s sampling found 0.698 at 820x1180,
  at exactly 2.000 s: the cubes' flight with the body's back to the camera; the test's 0.25 s grid stepped over it).
  The Reveal's fit is bound by width in a square tile (a tablet or phone in portrait, a phone on its side), and that
  width was the cubes' pop toward the viewer as the body turns (0.909 of the frame; the body and the wave 0.80), so the
  body got 0.865 of the height; at yaw 180 the toes and brim turn away and it projects 4% shorter. The fit now brings
  the cubes' width to `BodyPreview.CubeFill` 0.94 of the frame; the body, the wave, the flat face and every height keep
  Fill 0.91 (one rule: limit = max(body box w, body box h, cubes' h, cubes' w x 0.91/0.94)). The camera still holds from
  the first frame; no face zoom. Least body share, seeked every 1/60 s / every played frame: 820x1180 0.717/0.718 (was
  0.695/0.699), 390x844 0.659/0.659 (gate 0.63), 844x390 0.754/0.756, 1280x800 and 1920x1080 0.717/0.718 (unchanged,
  bound by height). Least margin inside the tile: 0.027 in the square tiles (was 0.042; gate 0.02), 0.044 on desktop.
  Tests: WizardSpaceTests.Reveal_body_is_70_percent_of_the_card samples every frame of the morph and also seeks it
  (MorphReveal.Apply with the clock held) every 1/60 s from 0 to 3.2 s; both are gated. Reveal_body_inside_the_card
  now also runs at 820x1180 and 844x390.

- A SERVED PAGE NO LONGER SWITCHES OFF dimOverGame (UI GDD 15.1, Joe 22 Dec, Tygaria FEAT-2026-1221-0124; the web SDK's
  pageKeys already behaves this way). Any title may choose the card over the dimmed game. When the game's own theme sets
  `TygaZenTheme.dimOverGame` (on `TygaZen.Theme` after an Init with no theme, so the served look applies), it now holds
  when the title serves a look: a served `colors.page` sets the theme's Background but leaves dimOverGame alone, so the
  wizard and the seat screens draw the dim (black at dimAlpha) with the card in the served `colors.card`. Without
  dimOverGame the served `colors.page` fills the page, as before. The report sheet and the blocked list keep their
  see-through dim (unchanged). No new key. Test: DimOverServedTests (390x844 and 1280x800, wizard and seat).

- THE ADOPTED GUEST, ITS REFRESH, "NOT YOU?" AND DELETE MY ACCOUNT (hub FEAT-2026-1209-0077, the same surface as
  @tygaria/tygazen d80c6e5 and Godot; methods only, no new UI). `TygaZen.Session.AdoptGuest(GuestAnswer)` keeps the
  hub's POST /api/v1/players/guest answer (your server's; `GuestAnswer` maps its fields by name and is never renamed in
  the shipped DLL) in memory only, never PlayerPrefs or a file; it answers false, and changes nothing, for null,
  `guest` not true or no `signupToken`. `TygaZen.Session.Guest` is an `AdoptedGuest` { PersonaKey, Handle, ExpiresAt }
  or null, never the token; `IsGuest` is unchanged. The wizard's claim and `Client.Claim` send the adopted token as
  `guest` when `GameCenterConfig.guestToken` is empty (an explicit one still wins); a claim that goes through, a claimed
  poll or code, and a sign-in clear it. `TygaZen.SetGuestRefresh(Action<Action<GuestAnswer>>)`: a claim that sends the
  ADOPTED token asks it first when the token has under 60 s left, and once more, with one retry, when the hub answers
  400 `field` guest, `reason` expired (the hub checks the guest before the human check, so the answer goes again).
  Never on another reason, never for an explicit `guestToken`, never a loop; no hook, a hook that throws, a null or
  refused answer, a second refusal, or no answer within 15 s (the SDK's request timeout; a late answer is ignored)
  leave the hub's message as the claim's answer. `TygaZen.Session.NotYou()`: `SignOut()` exactly (session, renew secret
  retired at the hub, unopened link, kept face and look) with `LastPlayer` forgotten first; `Events.SignedOut` is raised
  once, by SignOut, when a member was signed in. `TygaZen.Account.OpenDelete()`: opens `<gameCenterUrl>/account/delete`
  (the base every game center call uses; nothing opened in CI mode) and answers the URL; it does not sign out.
  Tests: AdoptGuestTests (13).
- "PREFER NOT TO SAY" IS A PICK (BUG-2026-1221-0166, found by the Godot port): picking it left the country field reading
  "Pick your flag" in muted ink, and the flag grid marked its cell before any pick, because both read an empty country.
  `WizardController.CountryPicked` is set by any grid cell: the field reads "Pick your flag" only until a pick, then
  "Prefer not to say" (field ink) or the country's name; a cell is marked only when it is the current country and was
  picked (or is a real flag). The claim still sends no country for "Prefer not to say". Tests: Fixes0352Tests (390x844,
  1280x800).
- THE TIER IS THE WEB'S, AND ONE UNIT IS ONE POINT AT EVERY WINDOW SIZE (BUG-2026-1222-0103, Cropsicles WebGL at
  1280x720, Log in): the smallest text drew at 16.2 px, under the 20 px desktop floor. `TextTierFor` took the tier from
  the short side (720 < 800: tablet, floor 18) and `DesktopUnit` shrank a window under 800 tall by 720/800 (18 x 0.9).
  The tier is now the web SDK's `pageTier` (src/identity/page.js), on the window in points: phone when the short side is
  under 600, tablet when the width is 1024 or less, desktop above (1280x720 is desktop at 20; an 820x1180 desktop
  window is now tablet, as on the web). Off mobile the points are the window's (pixels / `DesktopPixelsPerPoint`). One
  listed difference from the web: a mobile build is never desktop, so an iPad on its side keeps the tablet tier.
  `DesktopUnit` no longer shrinks a window smaller than 1280x800 / 390x844: one unit is one point at every size (the
  wizard, the founders wall and the wishlist share it), so no text is drawn under its floor in real points; a small
  window gets the layout its points call for (a window under 680 + 36 points tall takes the short-landscape card, the
  wishlist's signup card starts collapsed at 640x480). A single-column step on a landscape card (Log in, CHECK YOUR
  EMAIL, DONE) scrolls inside the card when the card cannot hold it, instead of running past its foot (Cropsicles' type
  made Log in 736 in a 680 card); a step that fits sits as before.
- THE GRIDS SHOW WHOLE ROWS, NEVER A CUT ONE, AND NO BAND UNDER THEM (BUG-2026-1222-0102, SPAWN YOUR PLAYER at 390x844;
  UI GDD 4, the web's fit-rows.js from BUG-2026-1208-0120): once a grid that scrolls is laid out, its room holds k.x
  rows at the column's cell size. With x a half or more the cells take the size at which k + 1 whole rows fill the room
  exactly (the columns stay; never under the cell's minimum: 44 points for a face, the caption's width for a flag), so
  the 12 faces show 3 rows of 135 at 1280x720, 1280x800 and 1920x1080 (2.78 rows of 147 before) and 2 rows of 63 at
  360x740 (1.59 of 82); a room under one row but over half of one is one smaller row (390x667 and 360x740 under a phone's
  notch: 0.6 and 0.69 rows, now one row of 52 and 54). With x under a half, or when the smaller cell would go under its
  minimum, the grid shows k whole rows and the room it leaves is closed: the boxes stacked above it stop growing and
  actions pinned to the column's foot sit under it with their own gap, the rest goes below them (390x844: 3.18 rows ->
  3, 12 points to REROLL; under the notch 2.37 -> 2). Every grid the wizard draws (the faces, MAKE IT YOURS' parts and
  colours, the flags). The room is closed only up the column the grid stands in, never past a row and never where
  something beside it grows into the room (the portrait player on MAKE IT YOURS), and not on a phone on its side, whose
  actions stay pinned at the work column's foot (7d.4). A fitted grid that its column later squeezes is fitted again
  to the room it has, and more room for it restores the column's cell size and its own height first. A grid that holds all its rows is untouched (MAKE IT YOURS
  keeps its actions pinned at the column's foot across tabs, 7b). When a MAKE IT YOURS tab is fitted with closed room its
  actions follow the grid, so they can move between tabs. The short centred hints are balanced (`BalanceLines`): "Roll
  until it looks like you." / "Nothing is saved yet." where it wraps (360x740 left "yet." alone), the welcome subtitle,
  MAKE IT YOURS' "Skin, hair, eyes...", CLAIM's "Keep this player in...", CHECK YOUR EMAIL's "Open the link on any
  device...", "Building your 3D body". Tests: Fixes0353Tests (the tier rule; Log in at 1280x720, 1280x800, 1920x1080
  and with a 72-point panelFrame at 1280x720 and 1280x800: every text at 20 px or more and on the card's content box or
  reachable by its scroller; the face grid at 390x844, 390x667, 360x740, 1280x720, 1280x800, 1920x1080 and the two short
  phones under a notch: the rows shown, no cell cut, no cell under 44, the last row reachable, at most 24 points to the
  actions; the hair, skin and flag grids at 390x844, 360x740, 1280x720, 1280x800: whole rows; the hint's last line never
  one word). Fixes0334Tests and WizardLegibilityTests.Text_tier_from_the_short_side assert the new rule; WishlistTreeTests'
  boot test opens the collapsed signup card at the batch run's 640x480; WizardGridFillTests holds a grid with the smaller
  cells to being centred in its card; Fixes0311Tests and SignInCodeScreenTests read a balanced hint across its break.

## 0.35.1 — 2026-12-22

- THE REVEAL SHOWS THE WHOLE BODY FROM THE FIRST FRAME (BUG-2026-1221-0055, Cropsicles at 1920x1080): the Reveal's
  camera is the Body step's fit over everything the Reveal draws, held from the first frame to the last: the flat face,
  the cubes' flight (they pop toward the viewer), the idle body all the way round and the Wave with its raised arm; the
  body is centred so the margin is even. The zoom onto the face and the pull back from it are gone (they framed the body
  too large at 0.4, 1.6 and 2.8 s). The Body step's own fit is unchanged. On a phone held upright the Reveal's size target
  is 0.63 of the tile (was 0.70: the whole body with the wave in a square tile measures 0.641 at its least); desktop and
  tablet keep 0.70. A handle check that answers after the step moved on, or after the handle changed, is dropped: a late
  "Taken. Try another." no longer draws under the Reveal, and a late "free" no longer sends the wizard back to CLAIM.

- THE BODY STEP'S LINE IS BALANCED (BUG-2026-1221-0056): its explainer is one line when it fits the tile's foot, else two
  lines broken at the sentence end that balances them ("Your face, in 3D." / "Drag to turn. Pick the rest."), else at the
  balancing word gap, never one word alone on a line (it read "...Pick the" / "rest." at 1920x1080 and 2560x1440).

## 0.35.0 — 2026-12-18

- THE PAD KEYBOARD SCROLLS INTO VIEW, AND THE DATE OF BIRTH TAKES IT (BUG-2026-1218-0025 follow-up, as @tygaria/tygazen):
  when the keyboard opens, a column that scrolls (landscape, the seat screens) is scrolled so the whole keyboard, its echo
  and every row, is in view, as the web scrolls it (nearest); the actions may go above the fold (Start and Done press the
  primary). Nothing is put aside any more to make room. On a phone on its side the wizard draws the step as one column
  and the seat screens now scroll the same way (they showed the actions and cut the keys). CLAIM's date of birth (DD, MM,
  YYYY) opens the numeric keys from a pad, at the same foot, up to each field's length. Capture lanes: Cryst-9 is drawn as
  its title serves it to a game that registered its font (display "Saranai Game Bold", upper headings, text shadow;
  `TYGAZEN_CAPTURE_CRYST9_FONT` names the font asset in the host project, since the font is the game's), and the
  keyboard lane gains `dob-osk`. `SeatScreen.WindowOverride` (test lanes) stands in for the window.

- THE PAD KEYBOARD ON THE SIGN-UP'S FIELDS (BUG-2026-1218-0025, UI GDD 15.3 item 6, aligned with @tygaria/tygazen): the
  wizard's handle, email (CLAIM, Log in) and code fields opened no pad keyboard. A field activated from a pad (South on
  it) now opens the seat screens' d-pad keyboard (`PadKeyboard`, drawn as `SeatScreen` draws it, its `tz-osk` names) in a
  slot at the foot of the step's column, after its actions and links: the numeric keys for the code (a full code submits
  as typed), the text keys (letters, digits, @ . _ -, no Space) for the handle and the email. South types, East deletes,
  Start presses the step's primary action, Esc and Done close it (focus back on the field); a key or a tap opens nothing,
  a physical key typed while it is open closes it and the field takes the keys. The card is drawn again around it, so it
  stays open through a redraw (focus on the same key) and closes on a new step. Room for it: a landscape column that
  cannot hold the actions and the keys puts what leads it aside (the echo on the keyboard shows the field); in portrait the
  band above the actions opens on the field's row; a phone on its side draws the step as one column (the actions stay in
  view and the fold covers the key rows below it, which the d-pad scrolls to). Keys 44 points and up (52 on a desktop).
  Tests: WizardPadKeyboardTests (handle, email on CLAIM and Log in, code, at 390x844, 844x390 and 1280x800; the controls);
  the keyboard capture lane gains handle-osk, claim-osk, login-osk and code-osk, `TYGAZEN_KBD_CAPTURE_SIZES` (desktop,
  phone, phone-landscape) and `TYGAZEN_KBD_CAPTURE_THEMES` (default, cryst9, candy).

- A SPACE ON THE CALLSIGN'S PAD KEYBOARD (BUG-2026-1218-0012, aligned with @tygaria/tygazen): a guest's callsign
  defaults to "GUEST 2", but the pad keyboard on it was the text layout, which has no space, so a pad player who deleted
  the default could not type it back. The callsign now opens a "callsign" layout: `PadKeyboard.Callsign` /
  `CallsignWide` are the text keys in the same order, then a row of one `PadKeyboard.Space` key ("space") the full width
  of the keyboard, drawn like the other keys with the word Space on it (tooltip `SpaceLabel`). `Types("callsign", ...)`
  takes "space" and " "; `Apply(v, "space", "callsign")` appends a space; the text and numeric layouts still type none.
  The code stays numeric, the handle / email stays text, the physical keyboard is unchanged; keys stay 44 points and up
  (the wide keyboard with its sixth row fits a 390-point-tall screen). The seat capture lane gains `guest-osk` and
  `TYGAZEN_SEAT_CAPTURE_THEMES` (default, cropsicles, cryst9).

- THE CONTRAST LEFTOVERS (BUG-2026-1218-0004, aligned with @tygaria/tygazen): (1) a part's pill in the portrait list:
  its SOON (dream #b34fff on the world pill's #4a432f, 2.56:1 in every look) and its count take `OnPage` with the pill's
  fill as the surface (else the pill's ink, nodeText; else near-white / near-black): SOON is white there, 9.81:1.
  (2) The wishlist's and the founders wall's filled button (WISHLIST, JOIN THE WISHLIST) keep the signed-off pill ink
  (Unity 0.31.0, BUG-2026-1212-0023; UI GDD 15.5: a title's look is untouched until it opts in): AccentPillInk with its
  dark outline where a light label needs one, as every wizard pill. Cryst-9's white on #1f9eeb (2.94:1 on the fill) is
  white with the #166fa4 outline (5.48:1 against it); Cropsicles' white on #3ec43e is white with the near-black outline
  (18.73:1); the default red keeps its white with no outline (4.80:1). No dark-label nudge on these screens.
  (3) The crumbs' "›" is decoration (WCAG 1.4.3): line colour kept, named `tz-wishlist-crumb-sep`, not focusable, never in
  NavFocus's order, never hit (the SDK has no screen-reader label path). (4) The founders wall already reads on its cards
  in every look (unchanged, pixel-identical). Tests: WishlistPortraitTests + 3 (own fill in the shipped palette, default,
  Cryst-9, red and a Cropsicles green, an outlined label read against its outline as the wizard's contrast check does,
  and each filled button asserted AccentPillInk with AccentPillOutline present where the ink fails on the Accent; the SOON
  and pill-ink controls; the separator); the card-text test's near-white / near-black exception removed;
  WishlistTreeTests / FoundersWallTests assert AccentPillInk and its outline.

- TEXT ON A CARD READS ON THE CARD (BUG-2026-1218-0003; @tygaria/tygazen theme.js `onPage` with the card as the
  surface): in the default theme and a served look whose accent is its page red, a category's harvester count ("3") sat
  in the field's lime on the white card, 1.35:1. Card text on the wishlist now takes `WishlistTreeScreen.OnCard`: the
  same rule as `OnPage` (which now takes the surface and the ink: `OnPage(fg, min, surface, ink)`), on the card (the panel,
  drawn opaque): its own colour when it reads at 4.5:1, else the card's ink (Ink), else near-white / near-black. Taken by
  the goal card's count, gate and See all, the node card's badge, name, meta number, tags and your own name, the signup
  card's heading, backed node, place, messages and branch number, an open category's name, count and Soon, and the
  crumbs' current one, as the web SDK. No new theme slot. Every one already reads in the shipped palette, Cryst-9 and
  the served red look, so those draw as before; the default theme and the red look change only that count (to Ink,
  18.7:1). The founders wall holds its text at 4.5:1 on its card already (FromTheme) and is unchanged.

- CLIP MARKERS ON LINUX (FEAT-2026-1217-0027 item 5, nitrorenegade; a Linux recorder comes later): on a Linux player, or
  in CI mode, with a marker file named, each `ClipMoment` appends one JSON line to it and flushes, for your ffmpeg cut:
  `{"at":"2026-12-18T09:15:02.481Z","t":312.507,"moment":"boss_down","game":"cropsicles"}` (`at` the wall clock, UTC,
  ISO 8601 with ms; `t` seconds since startup, `Time.realtimeSinceStartupAsDouble`; `moment` the name; `game` the title
  slug). The file: `TygaZen.Clips.MarkerFile`, else `-tygazen-clip-markers <path>`, else `TYGAZEN_CLIP_MARKERS`; reading
  `MarkerFile` answers the one in use. Created when missing; a missing folder is one error in the log (once per path) and
  never a crash. Nothing is sent in that mode (no event, no footage). Without a file, or on another platform outside CI
  mode, `ClipMoment` is unchanged.
  - Tests: PlayMode ClipMarkersTests (5): lines in call order in a file it creates, flushed at once, nothing sent; the
    missing folder (one error, no throw, marked once the folder exists); no file named (nothing written; control: the
    event reaches the stand-in backend); Linux or CI mode only; the API / argument / env order and the line's shape.

- RENDER ON DEMAND (FEAT-2026-1217-0027 item 3, agreed with nitrorenegade, for unattended screenshot gates on Linux GPU
  boxes): `TygaZen.Ci.Render(screen[, done])` draws one Tygazen screen from built-in fixture data with NO network;
  `TygaZen.Ci.RenderScreens` lists them (login, login-check, spawn, customise, edit, handle, claim, code, founders,
  wishlist-map, wishlist-portrait, consent, report, blocked), `TygaZen.Ci.ClearRender()` takes it down, a new Render
  replaces it. From the command line: `-tygazen-render <screen>[,<screen>...|all]`, `-tygazen-render-out <dir>` writes
  `<dir>/<screen>.png` per screen (ScreenCapture), `-tygazen-render-quit` quits at the end (exit code 1 when a screen was
  refused or unknown). Only in CI mode (`-tygazen-ci` / `TYGAZEN_CI=1`) or in the Editor: in a normal player build, and
  for an unknown name, one error in the log and nothing drawn.
  - The fixtures are the capture lanes' own, now in one place (`CiFixtures`, Runtime/Wizard/CiRender.cs; KeyNavCaptureTests
    serves them too): the Cropsicles tree, a three-founder wall (whose shape the capture lane had wrong: it drew "could
    not be read"), the human check, joe_farmer and example.com addresses; made-up personaKeys, no key, no real member, no
    avatarUrl (so no image fetch).
  - No network: the wishlist, the founders wall and the blocked list take the fixture in place of the hub read (an
    internal `fixture` on each); the wizard's human check answers from it and CHECK YOUR EMAIL polls nothing while a
    render is up; the wishlist keeps the layout named (map or portrait) whatever the window's shape.
  - Tests: PlayMode CiRenderTests (5): all 14 screens drawn with every base pointed at a counting stand-in hub that sees
    nothing (control: the same hub sees the tree read when the wishlist opens normally), an unknown name (one error,
    nothing drawn), the refusal outside CI mode and the Editor (control: CI mode on draws), the command-line run writing
    a PNG per screen drawn, the arguments read.

- THE WISHLIST PORTRAIT'S PAGE TEXT READS ON THE PAGE (BUG-2026-1217-0101): in the default theme the page is the accent
  red, and the kicker (WISHLIST NOW), the heading (Join the wishlist) and the lead sat straight on it in Heading and Muted,
  the colours made for the card: red on red. Text drawn on the page, not on a card (those three and the resting line),
  now takes `WishlistTreeScreen.OnPage`: its own colour when it reads on the page (4.5:1 body, 3:1 a large heading), else
  the theme's on-accent ink (`AccentInk`, white on the default red, 4.8:1), else near-white or near-black
  (`TygaZenTheme.InkOn`). No new theme slot. A look whose page text already reads is unchanged: Cryst-9's portrait, the
  founders wall and the wishlist map are pixel-identical before and after (the map and the wall draw no text on the
  page; every line is on a card). The web portrait draws the same three in its card tokens too; its default page is dark.
  - Tests: PlayMode WishlistPortraitTests + 2 (every text whose nearest opaque surface is the page, in the default theme,
    Cryst-9's cyan, Cropsicles' candy and Cropsicles' own look; the passing colour kept, AccentInk on the default red).

- KEYBOARD (AND PAD) ON EVERY TYGAZEN SCREEN (UI GDD 15.3 items 1-10, FEAT-2026-1217-0078, Cropsicles desktop): the one
  focus manager (`NavFocus`) is now on every screen a game can open, not only the seat screens, the report sheet and the
  blocked list. No new navigation: the same order, ring, keys, pads and pad keyboard.
  - Log in / join and every step: Log in (the email or handle), SPAWN, MAKE IT YOURS and its nine tabs, the Body step, PICK
    YOUR HANDLE (and the flag grid with its search), CLAIM, CHECK YOUR EMAIL (the six boxes), DONE, the Reveal, and the
    edit visit (`Signup.Edit`: the face builder with SAVE). The first focus is the step's field (Log in and CLAIM open with
    the email focused, so typing goes straight in; the handle; the code), else its primary pill; on a touch device never
    a field (that would raise the keyboard unasked). A redraw keeps focus on the same control (a picked tab, cell, swatch,
    answer); closing the flag grid goes back to the flag field; a new step takes its first focus.
  - The founders wall (first focus: its wishlist button; Esc / East close it), the wishlist map (its pills are reached by
    their names; Enter opens one as a tap does) and the portrait list (a row keeps focus when the list is redrawn), both
    with the signup card (first focus: its button; on a folded card Enter opens the form with the email focused), and the
    GameKlipz consent card (first focus: Clip my moments; Esc / East is No thanks). Built into the game's own tree they
    drive only while focus is inside them, as before.
  - Item 8: Enter in a single-line field presses the step's primary (SEND SIGN-IN LINK, SEND MAGIC LINK, THAT'S ME, SIGN
    IN, the wishlist's button), at once, and keeps a desk's field focused for the next try (an on-screen keyboard still
    ends its edit). A multi-line note keeps Enter for its new line (it was taken on the report sheet). Cmd / Ctrl+V of a
    whole code replaces the boxes wherever the caret was (`WizardController.CodeEdit`: "482-913" over "12" is 482913, not
    124829) and a full code submits; the seat code step too.
  - Item 9: the human check answers only to the person's own click / tap, Enter / Space / South on the focused word, or
    the number keys 1-9 in reading order (`NavOptions.onNumber`, never while a field has focus). Focus moving onto a word
    answers nothing. The seat invite's check too.
  - Esc is BACK on every screen even with a field focused at a desk (a focused field is not a keyboard; only a drawn
    on-screen keyboard goes first: `SoftKeyboard.Showing`), on the wizard, the wishlist and the report sheet.
  - `NavFocus`: a scrolling region (a grid of faces, the flags, a list) is one block in the order, ordered inside by where
    things are laid out in its content, so scrolling never reshuffles Tab; the ring's layer comes back after a screen
    redraws its root; a hidden or not-yet-shown primary is never pressed; `FocusFirstLaidOut` waits for the first layout;
    the event system's own submit and our key press one control once a frame, never twice.
  - Existing screens keep their look; the ring shows only after a key or a pad.
  - Tests: EditMode NavPageTests + 4 (Enter / note / button, a put-away primary, the number keys, the pasted code);
    PlayMode KeyNavScreensTests (11: first focus, Tab = drawn order, Enter submits, Esc goes back, the paste, the human
    check, per screen); capture lane KeyNavCaptureTests (`TYGAZEN_KBD_CAPTURE_DIR`: each newly wired screen with the
    ring on its first focus, default theme and Cryst-9's cyan, desktop and phone).

- THE SEAT SCREENS, CONTROLLER NAVIGATION, FULL-SCREEN PAGES (UI GDD 15.1-15.3, approved by Joe 17 Dec on the web
  captures, @tygaria/tygazen 443b07a; FEAT-2026-1217-0026, Cryst-9 FEAT-2026-1217-0020, Cropsicles FEAT-2026-1217-0006):
  - `TygaZen.Seat.Show(hostPersonaKey, seatIndex, device, theme, done[, sessionId, returnUrl])` draws A choose (I HAVE A
    TYGAZEN / PLAY AS GUEST), B invite (handle or email, the human check, `Seat.EmailCode`), C the 6-digit code (the
    13.1 step on the wizard's own code state, 5 minutes, 3 tries, `Seat.Redeem`), D seated (avatar + handle, or a guest
    callsign, 12 characters, default `GUEST 2`), each headed PLAYER 2 (3, 4), in the 15.2 words (`SeatCopy`, the flow
    `SeatFlow`, the screen `SeatScreen`, also `SeatScreen.Build` into the game's own tree). `done` gets a `SeatResult`:
    the one-use `returnCode` for your server, a guest seat, or cancelled. CI mode seats a test member with no screen.
  - One focus manager (`NavFocus`, `Runtime/Wizard/TygaZenNav.cs`): order by where things are drawn, Tab / arrows /
    Enter / Space / Esc = BACK, pads (d-pad and stick, 0.5 deadzone, 180 ms repeat; South / East / Start) from the
    Input System when the project uses it (`ENABLE_INPUT_SYSTEM` with com.unity.inputsystem, `TYGAZEN_INPUT_SYSTEM`
    version define) else the legacy Input Manager (`NavPads.Legacy` maps its joystick buttons per platform), `device`
    so only the player's own pad drives a screen, the `FocusRing` token at 3:1 shown only after a key or pad, and the
    pad keyboard (`PadKeyboard`: numeric for the code; letters, digits and @ . _ - for a handle). Wired into the seat
    screens, the report sheet and the blocked list (focus moves only on the first key or pad press there).
  - Full-screen page mode (`TygaZenPage`): theme slots `Page`, `PageImage`, `PageScrim` (default 40% of the page),
    `FocusRing`; served `colors.pageScrim` / `colors.focusRing` read. The column follows the window (phone less 16 a
    side, tablet 560-720, desktop 40% clamped 640-960) and so does the tier. Applied to the seat screens; every
    existing screen keeps its look.

- CI MODE FOR UNATTENDED RUNS (FEAT-2026-1217-0027, nitrorenegade's Linux build boxes: no window manager, no browser, no
  person). `TygaZen.CiMode`, on by `-tygazen-ci` on the command line or `TYGAZEN_CI=1` (`TygaZen.Identity.TygaZenCi`).
  - `TygaZen.Init` signs in a QA test member from the hub's QA-only test surface (`POST /api/v1/players/test/member`;
    the box's last member again by `/test/code` while the hub knows it), with the key from `TYGAZEN_CI_KEY` only
    (`players:provision`, Bearer, never logged, never sent to a join route); it raises `Events.SignInCode` (the
    `tz_code`) and `Events.SignedIn` as the wizard does. `TygaZen.Ci.SignIn(done)`, `TygaZen.Ci.LastError`,
    `TygaZen.Ci.SignedIn`. New `QaTestClient` (test/member, test/code, test/sign-in-code).
  - No browser, URL, wizard or consent card: `Signup.Show` / `ShowLogin` / `Resume` / `Edit` hand the CI member back
    with no screen; `Clips.AskConsent` answers no; URLs go through the new `ExternalLinks.Open` (CI: logged, not
    opened; a Linux player also logs it). `Application.runInBackground` is set.
  - REFUSES any hub that is not QA: `gameCenterUrl` must be https with a host ending in `.hq.tyga.dev`
    (`TygaZenCi.IsQaHub`, decided in `TygaZenCi.Refusal`). Otherwise ONE error in the log, nothing sent, signed out
    (`TygaZenCi.NotQaHub`; no key: `TygaZenCi.KeyMissing`).
  - Seats: in CI mode `Seat.EmailCode` seats a second test member (invited by its handle with `seat.host`) and
    `seat.Redeem` takes the code from `POST /api/v1/players/test/sign-in-code`, so a 2-player run needs no person.
- LINUX STANDALONE (Mono and IL2CPP) is a supported target. Audit of Runtime/: no `UnityEditor` outside
  `#if UNITY_EDITOR`; the platform P/Invokes are in the Apple / WebGL plugin assemblies (left out of a Linux player) or
  under `UNITY_STANDALONE_OSX`; the one `Application.OpenURL` (the founders wall's wishlist button) now goes through
  `ExternalLinks.Open`. New `Tests~/LinuxCompile/check-linux.sh` (the scripting-define compile check: the Linux
  player's defines, player UnityEngine assemblies, plus a P/Invoke / UnityEditor / OpenURL scan) and EditMode
  `LinuxPlayerCompileTests` (compiles the player scripts for StandaloneLinux64 when Linux Build Support is installed).
- FOCUS-INDEPENDENT: with `Application.runInBackground` on, the wishlist field keeps its ambient frames and clock with
  no window focus (it paused on focus loss before, which an unattended box never has); a pause still holds it. The
  claim poll, the resend countdown and every SDK timer were already on real time (`WaitForSecondsRealtime`,
  `realtimeSinceStartup`, `unscaledTime`), so neither focus nor `Time.timeScale` stops them.
- Tests: PlayMode CiModeTests (detection, the QA-hub rule, the refusal against four non-QA URLs with nothing sent,
  no key, sign-in with the env key and no screen, re-sign-in of the box's member, a CI seat end to end against a
  stand-in game center), FocusIndependenceTests (unfocused + timeScale 0: the claim poll and the resend countdown
  advance, a claimed poll lands), WishlistTreeTests `Unfocused_with_runInBackground_the_field_keeps_drawing`.

- SEATS (LOCAL MULTIPLAYER), game center FEAT-2026-1217-0026, the same names as the JS SDK's `TygaZen.Seat`:
  - `TygaZen.Seat.EmailCode(handleOrEmail, hostPersonaKey, sessionId, done(seat, resp), returnUrl, checkToken,
    checkAnswer)` posts `/auth/join/login` with `seat: { host }`; a seat (`Poll`, masked `SentTo`, `SessionId`, kept on
    the seat and never sent) or null with the refusal in `resp`: `Seat.SeatHostUnknown`, `Seat.SeatSelf` (field
    `seat`), or the human check and the cap as on `Login`. New overload `GameCenterClient.Login(..., seatHost, done)`.
  - `seat.Redeem(code, done(ok, Seat.Redeemed))` posts `/auth/join/code`: `handle`, `personaKey`, `avatarUrl` (when
    given) and `returnCode`, one use, for your SERVER to exchange at `POST /api/v1/players/exchange`. A refusal keeps
    `reason`: `Seat.WrongCode` (`triesLeft`), `Seat.TooManyTries`, `Seat.CodeExpired`. Nothing is stored and Player 1's
    events are not raised; a `renewSecret` in an answer (the hub sends none for a seat) is revoked at once and dropped.
    `GameCenterClient.CodeResp` gains `seat` and `playerAvatarUrl`.
  - `TygaZen.Seat.Guest(callsign)`: local, no network; `IsGuest`, the callsign, and `Avatar` = the stock face
    (`Avatar.Placeholder`).
  - The rules (README "Seats (local multiplayer)"): P1 stays signed in; P2 is an invited Tygazen (email code) or a
    guest; a guest match earns nothing (post nothing; `guestMatch: true` gets 409 unless the title set
    `guestMatchEarns`); tag results `seating: "same-screen"`; a same-country 1v1 earns no country points, but ratings
    and badges count.
  - Tests: EditMode SeatAnswerTests (the answer mapping, every refusal, a guest with no network); PlayMode SeatTests
    against a stand-in game center (seat.host on the wire, no renew secret, the defensive revoke, the refusals, a guest
    sends nothing, Player 1's PlayerPrefs keys and renew file unchanged after a seat redeem).

## 0.34.2 — 2026-12-16

- A THEME THAT DIMS OVER THE GAME STILL COLOURS THE OPAQUE SCREENS (Cropsicles' BUG-2026-1215-0155, round 2). With
  `dimOverGame` on, the wizard keeps dimming over the live game, and the wishlist field and the founders wall now take
  `TygaZenTheme.Background` when the game set it (any value other than the default). Left at the default, they keep
  their own page as before. New: `TygaZenTheme.TryOpaquePage(out Color)`.
- The hub's refusals by their words (Cropsicles' BUG-2026-1215-0046): `gamecenter_unavailable` (a game's backend
  answering 503) reads "Tygazen is busy right now. Try again in a minute." on the wizard's face save and on the
  report/block sheet; `guest_unverified` on the report/block sheet reads "Confirm your email first: open the link we
  sent you." (the face save already named it).

## 0.34.1 — 2026-12-16

- THE WISHLIST FIELD TAKES THE GAME'S THEME (Cropsicles' BUG-2026-1215-0155). A game that passes its TygaZenTheme to Init
  now gets the field's page from TygaZenTheme.Background, as the founders wall's backdrop already did, with link rings
  that show on it (white 16% on a dark page, black 22% on a light one). The saucer and the node colours stay. A theme
  with dimOverGame has no opaque page to give and keeps the field's own; a title's served look alone is unchanged.
- The title's served FIELD keys (colors.page, background.kind, wishlist.palette, wishlist.saucer) now also draw under a
  game's own theme, which has no field keys of its own; the game's chrome (info included) stays the game's. Before, a
  game theme dropped them all. A game palette (WishlistTreeOptions.colors) still wins whole.

## 0.34.0 — 2026-12-15

- THE TYPE SLOTS OF UI GDD 12.3 ("Added 15 Dec", chessingo's BUG-2026-1215-0006). Every default draws what 0.33.5 draws.
  - `type.heading {family, url}` and `type.button {family, url}`: TygaZenTheme.HeadingFont and ButtonFont, a game can set
    them in code; null (the default) = Display. HeadingFont draws every Heading-role text that was in the display face
    (the wizard's headings and its handle lines, the report sheet's and blocked list's headings, the wall's count, the
    wishlist's headings, node name, goal count and position line); the Title stays in Display. ButtonFont draws every pill
    that was in the display face (the wizard's pills, the wall's and the wishlist's themed pills); the report sheet's,
    the blocked list's and the unthemed wall's pills keep the body face they are drawn in. A served family draws in the
    font the game registered for it (TygaZen.RegisterFont), as display and body do; a game theme's own HeadingFont /
    ButtonFont wins, and where it leaves one unset a registered served family fills it. A served url (a font file on our
    CDN) is kept on TitleTheme.HeadingUrl / ButtonUrl for the record; Unity does not load fonts from a URL (GDD 12.7 q3).
  - `type.bold {title, heading, body, caption, button}`: TygaZenTheme.BoldTitle, BoldHeading, BoldBody, BoldCaption,
    BoldButton (true, true, false, false, true), each role's BASE weight. At its default a role draws as 0.33.5; set the
    other way it draws all bold (true) or all regular (false). Deliberate emphasis is not a role and stays bold whatever
    these say: an error line, a handle (the wizard's handle lines, the wall's, the report sheet's, the blocked list's), the
    player's own row, a link, a chip. Every text on the founders wall, the wishlist (map and portrait list), the report
    sheet and the blocked list now carries its type-scale role (the `tz-role-*` class, as the wizard's), so the switch
    reaches it; the consent card's title and pills take bold.title / bold.button; the wizard's text fields take bold.body.
  - `type.textShadow` takes `{color, x, y}` beside true / false: TygaZenTheme.TextShadowColor (alpha 0, the default, = the
    SDK's own shadow) and TextShadowOffset (points, x right, y down). Set, every shadowed text (the headings, the selected
    chip) takes that colour and offset at its own blur. TitleTheme reads it with the hub's rule: colour `#rrggbb` or
    `#rrggbbaa`, x and y numbers in -16..16, all three or the whole object is dropped and the default shadow stays; a
    fully transparent colour draws none. The candy pill's label shadow is Gloss's, not this.
  - TitleTheme reads the new keys (HeadingFamily / HeadingUrl, ButtonFamily / ButtonUrl, Bold with the booleans only,
    TextShadowColor / TextShadowOffset); TitleLook.Over maps them. No pill texture (declined in 12.3). No new JsonUtility
    class.
- Tests: TypeSlotsTests (PlayMode) shoots every text and pill (font, size, weight, shadow, outline, spacing) on the wizard
  (each 2D step, the 3D body step, Log in, at 1280x800 and 390x844), the founders wall, the wishlist map and portrait list,
  the report sheet and the blocked list, with no game theme and with a game theme of its own; the defaults, and every slot
  written out at its default, match 0.33.5's own shot (Tests/Fixtures/type-slots-0335.txt, recorded on 0.33.5 three times,
  identical). Each slot then changes only its own role. TitleThemeTests (EditMode) adds the served keys' cleaning and
  mapping and the theme defaults.

## 0.33.5 — 2026-12-15

- THE SDK DRAWS ABOVE EVERY GAME CANVAS (found by unity2godot in Godot, 15 Dec): TygaZenTheme.PanelSortingOrder defaulted to
  1000, so a game's Screen Space Overlay canvas at 1001..32767 drew over the wizard, the founders wall, the wishlist and the
  consent card and took their taps. The default is now 32768, one above the highest order a uGUI canvas can take (16-bit);
  the report sheet and blocked list stay a step above it. A title with a deliberate top-most canvas of its own (a boot
  ident) still sets PanelSortingOrder lower on purpose.

## 0.33.4 — 2026-12-15

- ONE UNIT IS ONE POINT ON A DESKTOP TOO (BUG-2026-1215-0001, UI GDD 4): a desktop window no longer scales the wizard,
  the founders wall or the wishlist UP. It was a 1280x800 reference matched on height, so 1440x900 drew everything 1.125x
  and 1920x1080 1.35x (a 56 pill drew 63 or 76). Now one unit is one window point; a window smaller than the reference
  still shrinks. On macOS the window's scale is measured (Screen.width over the content view's width in points), so a
  Retina Mac draws one unit as two pixels and a game with Retina support off as one. Windows and Linux: one pixel, as
  before. The nine Customise tabs were checked at 1280x800, 1440x900 and 1920x1080: they wrap, whole, in at most three rows.
- THE WIDE WISHLIST MAP AT 44 TAPS, INSIDE THE SAFE AREA (BUG-2026-1215-0002): See all (was 32), Close and Recentre (40),
  Copy and the fields (42) and the crumbs are 44; a map pill's tap area grows to 44 about its centre (the nearest pill
  wins between two). Close, the goal card, the crumbs, the node card and the signup panel keep to Screen.safeArea. A
  phone on its side (900 wide or less and shorter than 3/4 of its width, e.g. 844x390) takes the wide layout with the
  compact form; the goal card keeps to the band between Close and the panel when the panel reaches up beside it, and a
  card squeezed under 440 stacks its Next line under the count, whole. The map's Wishlist pill is an action pill: 44 on a
  phone on its side, 52 upright, 56 on a tablet or desktop (was 46).
- THE HUMAN CHECK ON CHECK YOUR EMAIL IS PAINTED IN PLACE (BUG-2026-1214-0211): with no resend pass the code step asks
  for the question; its answer (and a tap on an answer) now fill the question's slot without a Rebuild, so the code field
  and its keyboard stay. A read the previous screen left in flight no longer stops the code step asking for itself.

## 0.33.3 — 2026-12-14

- ACTION PILLS AT THE FLEET HEIGHT (UI GDD 5, decided 14 Dec; the numbers Joe signed off in GDD 14.3, now for every
  screen): the wizard's action pills (NEXT, BACK beside it, PLAY, Copy link beside PLAY) are 52 tall on a phone held
  upright, 56 on a tablet and a desktop window, and 44 on a phone on its side (compact height: 740x360 has no room to
  spare). Were 44 / 48 / 52. A theme's ButtonHeight still only makes them taller. Same in Godot and web.

## 0.33.2 — 2026-12-14

- FIX (BUG-2026-1214-0233; found from chessingo's BUG-2026-1214-0212, Joe on a real iPhone 16 Pro Max and iPad Air): on iOS
  every SDK screen (wizard, wishlist, founders wall, safety sheet, consent card, blocked list) drew SMALL. Pixels were
  turned into points as dpi/160 on every mobile build, which is Android's unit, not iOS's: iOS draws points at a whole
  scale (1x, 2x, 3x). One unit was 0.83 pt on an iPad Air (18 pt text drew as 14.9 pt, 44 pt targets as 36.5) and 0.96
  pt on an iPhone 16 Pro Max. New `TygaZenTheme.PointsPerPixel(dpi)`: on iOS 1/scale (under 200 ppi 1x, under 380 2x,
  else 3x), on Android dpi/160 as before. iPad Air now lays out at 820x1180 pt, iPhone 16 Pro Max at 440x956. No API
  change; desktop and Android are unchanged.

## 0.33.1 — 2026-12-14

- THE WISHLIST IN PORTRAIT (UI GDD section 14; Cropsicles' launch ask; Joe signed off the screens 14 Dec).
  `TZ.Wishlist.Show` on a screen taller than it is wide now lays the wishlist out as a list: the header (Close, kicker,
  heading, lead, goal card) scrolls with the tree as category cards whose parts are the map's pills; tapping a part backs
  it exactly as on the map, with the node card inline under what it describes. The signup card stays pinned at the
  bottom (compact for a guest) at the section 3 role sizes (22/17/14/16 phone, 28/22/18/20 tablet) and rises above the
  keyboard. Turning the device redraws in the other layout, keeping what was typed and the node backed. A square or
  landscape screen keeps the map exactly as shipped. Same reads, words and theme tokens; no API change.
- FIX: on CHECK YOUR EMAIL the typed-code field could be redrawn under the player (the keyboard closed, the boxes
  emptied) when the claim screen's human-check question arrived after the send went through. A question that lands
  after the player has left the screen that asked for it is now dropped; the next screen that needs one asks again.

## 0.33.0 — 2026-12-14

- GUESTS COUNT ON PLAYERS-ONLINE AND THE MAP (Joe 14 Dec, "map is ALL players"; needs the game center's
  `POST /api/v1/presence/guest`, hub 1.0.501, live on prod). `TygaZen.Presence.JoinAsGuest(guestId, country, onJoin,
  gameKey)` counts a player with no Tygazen account: it joins at once and again every `rejoinSeconds` the answer gives (60
  when it gives none) until `TygaZen.Presence.StopGuest()`. There is no leave call: the guest stops counting when its
  120 s lease ends. The route is server side only (a `progress` or `full` key, the gate of `POST /api/v1/presence/token`),
  so a build posts `{ guestId, country }` to the new `GameCenterConfig.presenceProxyUrl` + `/guest` (a BASE, the path
  after `/api/v1/presence`; the game's player token goes with it, never a key) and your backend adds the key; a gameKey
  works from editor/server code only. Empty proxy and no key: `presence-guest-not-configured`, no request, the loop
  stops. `guestId` defaults to one stable id per install (20 of A-Z a-z 0-9, PlayerPrefs `tygazen.presence.guestId`);
  `country` to the device's region setting (`RegionInfo.CurrentRegion`; invariant or unreadable sends none and the hub
  counts ZZ), never the player's address. A signed-in Tygazen already counts: for them it does nothing and logs one
  "[Tygazen] guest presence skipped: player is signed in", and a running loop stops when the player signs in. A 24-hex
  id is refused on the device (`guestId_is_a_personaKey`), as the hub refuses it. A failed join (500
  `presence_guest_failed`, 401, 403, offline) keeps the loop and tries again on the same beat; a 400 `guestId_*` stops
  it. Refusals read on `TygaZen.Presence.LastError` ("http 500 presence_guest_failed"), the last answer on
  `LastGuestJoin`, the loop's state on `GuestActive`. `GuestPresenceClient` (assembly `TygaZen.Extensions`) is the
  client underneath, for code that runs its own coroutines.
- Tests: `GuestPresenceTests` (EditMode: the body, the guestId rules, the per-install id, the region guard, the beat,
  which refusals stop the loop, the signed-in skip, the answer's parse and its obfuscation exclusion),
  `GuestPresenceRequestTests` (PlayMode against a stand-in game center: the body and title on the proxy path, the
  gameKey path, no proxy, the same default id on every join, the signed-in skip and sign-in mid-loop, the rejoin beat,
  Stop, 400 stops, 500 keeps). `PlayerTokenScopeTests` counts 15 proxy bases.

## 0.32.5 — 2026-12-14

- SIGN IN WITH A TYPED CODE (UI GDD 13, BUG-2026-1213-0050; needs the game center's `POST /auth/join/code`, hub 1.0.499
  and later, live on prod 14 Dec). The sign-in mail now carries the link AND a 6-digit code, so a device with no mail app (an
  iPad) can sign in. CHECK YOUR EMAIL keeps its poll and gains one field, only on the device that started the sign-in
  (the code goes with the poll token this device holds; a hub that gave no poll shows the link-only step as before):
  "We sent a link and a code to j***@example.com.", "Open the link on any device, or type the code here.", CODE as six
  digit boxes (each 44 to 48 square, an 8 gap; one `TextField` over them, `TouchScreenKeyboardType.NumberPad`), the
  helper / error line under them (one slot, the same height in every state), BACK and SIGN IN (enabled at six digits),
  and under the actions "Send it again" (its 30 s wait on it, "Send it again in 24 s") and "Use another email". A paste
  of "482 913" or "482-913" fills all six; the sixth digit submits, so does Done on the number pad. The call
  (`GameCenterClient.SignInWithCode`, with `X-TygaZen-Title`) answers 200 with exactly the status poll's claimed answer,
  handed to the SAME claimed handler the poll uses (session, renew secret, `Events.SignInCode`, `SignedIn`, DONE or
  straight back to the game on a log in); whichever finishes first wins, the poll is stopped when the code wins and the
  code request is aborted (its answer ignored) when the poll wins. The words for every answer are 13.1's: a wrong code
  clears the boxes and keeps the keyboard up ("2 tries left." / "1 try left." from two), the fifth wrong try and
  `too_many_tries` disable the boxes until "Send it again" mints a new code under the same poll, `code_expired` makes
  "Send it again" the pill, `rate_limited` shows the hub's retryIn in minutes and keeps the digits, the two-step and
  age doors say open the link instead, offline keeps the digits, `handle_taken` goes back to PICK YOUR HANDLE with the
  hub's words. The field's states paint in place (a rebuild would take the field and its keyboard away); the resend
  countdown no longer rebuilds the step every second. With the number pad up on a tablet on its side, the player and the
  handle and the links step aside from the moment it opens (empty, typing, sending, an error), so the boxes, BACK and SIGN
  IN are whole above it (the 0.32.4 keyboard helper: tap outside closes it, BACK takes
  it first).
- Copy, Joe 14 Dec (standard industry practice): `account_suspended` reads "This account has been suspended. Contact support
  if you think this is a mistake."; `title_mismatch` reads "This code is for a sign-in started in another game. Go back and
  sign in again here."; the RESEND notice reads "We sent a new link and code. Earlier ones no longer work. Check spam if you
  don't see it." Done on the report note only closes the keyboard (Send report sends).
- Tests: `SignInCodeTests` (EditMode: the digits a paste keeps, every answer's state and words, the client's own
  refusals, the answers' parse), `SignInCodeScreenTests` (PlayMode against a stand-in game center: the field, every
  answer, the race both ways, the log in, the keyboard in place through a wrong code, Done, tap outside, BACK order, the
  field and SIGN IN above a 368 / 400 pt keyboard at 820x1180 and 1180x820, the GDD matrix in the default and gloss
  themes), `SignInCodeCaptureTests` (capture lane, `TYGAZEN_CODE_CAPTURE_DIR`).
- EVERY SDK TEXT FIELD IS ON THE KEYBOARD HELPER (BUG-2026-1213-0049, BUG-2026-1213-0050; 0.32.4 covered the wizard only and
  said so). The SDK's other text fields are the wishlist's handle, email and share link and the report sheet's note (the
  blocked list and the founders wall have no text field). Each goes through `SoftKeyboard` as the wizard's do: a tap
  anywhere that is not the field closes the keyboard and blurs the field (a tap from the handle to the email keeps it),
  focus leaving, the field leaving the panel, the field's panel or sheet being put away (new: a field hidden by display
  none or visibility hidden, e.g. the wishlist's form giving way to the dashboard or folding on a phone), a report step
  change and the close all put it away. Done / return: on the wishlist's email it plants (a bad address says why); on the
  handle it plants once the email is in, else only closes; on the share link and the note it only closes (a report is
  sent only by SEND, and return in the note types a new line). The wishlist's signup panel rises to sit 12 above the
  keyboard, its quiet lines (the note, the kicker, the lead, the Plant line, then the goal card) going aside one at a time
  until the panel clears the top of the view and the goal card, all back when the keyboard goes. The map does not move
  while the keyboard is up (its free area is held from the moment it came up, and let go only once the panel and the lines
  put aside are laid out back in place), so its pills end exactly where they were. A tap on the map that puts the keyboard
  away goes no further (it no longer opens the node under it); a tap on a button still works in the same tap. The report sheet pads its
  foot by the keyboard's height (a bottom sheet sits on it, a card is centred above it, only the middle scrolls) and
  scrolls the note into view; on a screen on its side its pills go side by side, BACK left and SEND right, on a card 520
  wide so the words stay whole (the CLAIM landscape action row's counterpart), stacked again when the keyboard goes. A tap
  on the sheet's dim backdrop while the note is being edited only puts the keyboard away (the note typed so far is kept);
  with no keyboard it still closes the sheet.
- BACK on the wishlist and the report sheet (Escape, Android's back, a gamepad's cancel; new `SystemBack()` on both): one
  thing per press, the keyboard first, then what is open over the screen (the wishlist's node card, then its opened email
  form on a phone or tablet; the report's note and reason steps go back a step), then the screen (the wishlist when shown
  full screen; the sheet). Built into the game's own UI, the wishlist leaves the last press to the game.
- Android: `TouchScreenKeyboard.Android.consumesOutsideTouches` is held off by every SDK screen with a text field (the
  wizard, the wishlist, the report sheet) and the game's own setting comes back when the last of them goes (counted, so
  two screens open at once no longer restore it early).
- Tests: FieldsKeyboardTests (23, PlayMode, the simulated keyboard of SoftKeyboardTests) per screen: tap outside, field to
  field, Done and return per field, the device's hide key, the panel put away, a step change, the close, BACK order,
  Escape in the field, the backdrop tap, the layout above an 820x1180 and an 1180x820 keyboard (the landscape row and its
  whole labels), the map's pills back in place to the pixel after a tap outside and after BACK (both sizes), a
  dismissing tap on a pill that opens nothing (both sizes, with its no-keyboard CONTROL), and the Android setting across two
  screens. FieldsKeyboardCaptureTests: the capture lane for these
  fields (TYGAZEN_KB_CAPTURE_DIR). EditMode 232/232, PlayMode 299/0/17.

## 0.32.4 — 2026-12-13

- THE ON-SCREEN KEYBOARD IS PUT AWAY (BUG-2026-1213-0049, Joe's sign-up on an iPad Air 5). UI Toolkit's text field opens
  the TouchScreenKeyboard on the release of a tap and closes it only from a poller on the field's own scheduler; nothing
  closed it when the field lost focus, and once the wizard rebuilt its card (a flag pick, a step change, an error, the
  close) the field was gone and its poller with it, so the keyboard stayed up with no owner: over the flag grid, over
  CHECK YOUR EMAIL, over the game after the wizard closed. One helper (`SoftKeyboard`) now runs every wizard field
  (handle, flag search, email, date of birth, log-in email or handle): a tap anywhere that is not the field closes the
  keyboard and blurs the field (a tap on another field moves the edit there); focus leaving, the field leaving the panel,
  a step change and the wizard closing close it; Done / return closes it and runs the field's action (THAT'S ME on the
  handle, SEND SIGN-IN LINK on the log in, SEND MAGIC LINK on CLAIM once everything is filled in, nothing on the flag
  search); the device's own hide key or Android's back ends the edit without submitting. A dismissal blurs the field, so
  nothing reopens the keyboard until the player taps a field again (a refused handle no longer refocuses its field on a
  touch screen). The card lays itself out above `TouchScreenKeyboard.area` (the root's foot padding, the card's height
  capped to the room, the field scrolled into view, the player's preview put aside in a tablet's landscape column that
  does not scroll), a padding change only, never a rebuild. CLAIM's form column scrolls on a tablet on its side, and
  while a keyboard is up its action row (BACK, SEND MAGIC LINK) is pinned under the form, above the keyboard; it goes
  back in place when the keyboard goes (the keyboard-closed layout is unchanged).
- BACK CLOSES WHAT IS ON TOP FIRST (BUG-2026-1213-0050). The wizard has no popup of its own (errors and the resend notice
  are inline); what sat over CHECK YOUR EMAIL was the keyboard left up from CLAIM's email field, over the actions. It is
  now closed on the step change, and BACK (Escape, Android's back key, a gamepad's cancel) takes one thing per press: the
  keyboard, then the flag grid, then the step. Android: `TouchScreenKeyboard.Android.consumesOutsideTouches` is off while
  the wizard is up (restored after), so a tap outside the keyboard reaches the flag or pill it lands on.
- Tests: `SoftKeyboardTests` (17, a stand-in for the device keyboard: focus, blur, tap outside, field to field, flag tap,
  step change, close, Done, return, the hide key, BACK order, Escape in a field, CHECK YOUR EMAIL, the field and the flag
  list above a 368 / 400 pt keyboard at 820x1180 and 1180x820, CLAIM's BACK and SEND whole and tappable above a
  400 pt keyboard at 1180x820). `KeyboardCaptureTests` (capture lane,
  `TYGAZEN_KB_CAPTURE_DIR`). EditMode 232/232, PlayMode 276/0/16.

## 0.32.3 — 2026-12-13

- A RENEW SURVIVES A KILL (BUG-2026-1212-0040, Cropsicles Mac). The device renew secret is one-use and the game center
  rotates it on every `Session.Renew`; a kill or crash that loses the new one leaves the spent one, whose next
  presentation answers 404 (and reads as a stolen copy), so the player was signed out. The rotated secret is now written to
  its own file in `Application.persistentDataPath` (a temporary file flushed to the disk, then moved over the old one)
  before the code reaches the game, as well as to PlayerPrefs with `Save()`, and read from the file first; the wizard's
  claim keeps it before it sets the session. SignOut deletes both. A test renews, drops PlayerPrefs' copy as a kill
  would, and checks the next renew presents the rotated secret, never the spent one. No API change.
- A PENDING SIGN-IN LINK SURVIVES A GAME UPDATE (BUG-2026-1213-0023). `PendingLink.Record` (the CHECK YOUR EMAIL state
  kept in PlayerPrefs) keeps its field names in the shipped DLL; through 0.32.1 the obfuscator renamed them (login, email
  and expiresUnix all to `A`), so the next build could not read a link the last one saved. A record in the old shape is
  read once by position and kept under the real names. The release gate (`Obfuscation~/verify.py` check 1c) no longer
  allows any self round-trip exception. TygaZenTheme's pill inks and role sizes keep their names too.
- PILL LABELS READ ON EVERY PILL COLOUR (BUG-2026-1213-0034; unity2godot's 1,440-pair sweep, Godot's `pill_ink`). A
  near-black label on a still darker pill counted as the lighter one and got a near-black outline, 1:1; it is now nudged
  to read like any dark label. EditMode sweeps every shipped theme's accent and secondary pill and 12 hues x 4
  saturations x 6 values x 5 inks.
- THE WISHLIST SAUCER'S HULL FADES AT ITS RIM (BUG-2026-1213-0021, cryst-9 at 1398x645). It was one flat disc with a hard
  edge, so on a wide screen the page past it read as a darker strip behind the signup card; it now fades to nothing as the
  web SDK's radial gradient does (0.06 to 45% of the radius, 0.05 at 80%, 0 at the rim).
- WISHLIST IDLE COST (BUG-2026-1212-0022). The field's pill labels carry the DynamicTransform usage hint, so an ambient
  frame moves them without rebuilding their glyphs. Measured on a Mac player at 1280x800, untouched 40 s, 8 samples: the
  field draws 0 frames at rest with reduced motion and 30 ambient frames a second with motion on; its own work is about
  2 ms a second. Process CPU in that harness: empty scene 9-10%, wishlist 13.2% (0.32.1) and 12.2% (this build), mean of
  three runs each; the 131% Cropsicles measured on 0.30.1 does not reproduce there.

## 0.32.1 — 2026-12-13

- THE SERVED LOOK WORKS IN THE SHIPPED PACKAGE. In 0.32.0's obfuscated DLLs every string in a title's served theme read as
  empty (colours, font family, background kind, frames; only the numbers survived), so no game got its look: the private
  JsonUtility wrapper `TitleTheme.Wrap` had its field renamed (`v` -> `A`) and JsonUtility reads a renamed field as null,
  without an error. The source tests could not see it; the consumer project on the package did. The same rename also hit
  `HubJson.Wrap` (a served string with an escape, e.g. `\"` or `\u00e9`, lost its value) and the hub's error body read by
  `ExtensionTransport` and `ProfileClient` (`HubErr`: the error code and message read as null). Each now keeps its field
  names (`[System.Reflection.Obfuscation(Exclude = true, ApplyToMembers = true)]`), and the release gate
  (`Obfuscation~/verify.py`, check 1c) fails a build in which any type read by `JsonUtility.FromJson<T>` has a renamed field.
  0.32.0 was tagged in the source repository only and never published; 0.32.1 is the first release with each game's look.
  No API change.

## 0.32.0 — 2026-12-13

- WHAT A GAME DOES: call `TygaZen.Title.Config` at boot, before it opens the wizard, so the wizard (and every screen
  opened after it) takes the title's served look; and register each font it ships with `TygaZen.RegisterFont` under the
  family name the served theme uses, spelled exactly as served (Cryst-9: "Saranai Game Bold"). A family the game has not
  registered keeps the default font.
- EACH GAME'S OWN LOOK ON EVERY TYGAZEN SCREEN (FEAT-2026-1212-0165, UI GDD section 12; Joe approved the look 13 Dec). The hub
  serves the title spec's `theme`, cleaned, on `GET /api/v1/title/config` (and `/config/public`), beside `copy` on the
  wishlist tree read and on the founders wall read (hub 1.0.488). The SDK reads it with the hub's own rules
  (`TygaZen.Titles.TitleTheme`: colours `#rrggbb` / `#rrggbbaa`, numbers in range, known keys only, a present 0 is a value)
  and keeps the last one read: `TitleConfig.Theme`, `FoundersWall.Theme`, `WishlistTree.Theme`. Read `TygaZen.Title.Config`
  at boot and every screen opened after it draws in the title's look; the founders wall and the wishlist also take it from
  their own first read and draw themselves again once if it differs from the look they opened with. `Init` forgets it.
  PRECEDENCE (GDD 12.7 q2): a game that passes its own `TygaZenTheme` to `Init` keeps it whole, as before; a game that passes
  none gets the served theme mapped over `TygaZenTheme.Default()` (GDD 12.3's Unity column: page = `Background`, card =
  `Panel`, cardLine = `PanelStroke`, ink / heading / muted, accent / accentInk, secondary / secondaryInk, field = `Field` and
  `CellBg`, fieldLine = `FieldStroke` and `CellStroke`, fieldInk, error = `FieldError`, danger / dangerInk, shadow =
  `PanelShadow`, youRow / youRowInk; shape radius = `PanelRadius`, buttonRadius (-1 = a full pill), stroke =
  `PanelStrokeWidth`, shadowOffset, gloss; type floors, upperHeadings, textShadow) on the wizard, the consent card, the
  report / block sheet and the blocked list; the founders wall and the wishlist draw their chrome in it (as they draw a
  game's theme since 0.31.0) when it sets colours or shape, the wishlist field takes page, info, `background.kind` (saucer /
  plain), `wishlist.palette` (supporter = the harvester colour, node = the pill base) and `wishlist.saucer`, and the wall's
  badge takes `founders.badge` (fill, rim, ink; the shape is fixed). Served text colours go through `Legible()` like a
  game's (4.5:1). The report sheet keeps its see-through dim: the page colour is never an opaque wall behind a sheet.
  NO THEME SERVED AND NONE SET = EVERY SCREEN EXACTLY AS 0.31.1 (the same theme object; captures compared pixel for pixel).
- THE GAME'S OWN FONTS: `TygaZen.RegisterFont(string family, Font font)`. Unity cannot load a font from a URL, so a game
  registers the font assets it ships under the family names its served theme uses (`type.display.family`,
  `type.body.family`, e.g. Cryst-9's "Saranai Game Bold"); every Tygazen screen then draws its display / body text in that
  font. Case does not matter; before or after `Init`; a null font unregisters. A served family that is not registered keeps
  the default font and logs `[Tygazen] font: <family> not registered` once per family. A Display / Body font on the game's
  own `TygaZenTheme` wins; where the game's theme leaves Display or Body unset, a registered served family fills it. The
  screens draw with `UnityEngine.Font` (UI Toolkit `StyleFontDefinition`), so there is no `FontAsset` overload.
- NOT YET: `builder.frames` (served 9-slice art for the avatar frame, profile card and panel frame) and
  `background.kind: image` (a CDN picture behind the wishlist; drawn as the plain page for now) need the SDK to download
  theme textures, which is new code: a follow-up. `type.pixel` has no Unity slot. A served font `url` is web only.
- `FounderBadge.Element(tier, size, fill, rim, ink)`: the badge in a title's own colours.

## 0.31.1 — 2026-12-13

- THE PLAYER TOKEN GOES ONLY TO YOUR PROXY (BUG-2026-1212-0076, P1, Cryst-9). The game's own token (`TygaZen.SetPlayerToken`,
  `Init(config, theme, playerToken)`) is now sent ONLY to a URL under one of the game's configured `*ProxyUrl` bases: the
  same scheme, host and port, and the path at or under the base's path (`PlayerTokenSource.For(cfg, url)` /
  `PlayerTokenSource.MaySend`). Never to `gameCenterUrl`, never to any other host: `https://a.com.evil.net` is not under
  `https://a.com`, `/api/tzx` is not under `/api/tz`, a userinfo trick (`https://a.com@evil.net`) is not either, and a
  `*ProxyUrl` set to the game center itself is ignored. Through 0.31.0 the shared extension transport sent the token on
  every call it routed as a "proxy" call, and the wishlist passes the game center's own base there for its keyless reads
  (the tree, the count, a signup page, the signup itself), so a guest's keyless tree read carried the game's JWT and the
  hub answered 401 "Invalid game key format". Every request builder now asks the same rule: the extension transport (News,
  Care, Rooms, Founders, Title, Wishlist, Graph, Safety, Reviews, Players), Progress (reads, clan writes, versus), Profile
  writes, and the clips client (events, consent, footage). The game-key path (editor/server code) is unchanged.
- THE FOUNDERS ROW FILLS THE PANEL (BUG-2026-1212-0077, Cryst-9 at a 1024x768 window). The wall's grid was exactly its cards
  plus half a unit wide; where the panel scale is not whole (0.96 at 1024x768) the panel snapped each card to device pixels
  and rounded the row's last card onto the next line: 4 columns asked, 3 drawn, and a strip about a card wide down the
  right. The avatar grid's rule from 0.31.0 now applies: the row gets a device pixel a card of slack, and the cards take
  the panel's width (cols cards and their gaps, edge to edge). A card is never narrower than its widest handle needs; it
  may now be wider (the row is filled instead of left short).
- A WRAPPED HEADING TAKES ITS HEIGHT (BUG-2026-1212-0077, Cryst-9: BECOME A TYGAZEN on two lines in a narrow left column, its
  second line over "Join the Tygaria community"). Every wizard heading is measured again at the width it really has once it
  is laid out (and shortly after, for a game font whose glyph metrics arrive after the first layout); a box shorter than its
  lines gets their height as its min height, so the line under it moves down. No change where the layout already holds
  every line (the SDK's own fonts at the 0.31.0 size matrix, with and without a thick panelFrame).
- panelFrame on the founders wall (Cryst-9's question), unchanged: the frame is the column's card, 9-sliced with the slot's
  declared border (slice scale 1: a texture pixel is a panel unit, like every other size on the panel), so the corners and
  edges keep their size and only the middle stretches; the column's content is inset by that border. `innerWindow` is not
  used by panelFrame. A slot with no border (all zero) is not sliced: the whole texture is stretched over the card, as the
  slot's contract says.
- Test lane: `WizardScreen.SizeOverride` also lays the founders wall out in a texture of that size.

## 0.31.0 — 2026-12-12

- EACH GAME'S OWN WORDS ON THE WISHLIST AND THE FOUNDERS WALL (FEAT-2026-1212-0077, Joe 12 Dec; the web SDK's 0.35.0). Each
  line is, in order, the game's own (the screen's options field, else `TygaZenTheme.Words` called with the SDK's line), else
  the title's words the hub serves (hub 1.0.485: `copy` beside `noun` on the tree read, `copy` on the founders wall read;
  each title's spec), else a NEUTRAL default with no game's vocabulary in it (the web SDK's words: "Join the wishlist",
  "Voting on:", "the whole map", "Queue position #N"...). Through 0.30.1 the wishlist's default was Cropsicles' crop-circle
  words; Cropsicles now serves them, so its screens read exactly as 0.30.1 drew them (but for `resting`, which shows
  when the tree read failed and so has no served words: it is the neutral line unless the game sets it). A served line the screen computes from
  a value is a template ({seq}, an em dash when there is none; {n}; {shown} {total}; {masked}; {noun} and {title} in any
  line; an unknown {name} stays as written). A served line is plain text (its `<` drawn as `<`), except metaBranch,
  metaDream and metaShipped, whose `<b>` is the screen's bold in its accent. Kickers, badges and node kinds are drawn in
  capitals as before. The served noun applies when the game passes none (`WishlistTreeOptions.noun` now defaults to null:
  the served noun, else "Supporter"); `WishlistTreeOptions.close` and `FoundersWallOptions.more` / `retry` default to null
  for the same reason (the same words when nothing is served). The wishlist panel's words wait for the first tree answer
  (or 1.5 s), so it never shows one set of words and then another; the wall puts the title's words in with the first wall
  answer. Lines the Unity screens draw: every founders key, and on the wishlist kicker, heading, lead, memberLead, field,
  plantOn, handlePh, emailPh, submit, sending, sent, sentTo, already, badEmail, badHandle, failed, offline, resting,
  linkBad, note, dashKicker, position, numbered, grow, copy, next, allDone, seeAll, recentre, you, founder, close,
  peopleHead, peopleNone, peopleMore, shipped, unshipped, soon, metaBranch, metaDream, metaShipped and every kind. The
  Unity screens have no text for hint, mapLabel, copied and shareNote (served or not, nothing draws them). Also as the
  web SDK: a server-side bad email says badEmail (it said "That email does not look right." alone), a send with no answer
  says offline, the hub's error word is read from the transport's "http <code> <word>" (handle-invalid never matched
  before, so a bad handle said "Something went wrong"), and a person's node card says "A fellow <noun> on the list" (no
  served key; it said "in the field"). The LOOK does not change.
- A TITLE WITH NO MILESTONES SHOWS NO MILESTONE BAR (the web SDK's 0.35.0; Cryst-9): the hub serves milestones [] with goal
  and next null for it, and the wishlist drew "All milestones unlocked!" over an empty bar. Now neither the bar nor the
  reward line shows; the count and the supporters row stay. A title with milestones keeps them, reached or not.
- A FAILED WISHLIST READ SAYS WHY IN ONE LINE (Cryst-9, 12 Dec): a failed Tree, Count or Me read writes one warning,
  `[Tygazen] wishlist: <status> <url without its query>` (e.g. `400 title_has_no_wishlist https://tygazen.com/api/v1/wishlist/tree`
  or `title-required ...`). Before, the screen said the map was resting and nothing reached the log. No query is logged, so
  never a viewer or an id. A guest tree read (no viewer, or not a 24-hex personaKey) goes to the game center keyless and
  never sends viewer=, with or without `wishlistProxyUrl` (`WishlistClient.TreeUrl`).

- THE FOUNDERS WALL AND THE WISHLIST TAKE THE GAME'S THEME (BUG-2026-1212-0045, Cryst-9 and Cropsicles on 0.30.1): both
  screens drew their own dark palette whatever `TygaZenTheme` the game passed to `Init`. When the game passes one, they now
  take it as the wizard does (`Legible()`). A game that passes NO theme sees both screens exactly as 0.30.1 drew them (Joe
  12 Dec; the founders wall's captures are pixel-identical, the wishlist's differ only in the moving field's shading, as
  two runs of the same build do), not the hub's default look. FOUNDERS WALL: the backdrop is
  `Background` (a `dimOverGame` theme has no opaque backdrop, so the wall keeps its slate there; it stays opaque); the
  column sits on the wizard's card (`Panel`, `PanelStroke` at `PanelStrokeWidth`, `PanelRadius`, `PanelShadow` at
  `ShadowOffset`, the `panelFrame` art); the founders panel is `Field`; a founder is a cell (`CellBg`, `CellStroke`, 8
  round on a rounded card); the handle is `Ink`, the Since date, the number, the sub line and messages `Muted`, the
  title, the count, the kicker and the tier `Heading` (each held at 4.5:1 on its surface), the title in `Display` with
  `TextShadow`; JOIN THE WISHLIST is the primary pill (`Accent`, the pill ink and its outline), CLOSE, SHOW MORE and RETRY
  secondary pills (`Secondary`), all at `ButtonHeight` (never under 44), `ButtonRadius`, a 2-pt `Ink` stroke or with
  `Gloss` the candy ring and highlight, upper case in `Display` (a glossed pill carries its label as a child drawn over the
  highlight, so it keeps its width). On a phone the card sits 8 from the edge and the frame art's border is its only
  inset, so two founders still share a row at the floor. WISHLIST: the goal card, the node card, the breadcrumbs
  and the sign-up card are the wizard's card (`Panel`, `PanelStroke`, `PanelStrokeWidth`, `PanelRadius`); text `Ink`,
  quiet lines `Muted`, headings and kickers `Heading` (the headings in `Display` with `TextShadow`), the counts, the bar
  and the good news `Accent` (held at 4.5:1), errors `FieldError`; the email, handle and share fields, the chips and the
  bar's track `Field` with `FieldInk` and a `FieldStroke` line; WISHLIST is the primary pill, CLOSE, RECENTRE, SEE ALL and
  COPY secondary pills. Kept as before (no theme slot): the field itself (its background, the node colours, links, the
  saucer, the web SDK's palette), the wall's vignette, the gold founder badge, the node card's left edge in the node's
  colour, both screens' own text sizes (still never under the tier floor) and the pills' press motion. A game that sets
  `FoundersWallOptions.colors` or `WishlistTreeOptions.colors`, or writes into the default object (still there, never
  null), keeps that palette exactly as 0.30.1 drew it, theme or not; a palette left at its defaults gives way to the theme.
- 4:3 GRIDS KEEP THEIR COLUMNS (BUG-2026-1212-0024 follow-up, Cryst-9 on iPad): where the panel scale is not whole (a
  1024x768 window draws 0.96 pixels a unit) a row of exactly its cells plus half a unit rounded its last cell onto the
  next line: SPAWN drew 2 columns with a 161-unit strip down the right. A row now gets a device pixel a cell of slack.
  Measured in the grid test, which now checks the DRAWN row (cells on the first line, strip at the right edge) at 390x844,
  360x640, 1280x800, 1024x768 and 768x1024 (160 dpi), 2048x1536 and 1536x2048 (264 dpi), 1366x1024 and a 1024x768
  window: every grid holds its columns, strip 7-9 units (the last cell's gap).
- RESEND ON CHECK YOUR EMAIL SENDS, AND SAYS SO (BUG-2026-1212-0034, Joe on Cropsicles, log in): the screen kept its
  status poll in the same coroutine slot RESEND reads as "a send is out", so for the link's whole 15 minutes every RESEND
  tap past the cooldown was dropped with no word and no log line. The poll has its own slot now. A tap reads Sending...
  on the pill, then "Link sent again. Check your inbox and spam." with the 30 s countdown on the pill, or the hub's reason
  in the inline error (the question, too many links from this network, or its wait, which the pill then counts down;
  a bare 429 now says "A link just went out. Try again in 30s." instead of "check your connection"). Every resend, from
  the screen or `TygaZen.Signup.Resend`, logs one line, the status and the hub's reason only, never the address:
  `[Tygazen] resend: 200 ok (log in)`, `[Tygazen] resend: 400 check_required (join)`. Log in and join alike.
- A FIELD'S FIRST LETTER AND CARET ARE NOT CLIPPED (BUG-2026-1212-0036, Cropsicles' 'j'): UI Toolkit clips a text input
  at its content box, so the field's 12 px padding sat outside the clip and a glyph with a negative left bearing lost its
  hook. A quarter of an em of that padding (at least a fifth of the Body size at every tier, never more than 12 px) now
  sits on the text inside the clip, both sides; the text starts where it did.
- PILL LABELS STAY THE GAME'S OWN WHITE ON A BRIGHT CANDY PILL (BUG-2026-1212-0023, Cropsicles): white on their green
  pill is 2.14:1 and on their blue 3.66:1, so `Legible()` nudged the label to a dark grey that read as a smudge. A label
  LIGHTER than its pill that fails 4.5:1 is now kept and drawn with a thin dark outline in the pill's own colour family
  (`TygaZenTheme.PillInk`; the outline reads at 4.5:1 or better against the label, else near-black). A pair that passes
  is untouched (the default theme is unchanged); a dark label that fails is nudged as before. Pills and selected chips.
  New theme slot `ButtonInk` (alpha 0 = unset): one label colour for both pill kinds. `AccentInk` as other screens use
  it is unchanged.
- GRIDS FILL THEIR CARD (BUG-2026-1212-0024): the face grids (SPAWN, every Customise tab) and the flag grid sized their
  cells from the column's computed width, not the grid card's real one, leaving a strip down one side (1280x800) or
  both (phones). Once laid out, the cells take the card's inner width: at 390x844 / 360x640 / 1280x800 the cells and gaps
  now use 300-302 / 270-272 / 464-465 of 302 / 272 / 467 px, centred. Same columns as before.
- A SEARCH FOR THE FLAGS (FEAT-2026-1212-0038): with the flag grid open, the WHERE DO YOU PLAY FROM? field becomes a
  search field in the same slot ("Search country or code", Body type, never under the tier floor), so nothing moves and
  the grid keeps every row it had. Typing filters in place by name ("king", "united") or ISO code ("gb", "DE");
  "Prefer not to say" always stays; picking a flag clears it, and back closes the grid as before.
- PROFILE WRITES FROM A GAME (Joe 12 Dec: games change a member's face with this SDK's builder and rename their handle;
  hub 1.0.476, QA and prod; the web SDK's 0.34.0). New `TygaZen.Profile`: `Update(personaKey, ProfileChanges
  { displayName, country, handle, clearCountry })` and `SetHandle(personaKey, handle)` over
  `PATCH /api/v1/players/<pk>/profile`, `SetFace(personaKey, PixelArtConfig)` over `PUT /api/v1/players/<pk>/profile/face`,
  plus `Profile.Errors` and `Profile.Configured()`. From a build they go through the new
  `GameCenterConfig.profileProxyUrl` (a BASE: the client appends `/<personaKey>/profile` and `/<personaKey>/profile/face`,
  with the game's own player token, never a key; README has the proxy's rules); editor/server code may pass a gameKey.
  The answer is a typed `ProfileResult`: `ok` with `profile { personaKey, handle, displayName, country, avatarUrl }`, or
  `error` "http" with the hub's `code` (handle_invalid, handle_length, handle_reserved, handle_taken, face_invalid,
  face_family_not_offered, unknown_field, nothing_to_change, not_a_member_of_this_title, guest_unverified,
  profile_rate_limited, ...), its `message` and `retryAfter` (seconds, from Retry-After as a number or an HTTP date;
  -1 when none); "transport", "profile-not-configured", or a call refused before any request. A face is sent as the hub's
  `{ seed, parts, colors }` only (and `patch` when it has one): the eight parts and eight colour slots of the hub's
  sanitizer, the builder's colours by group renamed to the hub's `hairColor` style, an off part as null only where the
  hub allows off, hex lower case without `#`; probabilities, the catalogue and unknown parts are not sent.
- THE WIZARD'S SAVE WRITES THE MEMBER'S TYGAZEN. On a return visit (`Signup.Edit`, Save on MAKE IT YOURS or on the Body
  step) with `profileProxyUrl` set, Save sends the builder's face through `SetFace`: the pill reads SAVING... and one
  status line under the player says "Saving..."; when the hub takes it the screen closes as before, the face is kept on
  this device and `Events.FaceChanged` fires; a refusal keeps the screen open with one line saying why (e.g. "Too many
  changes. Try again in 2 min.", "This face could not be saved: <the hub's part>") and Save tries again; the device keeps
  the old face until the hub took the new one. New `Events.FaceSaved(ProfileResult)` hears every answer. With no proxy
  (or no personaKey) nothing is sent and the face is kept on this device only, exactly as before. Before a save the edit
  screen is pixel-identical to before this change (390x844 and 1280x800).
- THE WISHLIST FIELD'S AMBIENT MOTION IS BACK, AT A MEASURED COST (Joe, after 0.30.1; the web SDK's 0.33.2): 0.30.1 paused
  the field's frame loop once it was at rest, and with it the saucer's slow spin and pulse and the pills' gentle drift
  froze. They run again. Once the springs, tweens and particles are at rest the field draws AMBIENT frames: at most 30 a
  second, only while the field is shown (its panel attached, nothing above it hidden or transparent, on screen inside the
  panel and any scroll view) and the application has focus and is not paused, never with reduced motion (the loop still
  stops right after the fit, as in 0.30.1). An ambient frame steps no spring and rebuilds no mesh that does not move:
  the field's own mesh keeps only the saucer's hull and spokes; each plate is its own element, turned by its rotation and
  faded by its opacity (its mesh made once per camera zoom); each pill is its own element moved by its transform (its
  mesh made once, again only when its look changes); the labels move by transform (no layout, no text measured); only
  the links are drawn anew. Spin, pulse and drift use 0.30.0's formulas and speeds on the field's own clock: a hidden
  screen (checked 4 times a second, nothing drawn), an unfocused or paused application, or a disabled component pauses
  it, and it resumes where it stopped (the first frame back moves a pill 0.03 world px). Input, a resize or refit, data,
  tweens, the intro and particles run the full-rate path exactly as 0.30.1, then it drops back to ambient. The settled
  rest positions are unchanged (0 px off target); with reduced motion nothing changed. No API change.
  - Measured (Cropsicles-like tree, 10 s untouched after the intro, the player held at 60 frames a second, rendered to a
    390x844 / 1440x900 target): 0.30.0 57-58 field frames a second, UI time 64-65 ms a second; 0.30.1 0 frames (motion
    frozen), 10-11 ms a second; now 28 ambient frames a second, 20 ms a second (0.07 ms in the field's own frame, under
    0.01 ms of mesh made per frame, 0 field, pill or plate meshes rebuilt). The same moment drawn by the ambient layer
    and by a full frame differs only in sub-pixel label antialiasing (a label moves by transform, unrounded).

## 0.30.1 — 2026-12-12

- THE WISHLIST FIELD DRAWS FRAMES ON DEMAND (BUG-2026-1211-0086, Cropsicles launch P1; the web SDK's 0.33.1): the tree
  stepped and repainted its field every 16 ms for the life of the screen (a perpetual drift on every pill), so an untouched
  wishlist redrew ~60 times a second forever (measured: 125 steps and 125 repaints in 2 s idle). Now input (pointer, drag,
  wheel, pinch, hover), a resize or refit, new data, a tween, particles or the springs ask for frames, and the loop pauses
  once every pill's remaining swing is under 0.25 world px; a pill that close is put exactly on its target, where the old
  loop converged. The saucer spin and pill drift run on their own clock, which holds while the field rests and resumes
  with no jump. Reduced motion puts pills on their targets and stops right after the fit. Measured after: 0 steps and 0
  repaints in 2 s idle at 390x844 and 1440x900, motion and reduced; settled in about 2 s with motion. No API change.
- YOUR ROW ON THE BOARD READS IN EVERY THEME (BUG-2026-1211-0085, Cropsicles at 1280x800): on PICK YOUR HANDLE and DONE
  the player's own row drew its rank, handle and "you" in the AccentInk that `Legible()` had darkened for a bright Accent
  pill, on the darkened Accent fill: Cropsicles' green row was #404040 on #2E5A22 (1.28:1). New theme tokens
  `YouRow` (fill; unset = Accent at 45%, as before) and `YouRowInk` (text; unset = the game's own AccentInk), drawn
  through `YouRowFill` / `YouRowText`: the game's ink is kept when it reads at 4.5:1 on the fill, otherwise the row
  takes near-white (#FAFAFA) or near-black (#121212), whichever contrasts more. Cropsicles now draws its own white,
  8.12:1; the default theme is unchanged (white on #660715, 13.07:1); the candy capture look goes from 2.88:1 to
  #FAFAFA at 5.99:1. Neighbour rows are unchanged. No API removed.
- A HANDLE ON THE BOARD IS WHOLE, ON ONE LINE (same bug, phone width): at 390x844 in Cropsicles' framed card every
  handle on PICK YOUR HANDLE was cut to about five characters ("@moss...", "@joe_far..."). Each board handle is measured
  after layout; when one does not fit whole beside its flag and score, the board's rows restack with the handle on its
  own line and the flag with the score (or "you") under it, in about the inline row's height (rows padded 4 instead of 8),
  so the fold keeps the same neighbours. Stacked and still too wide, a handle shrinks toward the tier floor (14 on a
  phone, never under), and only at the floor does the ellipsis show. The stacked layout is kept across redraws until the
  screen size changes. DONE's own row follows the same rule. The fold trim now waits for a just-redrawn row's first
  layout (judged unlaid, it read as "below the fold" and dropped every neighbour).
- `TygaZen.Reviews.Mine` asks the read for the member only (`?author=<personaKey>`, game center 335abe9): a game center
  that filters echoes `author` and answers in one call. An older game center ignores the parameter and answers the whole
  title, so `Mine` still pages it as before (at most 10 pages of 100) and picks the member's review by
  `author.personaKey`. A personaKey that is not 24 hex is not sent as `author` (the game center would refuse it with 400
  `invalid_author`). No API change. Same as web `Reviews.mine()`.

## 0.30.0 — 2026-12-11

In this release:
- Everything in 0.29.2 (below): founders wall handles on one line and cards sized to need; wishlist field v2 with the
  supporters lists, the text floor and no cut text; the panel scale shared with the wizard.
- REVIEWS module calls (`TygaZen.Reviews`): list, summary, mine, submit, remove. Calls only, no review UI.
- `TygaZen.Founders.SetWallVisible`: the per-game founders wall opt-out.
- Wishlist `founder` and `you` on supporter rows, `you` through `GameCenterConfig.wishlistProxyUrl` (`/tree?node=&viewer=`).
- `TygaZen.Session.Renew` / `CanRenew`: a saved session renews with the device renew secret; `Session.SignOut` deletes
  it and retires it at the game center.

- `TygaZen.Session.Renew(Action<string> done)` (game center device renew secret; Cropsicles' launch P1, BUG-2026-1211-0016): the wizard's claimed poll now also hands over a renew secret, kept in PlayerPrefs `tygazen.renew` and never exposed. On a saved session (relaunch, reinstall that kept PlayerPrefs, cleared game token) `Renew` trades it at `POST /auth/join/renew` for a fresh one-use code for YOUR server to redeem at `/api/v1/players/exchange`, with no email, rotates it, and raises `Events.SignInCode` too. `done(null)` with `LastRenewError` `not_found` / `no_renew_secret` means sign in again. Concurrent calls are joined into one request. `Session.CanRenew`. `Session.SignOut` deletes it and retires it at the game center. `GameCenterClient.Renew`, `RevokeRenew`, `LastStatus`. Needs game center with `/auth/join/renew` (not yet on QA or prod).
- `TygaZen.Founders.SetWallVisible(visible, done, gameKey?, personaKey?)` (game center: per-game founders wall opt-out, Joe 11 Dec; web `Founders.setWallVisible`): the signed-in member hides themselves from, or returns to, THIS game's founders wall and its counts. Founder status, badge and lookup are untouched; other games' walls are not affected. A write: `GameCenterConfig.foundersProxyUrl` + `/wall-visibility` (PUT `{personaKey, visible}`, the player token as Authorization; your proxy adds a progress key), or a gameKey from editor/server code. A refusal reads `http 404: not_a_founder`; locally `personaKey-required`.

- REVIEWS: `TygaZen.Reviews`, one review store for every surface (game center `/api/v1/reviews`, FEAT-2026-1211-0041), the
  same calls as web 0.33.0. A Tygazen has one review per title; writing again updates it.
  - `List(page, limit, done)` -> `ReviewsPage { reviews, publisherNotes, aggregate, page, limit, totalPages, hasMore }`; each
    `Review` carries `author` and `badges { founder, verifiedBuyer, publisher }`; the publisher's own note comes apart in
    `publisherNotes`, never in `reviews`, the count or the average. Reads go a gameKey (editor/server) >
    `GameCenterConfig.reviewsProxyUrl` > the keyless `/api/v1/reviews/public?title=` (title opt-in); `keyless: true` forces it.
  - `Summary(done)` -> `ReviewsAggregate { count, average, averageStars, badges }`, kept 30 s (`fresh: true` skips it).
  - `Mine(done)` -> `ReviewMine.review`, the signed-in member's own review or null (pages the read).
  - `Submit(rating, title, body, done)` and `Remove(done)`: the signed-in member's own review through `reviewsProxyUrl`
    (POST / DELETE on the base; your proxy sets personaKey from YOUR session).
  - Refusals before any request: `personaKey-required`, `rating-invalid`, `body-invalid`, `title-too-long`,
    `reviews-not-configured`. The per-star distribution is web only (JsonUtility cannot map its number keys).
  - Calls only. The review UI follows the UI GDD process.

## 0.29.2 — 2026-12-11

- Founders wall: a handle sits whole on ONE line, never broken and never cut with an ellipsis (Cropsicles, 11 Dec). A card
  is as wide as it NEEDS: the widest handle at body size, with the Since date and the badge row (each on one line) and
  the avatar as other floors, plus padding. The grid uses the page width, takes the columns that fit (1 to 6) and is
  centred; cards are never stretched (5 at 1440 on Cropsicles' wall). A handle too wide for its card shrinks, never under 14 pt, and a long handle never drops a phone to one
  column: the phone grid is tighter and the handle shrinks toward the floor for two (web 0.32.2's rule).
- Text floor (GDD Q1): every text on the founders wall and the wishlist view is at or over the tier floor, 14 pt phone,
  18 pt tablet, 20 pt desktop: pills, chips, the goal card and its Next line, breadcrumbs, the people list and its
  tags, the panel, the node card, the founders card number and handles. When the pills do not fit at the floor, the
  ring and the grid give way, never the text.
- Panel scale: the founders wall and the wishlist now take the wizard's rule. On a phone or tablet build with a dpi one
  panel unit is one point, so a tablet gets a tablet's room instead of a phone blown up (`TygaZenTheme.PanelReference`,
  shared by all three screens).
- Wishlist field v2 (UI GDD section 11, as web 0.32.1):
  - The field holds the game's structure only (the root and its categories). Supporters are never pills in it; each
    category pill carries its supporter count at the name's size.
  - Pill names are never under the tier floor and the field uses the room it has: the largest pill size, from the
    tier's chip size down to the floor, at which what the field must show fits apart. Names are measured in their own font, never estimated.
  - The field fits the free area (12 under the goal card, 12 above the panel or the open sheet on a phone or tablet, 12
    left of the panel and above the breadcrumbs on a desktop): an ellipse sized to it, then a parting pass so no two
    pills touch. Opening a category refits to show it and its parts; when they cannot sit apart round the ring, they
    are laid out as a grid in the free area (the category on top, its parts in as many columns as fit).
  - No pill is ever cut: a pill is drawn only while it is wholly inside the field and wholly in the free area (never half
    under the goal card, the sheet or the panel); with a category open, a pill outside it that touches it is left out.
  - No text is cut with an ellipsis on these screens: the milestone line wraps whole (on a narrow view it goes under the
    count, full width), and a node card taller than its room scrolls its body instead of cutting the blurb.
  - Breadcrumbs sit top-left (under Close on a desktop, under the goal card on a narrow view, where the field starts
    under them), only while something is open.
  - The whole field's card (See all, or a tap on the root) closes any open category: the field is the root and its
    categories on the fitted ring again. A tap on the root never folds the field away.
  - Recentre appears after a pan, a pinch or a wheel zoom.
  - Under the goal card, a supporters row: the newest handles as whole chips (a chip that does not fit is hidden, never
    cut) and See all.
  - The node card lists the people: "Supporters · N", flag, handle, a Founder tag, the member's own row pinned first with
    You, "Showing the newest N of M", scrolling inside the card, and a close button. On a phone or tablet it is a bottom
    sheet over the signup panel (the lower 45% at most); on a desktop it sits top-left and never runs past the bottom.
    The goal card, the node card and the signup panel are opaque.
  - At 900 wide and under, a guest's signup panel is compact (heading, Planting on, one button); the first tap opens
    the email field.
  - `founder` and `you` on supporter rows come from the game center (BUG-2026-1211-0047). `you` needs a keyed read:
    set `GameCenterConfig.wishlistProxyUrl` and the tree is read as `<wishlistProxyUrl>/tree?node=&viewer=<personaKey>`
    with the player token (your proxy checks the player and adds a standing:read key); without it the tree stays
    keyless (founder tags still show, no You). Same as web 0.32.2's `Wishlist.tree(node, { viewer })`.
  - New: `WishlistNode.founder`, `WishlistNode.you`, `GameCenterConfig.wishlistProxyUrl`, `WishlistClient.Tree(node,
    done, viewer)`; options `seeAll`, `recentre`, `peopleNone`, `you`, `founder`.

## 0.29.1 — 2026-12-11

Fixes from Cropsicles (unity-demo-game), found in their game at 390x844 and 1440x900:
- Founders wall (BUG-2026-1211-0011): the backdrop is opaque (a soft vignette, nothing of the game shows through); a
  handle is never cut with an ellipsis, it breaks onto a second line at the card width; no desktop scrollbar with arrows
  (drag, wheel and swipe scroll it); Close sits in the wall's own top bar at the top LEFT, inside the safe area, never over
  a game's corner button. `FoundersWallOptions.showClose` (default true) turns it off for a game that frames the wall.
- Wishlist tree (BUG-2026-1211-0013): with many supporters no two pills overlap and no category label draws on another.
  The categories sit evenly round their own ring; supporters are packed outside it so each pill touches no other; pills
  that crossed during the burst slide back to their places instead of freezing overlapped. On a phone the pills' text
  is at the 14-pt floor and the signup panel is compact (heading and button; a guest keeps the opt-in note), the tree
  centred in the space the goal card and the panel leave; on a wider screen the whole tree fits left of the panel.
- Avatar editor (BUG-2026-1210-0046): chips follow the theme's UpperHeadings like every other label ("QR CODE",
  "PIXEL TAG"). The BACK / SAVE bar no longer covers content: checked at 1440x900 and 390x844 on the 3D body step at
  its foot, in the default and Cropsicles looks (this layout was already right since 0.26.x).
- Signup.Edit after Log in (BUG-2026-1210-0016): proved with the bug's own steps (a member signed in, Edit from the
  lobby): the editor opens on the member's own face, with no SPAWN, no "Nothing is saved yet", no Log in link.

## 0.29.0 — 2026-12-11

- THE REPORT AND BLOCK SCREENS (UI GDD section 10, Joe's OK 11 Dec; App Store guideline 1.2), native, the same screens as
  @tygaria/tygazen 0.32.0:
  - `TygaZen.Safety.ShowActions(target, onClose, theme)`: the action sheet for `SafetyTarget.Player(personaKey, handle,
    avatarUrl)` or `SafetyTarget.Clan(clanId, tag, name, crestUrl)`. A bottom sheet on a phone, a centred card 420 wide from
    tablet up. Report opens the reason list (the two urgent reasons say they go straight to the safety team), an optional
    note (500 characters, with a counter) and the confirmation ("We review every report within 24 hours"), which offers
    "Also block" for a player not blocked yet. Block asks once and says they are not told; Unblock needs no question. Null
    for the player themself. `onClose(SafetySheetResult { reported, reportId, blocked })`. Embed with
    `Wizard.SafetySheetScreen.Build(element, host, target)`.
  - `TygaZen.Safety.ShowBlockedList(onClose, options)`: "Blocked players" with the count ("1 blocked player"), a row per
    player with Unblock; loading, empty, error with Retry and offline. Names come from `BlockedListOptions.resolve`, the
    names seen when blocking from the sheet, or `TygaZen.Players.Verified` (careProxyUrl); an unnamed row reads "A Tygazen",
    never an id. Embed with `Wizard.BlockedListScreen.Build`.
  - Drawn with the game's theme made legible (`TygaZenTheme.Legible()`); the game's theme object is not changed.
- `TygaZenTheme.Danger` / `DangerInk` (the Block tone); `Legible()` also makes DangerInk read on Danger and FieldError on
  the card.
- `SafetyTarget` carries the display fields the sheet shows (handle, avatarUrl; tag, name, crestUrl); they never travel
  to the game center.
  - Review pass (11 Dec): every step is a fixed top (target, heading, offline chip, the error with ONE Retry under the
    header), a middle that alone scrolls (with a fade when there is more) and the pills pinned in a footer, so a short
    screen never pushes Next/Back away. Block on the first sheet is a normal secondary pill; the 10.3 confirm "Block <handle>"
    is OUTLINED red on the sheet surface with a drawn block mark (Joe's ruling; the red checked at 4.5:1). A failed block
    returns to the sheet's actions. The confirmation keeps the target header; the note field has no extra label (the
    placeholder carries the words). The blocked list has a Close pill under it. Disabled pills: 45% opacity, no gloss.
- Wishlist tree, phone width (Cropsicles' real tree, 11 Dec): the node card sits under the goal card's MEASURED bottom
  (+12, re-measured on resize) instead of a fixed top, so a long milestone reward no longer covers the progress bar; the
  count ("68 harvesters") is one line (its size steps down, never under the floor); on a phone the reward line clamps to
  two lines with an ellipsis (the whole line in its tooltip) and the gate chip stays visible.
  The node card stops 12 above the signup panel on a phone: its blurb is cut with an ellipsis (the whole blurb in its tooltip) by as much as it would overlap.

## 0.28.0 — 2026-12-11

- REPORT AND BLOCK (`TygaZen.Safety`, game center 1.0.461; App Store guideline 1.2). Same names as the web SDK 0.31.0:
  - `Safety.Report(SafetyTarget.Player(personaKey) | SafetyTarget.Clan(clanId), reason, note, done)`: `reason` one of
    `Safety.Reasons` (harassment, hate, sexual, spam, cheating, impersonation, other, child_safety, illegal; the last two
    are urgent); note up to 500 characters or null. `SafetyReport.reportId`, `status` "pending", `repeat` when this member
    already had an open report on that target. Reports reach the game center's moderation queue, acted on within 24 h.
  - `Safety.Block(personaKey, done)` / `Safety.Unblock(personaKey, done)`: `SafetyBlock.blocked` / `changed`, idempotent. A
    block lives on the Tygazen account, in every game; the blocked player is not told.
  - `Safety.Refresh(done)` reads the signed-in member's list; `Safety.Blocked` (newest first) and `Safety.IsBlocked(personaKey)`
    answer from it with no call. The SDK reads it on sign-in and drops it on sign-out (`Safety.Forget`).
  - The acting member is the signed-in one (`TygaZenSession.Player.personaKey`). Through `GameCenterConfig.safetyProxyUrl` (a
    BASE: the client appends `/reports`, `/blocks`; your proxy sets personaKey to your session's player), or a gameKey from
    editor/server code. `Safety.SafetyClient` for calls on behalf of a named member (server code).
  - Not yet: the SDK does not drop a blocked player's presence, challenges or chat by itself; use `IsBlocked` where they arrive.

## 0.27.2 — 2026-12-10

- The wizard stays LEGIBLE under any game theme: text colours that fall under 4.5:1 (WCAG AA) on their surface are nudged
  just enough to pass, for the wizard only; the game's `TygaZen.Theme` is never changed. `TygaZenTheme.Readable(fg, min,
  surfaces...)` and `TygaZenTheme.Legible()` (a corrected copy) are public for a game's own screens.

## 0.27.1 — 2026-12-10

- The founders wall's call to action closes at the FOUNDER WINDOW (`TitleConfig.foundersCloseAt`, game center 1.20.0), not at launch; `TitleConfig.FoundersClosed(utcNow)`. Cropsicles and Chessingo keep founders open to 31 Dec.

## 0.27.0 — 2026-12-10

- THE WISHLIST AND FOUNDERS UI SHIP IN THE SDK, native (no webview), the same views as the web SDK 0.30.0 (Joe: no game
  rebuilds them; ported from Cropsicles' own pages):
  - `TygaZen.Wishlist.Show(options, onClose)`: the whole wishlist tree (radial field, spring physics, the saucer, drag, pan,
    wheel and pinch zoom, node panel, signup form, confirmed dashboard, milestone bar). `options.personaKey` for a signed-in
    Tygazen: no email field, one tap. Embed with `Wizard.WishlistTreeScreen.Build(element, host, options)`.
  - `TygaZen.Founders.ShowWall(options, onClose)`: the founders wall (count, cards with avatar, Since date and badge, Show
    more, offline and empty states, the call to action that closes at launch). Embed with `Wizard.FoundersWallScreen.Build`.
  - `TygaZen.Founders.Badge(tier, size)` (UI Toolkit) and `BadgeTexture(tier, px)` (uGUI RawImage / sprite): the gold badge
    for any row.
  - Themed per title: `WishlistTreeColors` / `FoundersWallColors` (defaults are Cropsicles' look), fonts, noun and copy.
- `WishlistClient.SignupMember(personaKey, opts, done)`: one tap for a signed-in Tygazen; `WishlistSignup.sentTo` is the
  masked address. Needs game center 1.0.457.
- `TitleConfig.launchedAt` + `HasLaunchDate` + `Launched(utcNow)`. Needs game center 1.19.0.
- `GameCenterConfig.provisionOnGameCenter` is marked obsolete: it never did anything.

## 0.26.3 — 2026-12-10

- CHECK YOUR EMAIL no longer asks the human check a second time: a send that got through answers a resend pass
  (`ClaimResp.resendPass`), and RESEND sends it (`GameCenterClient.Resend(email, token, answer, resendPass, done)`).
  The question comes back only when the pass is spent or past its time, or after "Use another email". Needs game
  center 1.0.455; an older one sends no pass and the wizard asks as before.

## 0.26.2 — 2026-12-10

- `Session.SignOut` leaves nothing of the member on the device: the kept face, its owner, the look and the masked
  address all go (Cropsicles, 10 Dec).
- `TygaZen.Signup.SignedInAs`: the MASKED address (j•••@g•••.com) the game center sent this member's link to on this
  device, for a game's account panel; null otherwise. Only a masked address is ever kept, only for its member. The SDK
  still stores no email.
- Account deletion: open `https://tygazen.com/account/delete` from your DELETE ACCOUNT button (game center
  FEAT-2026-1210-0023; Apple 5.1.1(v)).

## 0.26.1 — 2026-12-10

- `Signup.Edit` for a member who came back through Log in opens THEIR face on Customise (read from the game center, the
  avatar read's config, through `avatarProxyUrl`), never the guest SPAWN (Cropsicles P1, 10 Dec). The kept face now
  records whose it is, so a second member on the same device never opens the first member's face; `Avatar.Mine` and
  `MyBody` follow the same rule. A member whose face cannot be read: `onDone(null)`, `Client.LastError` says why.
- Log in (Welcome back) takes an EMAIL OR A HANDLE (FEAT-2026-1210-0010, Joe P1 via Cropsicles): the field reads
  "Email or handle", a handle may carry its @, and the game center resolves it to the member's email, mails the link
  there and answers only a masked address. Joining still asks for an email. `WizardController.IsEmailOrHandle(s)`.

## 0.26.0 — 2026-12-10

- `VersusRatingRow.country` and `VersusRatingRow.clanTag` (game center 1.18.0): ladder and around rows say where the
  member is from and their clan in this title, as board rows do (empty when unset).
- New, the launch calls (the JS SDK 0.27.0 set, game center 1.14.0):
  - **`TygaZen.Founders.Wall(q, done)`** (`FoundersWallQuery` order, limit, cursor, test) -> `FoundersWall` { count, rows,
    nextCursor, HasMore }: keyless `/api/v1/founders/public?title=` by default, `GameCenterConfig.foundersProxyUrl`, or a gameKey.
    test is include | exclude (else refused locally, test-invalid).
  - **`TygaZen.Founders.Lookup(personaKeys, done, test)`** -> `FoundersLookup.byPersonaKey` (EarlySupporter or null), up to
    200 keys (deduped); foundersProxyUrl + /lookup or a gameKey, no keyless twin (founders-not-configured).
  - **`TygaZen.Title.Config(done, platform, version)`** -> `TitleConfig` { notice + HasNotice, update + HasUpdate, links,
    seasons, Switch(name), HasSwitch(name), Version(platform) }: keyless `/api/v1/title/config/public?title=`, or
    `GameCenterConfig.titleProxyUrl` + /config, or a gameKey. Read only.
  - **`TygaZen.Players.Verified(personaKey, done)`** and **`Resolve(done, device | realtime)`** -> `PlayerWho` { via,
    personaKey, handle, guest, verified, NotFound }, through careProxyUrl or a gameKey; exactly one of device / realtime.
  - **Guests**: `GameCenterConfig.guestToken` (runtime only, never saved): the signupToken your server got from
    POST /api/v1/players/guest; the wizard's claim sends it as `guest`.
  - `HubJson` (Member / Members): the hub's maps (versions, switches, the lookup) that JsonUtility cannot read.
  - Tests: `LaunchCallsRequestTests` (9, PlayMode, a stand-in hub: keyed / proxy / keyless paths, local refusals, the guest
    on the claim with a CONTROL). PlayMode 147/147 (7 env-gated skipped), EditMode 158/158.
- New: **friends ranking** (game center 1.17.0, FEAT-2026-1209-0174): `BoardQuery.friendsOf` on `Boards`, and
  `VersusLadder(limit, offset, friendsOf, gameKey, done)`: the board or ladder among one member and their friends
  (mutual follows). `rank` counts among them; each row adds `globalRank` (its place on the whole board or ladder);
  `page.friendsOf` (`FriendsOfInfo`: personaKey, friends, truncated) with `HasFriendsOf`. Through a proxy, set
  friendsOf from the signed-in session. An empty friendsOf on the ladder is refused locally (`friendsOf-required`).
- New on `BoardQuery`: `period`, `around`, `radius` (game center 1.16.0). `ProgressClient.BoardsQuery(q)` is public.
- Unchanged: a BoardQuery with none of the new fields sends the query 0.25 sent (EditMode CONTROL). EditMode 158/158.
- Fix (BUG-2026-1209-0073, unity-demo-game): at 1280x800 with a title's own font and gloss pills, PICK YOUR HANDLE stacked
  BACK over THAT'S ME. The action row was decided on an ESTIMATE (0.72 em a letter); it is now settled after the first
  layout on the labels MEASURED in their real font, either way (row when they fit, stack when they do not). A phone in
  portrait still always stacks (7b.4).
- Fix (BUG-2026-1209-0072, unity-demo-game): the board rank column fitted "#99"; "#100" crowded the face and "#1704" ran
  under it. The column now takes the widest rank shown, measured, so every row's face stays in one column.
- Tests: WizardCompositionTests `Handle_actions_share_one_row_at_1280x800_with_gloss_pills` and
  `Handle_rank_column_fits_the_widest_rank_and_the_faces_still_line_up` (42, 101, 1706), both failing before the fix.
  PlayMode 138/138 (7 env-gated skipped), EditMode 158/158.

## 0.25.2 — 2026-12-09 (the sign-up wizard to the UI GDD; Founders)

Two parts: the sign-up wizard rebuilt to the UI GDD (legibility, BUG-2026-1208-0697, then the design passes 2, 3, 3b
and 3c, signed off by Joe on 2026-12-09), and `TygaZen.Founders` for a founders edition.

### The sign-up wizard (legibility and the UI GDD design passes)

Built to the UI GDD (docs/tygazen-ui-gdd.md on the hub) and Joe's rulings of 2026-12-08; replaces the first 0.25.2 cut
(3ae521d), which was held against that document. Second design pass to the GDD's 7b (composition, Joe's review of the
first capture set, 2026-12-09) and 7c (the 3D body on screen):

- **The card fits the step** (7b.1): 880 wide on a desktop; a grid step (SPAWN, MAKE IT YOURS, the flag grid) keeps the
  full 680 its scrolling grid needs, any other step is as tall as its content, min 480, max 680, centred (measured at
  1280x800: handle 563, claim 549, inbox 623, done 664, log in 480). Panels are as tall as their content and a grid as tall
  as its rows (it was stretched to the column, leaving large empty lavender panels). The skin tab is a grid of your face in
  each skin colour (it was a hint in an empty panel) and replaces the swatch row there.
- **Single-column steps** (7b.2): Log in, CHECK YOUR EMAIL, DONE and the Reveal are one centred column 560 wide, the
  player above, the actions under the form.
- **PICK YOUR HANDLE shows the board around you** (7b.3): up to two real rows above and two below your row (rank, face or
  the handle's initial, handle, flag, score), your row live as you type. Rows come from the new
  `TygaZenTheme.BoardNeighbours` hook (`BoardAround`, `BoardNeighbour`), which a title fills from its own board or the
  World League (the wizard has no key and the player no persona before the claim, so `ProgressClient.VersusAround` cannot
  serve it); with no hook or no rows, your row alone and the panel shrinks to fit. The wizard never invents a neighbour.
- **Actions under what they act on** (7b.4): under the handle form on HANDLE, under the work column on every other
  two-column step, under the form in a single column; secondary left, primary right, one row when both fit (equal halves,
  or in proportion to the labels when one is long), stacked with the primary last on a phone in portrait. The inline
  error sits directly under them; links and fine print under that.
- **One BACK** (7b.5): the corner BACK is gone, everywhere (portrait's top row too); the in-card BACK stays. Log in has
  an in-card BACK (with "New here? Join" as a link when opened on its own); SPAWN gets a "Not now" link beside "Already a
  player? Log in". Escape, the Android back button and a gamepad's cancel do what BACK does (`WizardScreen.SystemBack`; an
  open flag grid closes first), from the panel's KeyDown / NavigationCancel and, where the legacy input manager is on, the
  Escape key when nothing in the panel has focus.
- **The body fills the frame** (7c.1): the 3D preview's camera is fitted to the posed body (the web prototype's fit, then
  corrected by projecting the body through the camera): its height fills 90% of the frame, its widest width over the
  turntable's angles 89% (measured), centred, the eye lifted 4% of the height. It replaces the Godot SDK's fixed eye
  (0, 0.95, 4.2), which drew the body at about half the tile. Customise, Body, DONE and the end of the Reveal use it.
- **The Reveal turns a full 360 degrees as the body grows** (7c.2): `MorphReveal.YawAt` is one smoothstep-eased turn from
  T_YOU (0.8 s) to T_WAVE (3.2 s), face-on as it waves; it replaces the 35-degree swing to three-quarter and back
  (`SwingDeg` is now `TurnDeg = 360`). Reduced motion: no turn, straight to the wave.
- Fixed: a wizard closed mid-Reveal threw a NullReferenceException every frame until the rig was gone (the morph's Update
  ran against the disposed body); `BodyPreview.Dispose` now stops the morph first.
- Copy: DONE's "Change your look any time from the lobby." (the separate fine print under PLAY is gone).

- **Desktop card 880x680** (Joe's ruling 1; was 620x640): landscape columns 40% (the player) / 60% (the work area) with a
  24 gap, 24 padding. **Three flag columns** at 1280x800 and 1920x1080 with whole country names; a two-word name wraps at
  its space onto a second line the cell reserves. A tablet's portrait card is at most 640x960, centred. A phone on its side
  gets a card that fills the width between the gutters, pills across its foot, the colours under the player.
- **One type scale** (UI GDD section 3): `TypeRole` Title / Heading / Body / Caption / Button, `TygaZenTheme.RoleSize(role,
  tier)` = 22/17/14/14/16 phone, 28/22/18/18/20 tablet, 30/24/20/20/22 desktop (a theme that raises its floor scales its
  tier by the same ratio). Every wizard text goes through one helper that picks the role and applies the floor; line height
  1.3 body, 1.15 headings (`TygaZenTheme.LineHeight`, laid out by TextCore's line-height). No other sizes remain.
- **Panel units are points on a device**: on a phone or tablet build with a dpi, one panel unit is one point (px x 160 /
  dpi) in either orientation. A phone held sideways was scaled to an 800-unit-tall panel, so "14 pt" drew at under 7 points.
  Desktop keeps the 1280x800 (landscape) and 390x844 (portrait) references.
- **4-pt grid**: every margin, gap and padding is 4, 8, 12, 16, 24 or 32.
- **Pills** (UI GDD section 5): the label is one line at the Button size, never shrunk or wrapped for the SDK's own copy
  (a title's longer `Words` shrink to the floor, never wrap); copy shortened where it could not fit: USE A DIFFERENT EMAIL
  -> **USE ANOTHER EMAIL**. A drop shadow of `ShadowOffset`; **pressed**: the face 12% darker and the shadow down to 1, in
  80 ms, eased; **disabled**: 45% opacity, no gloss, no shadow (RESEND in its cooldown; THAT'S ME while the handle cannot
  pass looks disabled but still answers with the reason). Candy gloss (`theme.Gloss`): one soft highlight in the top 35% above the cap line
  (the bottom-right streak is gone); the label's outline is replaced by a soft drop, which read hollow. Side by side in
  portrait when both labels fit, else stacked with the primary last.
- **CLAIM preview** back to its designed 0.46 of the column (UI GDD 7.3).
- **Hit areas** of 44x44 points or more on a phone (Q6): pills, BACK, tabs and chips 44 tall, swatches a 44 target around a
  32 chip, the log-in link a 44-tall button, fields 48 tall. The human-check answers are selection chips, not pills.
- **Contrast** (Q4), computed in the tests for the default theme and its gloss style. Default colours
  changed where they failed: `Heading` E30F2E -> **D10D2B** (4.29 -> 4.93:1 on the grey panel), `Muted` 8A8A8A ->
  **666666** (3.08 -> 5.13:1), `FieldError` FF5A5A -> **C62828** (3.06 -> 5.62:1 on the card). The inline error now uses
  `FieldError` (it was a hard-coded salmon) and sits under the action that failed (beside the pills on a desktop).
  Theme assets keep their own saved colours.
- **Reduced motion** (Q8): `TygaZenTheme.ReducedMotion` (default off; Unity has no OS read, so the title sets it) and
  `WizardScreen.ReducedMotion`: no field shake, instant pill presses, the 3D Reveal jumps to the wave, the body preview does
  not turn by itself. The refusal shake is now 240 ms eased (was 350).
- **A press survives a rebuild** (BUG-2026-1208-0708, the web's BUG-2026-1208-0699): a Rebuild that landed while a button
  was held (the rig finishing on the Body step, Inbox's one-second tick, a resize, a second finger) cleared the button and
  its click was lost. While a pointer is down in the panel a Rebuild waits and runs once on release.
- Content that a small phone cannot hold scrolls (never clips); a desktop or tablet holds every step without scrolling.
- Tests: `WizardLegibilityTests` (23 PlayMode, was 9): every 2D step and the Log in step on the GDD's six matrix sizes in
  both themes (role per text and its size, floor, no word broken, no pill wider than its label box, nothing out of the card
  or under the pills, 44x44 targets on a phone, no scrolling on desktop/tablet, at least one whole grid row); the 880 card,
  40/60 columns and three flag columns at 1280x800 and 1920x1080; the CLAIM preview size; contrast in both themes and the
  WCAG math; pressed and disabled pills through a real pointer press; the gloss band; line heights measured; reduced motion;
  the tablet card; a phone on its side in points; the role table; the 4-pt grid. `WizardBodyScreenTests` adds the
  press-held-through-a-rebuild case. `WizardScreen.DeviceOverride` (internal) stands a matrix size in for a 160 dpi device.
  Capture lane: the six matrix sizes, `<step>-<state>.png` names, the pressed and disabled pills, the handle, claim and
  log-in errors, and the Log in step.
- Tests, second pass: `WizardCompositionTests` (17 PlayMode): the composition checks (card fits, 480-680, centred; no
  panel under 70% filled and the desktop work column at least 70% filled; single-column steps have no second column; the
  actions below every input of their column, primary right or last, stacked on a phone; one BACK, in the card; nothing
  interactive outside the card) on every 2D step on the six matrix sizes; the card heights at 1280x800 and 1920x1080; the
  560 column; the board around you (5 rows in order, your row alone with no hook, rows near the top and rows with no
  handle dropped); Escape; the human check with a question on CLAIM and Log in at 1280x800 and 390x844; the Body step's
  layout at 1280x800 and 390x844 and its fitted camera (height 88-92%) at 1280x800, 390x844 and 820x1180; the Reveal as one
  centred column. `MorphRevealTests` adds the turn (one eased monotonic full turn, 0 at T_YOU, 360 at T_WAVE). The first
  pass's invented purple / lime / berry "candy" palette is gone from the tests and the capture lane: the gloss tests run on
  `GlossTheme()` (the default colours with the gloss style). The capture lane draws the default theme, or a title's real
  theme from `TYGAZEN_CAPTURE_THEME_JSON`; it stubs the board around you and a human-check question (lane only) and adds
  MAKE IT YOURS in 3D, the Body step (default and picked), the Reveal at 0.4, 1.0, 1.6, 1.9, 2.2, 2.8 and 3.4 s, and DONE
  in 3D. EditMode 156/156; PlayMode 114 passed, 7 skipped (the opt-in live and capture lanes), 0 failed.

Third design pass, to the GDD's 7d (the 3D body gets the space; Joe, 2026-12-09), keeping everything above:

- **Body step** (7d.1): the turning body's tile is the player's column from under the title to the actions' foot; on a
  desktop card that column is 55% of the card on this step (a body with its arms out is about as wide as it is tall, so
  40% would cap it near 47%), the swatches keep the work column with the actions pinned level with the tile's foot, and
  "Your face, in 3D. Drag to turn. Pick the rest." sits in the tile's own foot. A tablet in portrait draws the body the
  card's width, square, with each pick on one line (label column + swatches); a phone in portrait gives it 240 (was 190).
  Measured: the body is **0.637** of the card's inner height at 1280x800, **0.638** at 1920x1080, **0.604** at 820x1180
  (0.861 at 844x390; 0.284 at 390x844, no target there).
- **The Reveal** (7d.2): the body is the screen. No title; the morph fills the card above one caption line (your handle,
  "This is you, in 3D.") with SKIP at its end; the explainer moves to DONE. Measured once the camera has pulled back
  (2.05 to 3.05 s): **0.79-0.84** of the card's inner height at 1280x800 and 1920x1080, **0.80-0.85** at 820x1180,
  **0.75-0.80** at 390x844, **0.84-0.89** at 844x390.
- **DONE in 3D** (7d.3): the card grows to its 680; the body takes what the handle, the explainer ("Your face, now in 3D.
  It goes with you to every Tygazen game. Change your look any time from the lobby."), your board row and PLAY leave.
  Measured: **0.496-0.497** at 1280x800 and 1920x1080, **0.630** at 820x1180, **0.515** at 390x844, **0.859** at 844x390.
- **A phone on its side** (7d.4) has its own layout on every step: two columns, the player (2D or 3D) the card's full
  height on the left; the title, the step's content and the actions on the right. Only the content scrolls, inside that
  column (a grid step's grid is its scroller), with a soft fade in the card's colour over its fold while there is more;
  the actions are pinned at the column's foot; no step scrolls as a whole card. CLAIM's terms are pinned under SEND (never
  scrolled out of sight before the send); two pills share the row where they really fit (USE ANOTHER EMAIL + RESEND).
- The preview's texture now has its tile's shape and pixels (long side at most 1536): pass 2 drew 512x512 into a square
  inside the tile. A resize refits the camera from the idle pose the last fit measured (never the wave). The fit's target
  is 91% of the limiting side (was 90%; 7c.1 asks 88-92%), and the Reveal's opening face fills 80% of the tile's SHORTER
  side.
- MAKE IT YOURS in portrait: the player grows into what a short grid leaves (it was 96 points over an empty lower third).
- Joe's review of pass 3 (signed off with two nits; he kept the 55% Body column and the tablet's dropped QR line):
  - A swatch row that wraps is balanced, never an orphan: desktop Body SHOES was 7 + 2, now 5 + 4 (the same rule for
    every swatch row, e.g. a colour row under the player on a phone on its side).
  - On a phone on its side the fold is snapped to whole controls: the first field, label, pill, swatch or chip the
    column's foot would cut is covered in the card's colour from its top down, a field label goes with the control it
    heads, and the soft fade lies only in the gap above, never across a control (it had cut through CLAIM's date-of-birth
    fields and Body's TRIM label). MAKE IT YOURS takes a fifth column on a phone 360 points tall on its side so one whole
    row still fits.
  - Tests: `WizardSpaceTests` + 3 (balanced swatch rows at 1280x800 and 1920x1080; the phone-landscape walk at 740x360 too)
    and, on every phone-landscape step at the top, half way and at the end of its scroll, no control or label crossing the
    fold or its fade and no label left alone over it. EditMode 156/156; PlayMode 134 passed, 7 skipped, 0 failed.
- Joe's review of 3b (the fold hid CLAIM's date of birth with no cue): on a phone on its side **every required input is
  on screen without scrolling** (844x390 and 740x360); the fold is for the optional and long content only.
  - CLAIM: the handle rides on the title's line; EMAIL (52%) and DATE OF BIRTH (48%) share one row, the first under the
    title, with the human check right after; the terms sit at the foot of the player's column, level with SEND (at
    740x360 they no longer fit pinned under the actions with every required input above them).
  - Log in: the email heads the work column; the human check sits under the welcome in the left column with "New here?
    Join"; the lead and the reassurance follow the email.
  - The human check's answers balance when they wrap (3 + 3, never 5 + 1); a field label sits 8 under its neighbour on a
    phone on its side; date fields and chips keep their 44-point width; a panel the fold would show only the top of goes
    under it whole; the left column's own scroller (MAKE IT YOURS) snaps its fold the same way.
  - Tests: every phone-landscape step at both sizes asserts each text field, the country field and each human-check
    answer whole on the card, unscrolled and above the fold, and the answers never wrap unevenly. EditMode 156/156;
    PlayMode 134 passed, 7 skipped, 0 failed.
- Tests, third pass: `WizardSpaceTests` (17 PlayMode): the body's measured share of the card's inner height (the posed
  body projected through the preview camera x the height the texture is drawn at / the card's content height) on Body
  (>= 60% at 1280x800, 1920x1080, 820x1180, 844x390; logged at 390x844), every Reveal frame after the camera's pull
  (>= 70% at all five sizes), DONE in 3D (>= 45% at all five sizes); the texture has the tile's shape; a phone on its side
  on every step (2D, Log in, the human check, Body, MAKE IT YOURS in 3D, DONE in 3D): two full-height columns, no
  whole-card scroll, the actions in the work column's pinned foot and fully on the card, the title in the work column, the
  player the column's full height, no text (clipped to its scroller) in the actions' row, the fade shown exactly when
  there is more, and scrolled to its end the last line clears the actions. `WizardCompositionTests`: the fitted camera is
  checked on the limiting side; a phone on its side is not a single-column step. EditMode 156/156; PlayMode 131 passed,
  7 skipped, 0 failed.

### Founders

- New: **`TygaZen.Founders`**, so a title can run a founders edition (FEAT-2026-1208-0105, on the hub's
  FEAT-2026-1208-0067). Early-supporter status is the hub's fact, read off the member's confirmed wishlist rows and
  served in their standing (`GET /api/v1/players/<personaKey>/standing`); a title shows it and never grants its own.
  `founder` = a confirmed wishlist signup on a title before its launch; `recruiter` = a founder who brought 3 or more
  people. Same names as web @tygaria/tygazen 0.26.0; the Godot port follows the same contract.
  - `TygaZen.Founders.Of(personaKey, Action<EarlySupporter> done, gameKey = null)`: the `EarlySupporter`
    (`tier`, `since`, `titles`) for a founder or recruiter; `null` for anyone else and for a player the hub does not
    know (404, also how a malformed personaKey answers); on any other failure an `EarlySupporter` with `error` set
    (`Failed` true, `IsFounder` false).
  - `TygaZen.Founders.IsFounder(personaKey, Action<bool> done, gameKey = null)`: true for tier founder or recruiter,
    false for anyone else and for any failed read.
  - `TygaZen.Founders.Standing(personaKey, Action<PlayerStanding> done, gameKey = null)`: the whole block (`handle,
    createdAt, emailVerified, ageConfirmed, banned, careExcluded, country`, and `EarlySupporter` / `HasEarlySupporter`),
    `null` for a 404, or a `PlayerStanding` with `error` set.
  - Each returns the `Coroutine`, so it can be yielded. Underneath is `TygaZen.Founders.FoundersClient` (assembly
    `TygaZen.Extensions`, Care's shape): `Read(personaKey, gameKey, Action<bool, StandingRead>)` for the raw response,
    and `Of` / `IsFounder` / `Standing` as above.
- Same door as Care: reads through `GameCenterConfig.careProxyUrl` (the client appends `/<personaKey>/standing`), or a
  `gameKey` from editor/server code (`Authorization: Bearer`, to `<gameCenterUrl>/api/v1/players/<personaKey>/standing`).
  Your care proxy must forward the `/standing` path too. Unconfigured reads answer `founders-not-configured` without a
  request. No cache: the hub answers standing `no-store`.
- JsonUtility reads `"earlySupporter": null` (or no field) as an empty object; `PlayerStanding.EarlySupporter` and
  `HasEarlySupporter` turn that into null/false. Read those, never the raw field.
- `TygaZen.Wizard` (the facade's assembly) now references `TygaZen.Extensions`.
- Tests: EditMode `FoundersTests` (founder, recruiter, null, missing field, unknown tier, 404 / 500 / malformed,
  unconfigured refuses before any request); PlayMode `FoundersRequestTests` against an in-process stand-in hub (proxy
  path with the player token and `X-TygaZen-Title`, gameKey path, 404, 500, and the facade after `Init`).

## 0.25.1 — 2026-12-08 (GameKlipz consent text)

- The clips consent card (`TygaZen.Wizard.ConsentCard.Body`) now reads, word for word: "This game clips your best
  moments and posts them to GameKlipz under your name. Anyone can watch and share them, and your clips can earn you
  achievements. Turn it off any time in Settings." GameKlipz's 8 Dec text; the same words as web
  @tygaria/tygazen 0.25.0 and Godot v0.26.1. A PlayMode test pins the exact string. Nothing else changes.

## 0.25.0 — 2026-12-08 (the morph, and a member's own body)

- Wizard: the REVEAL is now the morph (FEAT-2026-1208-0040), ported from the Godot SDK's `morph_reveal.gd` on the
  same clock: your flat 16x16 face on the head's front plane (0-0.8 s); a hard swap to the face's own cells as cubes;
  every body cell flies from the face plane to its cell, top rows first, with a pop toward the camera while the body
  turns to a three-quarter (0.8-3.0 s; the head's deeper cells fly behind the face, never over its eyes); the rigged
  body swaps in on exactly those cells (3.15 s), turns back and waves (3.2 s), then idles. The camera starts where the
  2D face was and eases back to the full body. DONE follows by itself. Skip (or BACK) ends it at once on the shown
  body. A log in or a code sign-in still never sees it. The cubes are one mesh drawn with the rig's own material
  (nothing global, no extra shader). `WizardScreen.ReducedMotion` jumps straight to the wave.
- Wizard: drag the 3D preview sideways to turn your Tygazen (mouse or finger); the slow spin rests 2 s after a drag
  (the Godot editor's drag to turn). The pop-in Reveal and `TygaZenTurntable.Pop` are gone.
- New: `TygaZen.Avatar.MemberBody(handle, done)`: ANOTHER member's own body, the one the game center baked for them
  (the Godot SDK's `member_body.gd`). Reads their avatar through your `avatarProxyUrl` (as `Get` does), then loads
  `avatar.body3d`: the canonical no-Draco GLB, its sha256 checked against `contentHash`, kept on the device by that hash
  (`persistentDataPath/tygazen/bodies`, a tampered file is never opened), loaded on the Tygazen rig looping `Idle`.
  done(root, null), or done(null, reason) with Godot's reasons: `no body3d`, `not a GLB`, `sha256 does not match
  contentHash`, `Draco GLB: ...` (refused before loading), `download failed (...)`. `MemberBody(body3d, done)` takes a
  body3d your own server already read (no Init needed).
- New: `GameCenterClient.AvatarBlock.body3d` (`Body3D`: url, contentHash, generatorVersion, bytes), lifted off the
  avatar read; null when the hub has no body for that member.
- New: `TygaZen.Avatar.RecipeOf(cfg)` / `ConfigOf(recipe)` (the Godot SDK's `recipe_of` / `config_of`): a face config
  as the builder's pinned `FaceRecipe` and back.
- Build: verify.py checks `MorphReveal`'s `Update` and `OnDestroy` keep their names, `MorphReveal` is renamed, and the
  public `Body3D` fields survive.

## 0.24.0 — 2026-12-08 (the 3D voxel body)

- New: `TygaZen.Avatar.Body(cfg, kind, picks, done)` (and `BodyRoutine` for your own coroutine): a Tygazen's 3D body
  built from their face, on the shared Tygazen rig (23 joints, 19 clips) and looping `Idle`. done gets a new GameObject
  with a `TygaZenBody` on it (`Play("Wave")`, `CitizenId`), or null for a kind with no 3D body. No Init, no network.
- New: `BodyKinds` (`face2d` = 2D, `voxel` = 3D; SDK-local ids, never on the wire) and `BodyPicks` (pants, shoe, sole,
  accent as `#rrggbb`, empty = the seed's own; `idTag` "qr" | "pixel"). `Choose("shoe", ...)` clears the sole, so the
  sole follows the shoe (the shoe in CIE Lab at L* x 0.65, floor 18.5).
- The builder is blender's `buildWith` (= morph.tygazen.com's body baker) ported line for line, so the body a title
  shows is the body the member gets: 48/48 bodies from blender's `export_voxel_golden.mjs` match by canonical sha256,
  207/207 faces match `grid.mjs`, and the citizen QR (a port of uqr, MIT) matches all 48.
- New dependency: `com.unity.cloud.gltfast` 6.18.0 (and `com.unity.modules.animation`). The rig GLB ships as
  `Runtime/Avatar/Resources/TygaZenBody/rig_5a9c0e799fa2abb3.bytes` and loads at runtime with legacy clips, so it
  plays in a player build.
- Body(): pass the Game Center's QR rows (`qrRows`) whenever you have them; they are used as they are. Without them the
  SDK encodes the citizen id itself (bit-identical on every golden citizen): the fallback, not the source of truth.
- New: `TygaZen.Avatar.MyBody(done)` and `MyBodyKind`: the signed-in member's body as the wizard kept it on this device.
- Wizard: a 2D|3D chip on MAKE IT YOURS. 3D adds the BODY step (`WizardStep.Body = 10`) after it: the live body on a
  turntable in the card (its own camera into a RenderTexture, short-range lights far below the game's world, nothing
  global touched), Trousers / Shoes / Trim swatch rows and Back ID: QR code | Pixel tag, re-dressed on every pick.
  A new 3D Tygazen sees the REVEAL (`WizardStep.Reveal = 11`) after the link is opened: the body pops in, waves, then
  idles (skippable; a log in or a code sign-in never sees it). The original's cube-flight morph is not ported yet.
- `WizardController`: `BodyKind`, `Is3D`, `SetBodyKind` (unknown ids ignored), `BodyPicks`, `ChooseBody` (a new shoe
  clears the sole), `BodyNext`, `RevealDone`, `RestoreLook`, `Claimed(viaCode)`. `CustomiseNext` goes to Body in 3D.
- The look (kind + picks) is kept on the device (`tygazen.look`, public `BodyLook`) until the game center stores looks
  (FEAT-2026-1126-0098). Edit visits in 3D go Customise -> Body -> Save.
- Build: the obfuscated build references glTFast (set `UNITY_SCRIPT_ASSEMBLIES` to a project's Library/ScriptAssemblies
  that has it); obfuscate.sh writes its obfuscar config per checkout; verify.py checks the turntable's `Update`, the
  body's `OnDestroy`, the public `BodyPicks`/`BodyLook` fields, and that the voxel builder is renamed.

## 0.23.0 — 2026-12-08 (lobby sign-in card)

- New: `TygaZen.Signup.Resend(done)` resends the pending link (join or log in) without opening the wizard, under the
  same poll. If the hub wants the human check for that send, `resp.HasCheck` is set: open `Signup.Resume` to answer it.
- New: `TygaZen.Signup.CancelPending()` drops the pending link ("use a different email"); `Pending` is false after it.
- New: `TygaZen.Session.LastPlayer` (handle + personaKey of the member who last signed in on this device, kept after
  `SignOut`; null when nobody ever has) and `Session.ForgetLastPlayer()`. Tells "signed out here" from "never signed in".

## 0.22.0 — 2026-12-08 (clan wars: rivals online)

- New: `ClanWarRow.online` (that clan's members in the game right now) and `ClanWarState.onlineKnown`. online is real
  only when onlineKnown is true; when the hub cannot read presence it is false and every row reads 0, so show no number.
- New: `ClanWarState.RivalsOnline(myClanId)`: online summed over the bracket rows that are not yours, or -1 when not
  known (no open war, onlineKnown false, or an older hub). For a SKIRMISH card. Needs hub 1.0.430; a player counts only
  while their game has presence started.

## 0.21.0 — 2026-12-07 (clan wars: your part, and the win cap)

- New: `ProgressClient.ClanWar(clanId, personaKey, gameKey, done)`. While a war weekend is open, `ClanWarState.HasMine` /
  `Mine` carry that player's part: `HasBestRun` / `BestRun` (score, at: their best war-board run in the weekend),
  `skirmishWins` (counted only), `skirmishPoints`, `skirmishWinsLeft`. Mine is absent between weekends, when the clan is
  not in this weekend's war, or when the player is not in the clan. Needs hub 1.0.426.
- New: `ClanWarState.skirmishCap` (counted wins per member per war; 0 = no cap). `ClanWarSkirmishResult.reason` can be
  `win_cap`, with `cap`.

## 0.20.0 — 2026-12-07 (log in from the wizard)

- Fixed (BUG-2026-1207-0028): "Already a player? Log in" on SPAWN closed the wizard as a cancel, so a returning Tygazen
  could not sign in on any Unity title. It now opens a Log in step (email and the human check) that calls
  `/auth/join/login`, shows CHECK YOUR EMAIL with Resend and "Use a different email", polls, and hands the member to
  `onDone` as soon as the link is opened (no DONE screen, and the dealt face is not saved as theirs).
- New: `TygaZen.Signup.ShowLogin(onDone)` opens straight at Log in (BACK closes, "New here? Join" goes to the sign-up),
  for a lobby with two doors.
- New: `TygaZen.Signup.Pending`, `PendingSentTo` and `Resume(onDone)`. A link that went out (join or log in) is kept on
  the device until it is opened or its 15 minutes run out, across a closed wizard and an app restart; Resume reopens
  CHECK YOUR EMAIL and keeps polling.
- New: `TygaZen.Events.SignedOut` (the member who was signed out). The session itself does not expire: it lasts until
  `Session.SignOut`, an uninstall or cleared PlayerPrefs. `SignOut` also drops a pending link.
- Fixed: `Session.IsGuest` was true for a member signed in through the wizard, whose session carries personaKey and
  handle but no id. personaKey now counts.

## 0.19.0 — 2026-12-07 (clan wars)

- New: `ProgressClient.ClanWar(clanId, gameKey, done)`, `ClanWars(clanId, limit, gameKey, done)` and, server only,
  `ClanWarSkirmish(matchId, winnerPersonaKey, loserPersonaKey, gameKey, done)`. Clan wars are built once in the game
  center and switched on per title in its spec: war weekends, brackets of clans by league, a war score from the
  members' best runs on the title's war board plus skirmish points, and a close that promotes and relegates.
  Read `ClanWarState.HasBracket` and `HasLastResult` / `LastResult` (JsonUtility turns a null into an empty object).
  Types: `ClanWarState`, `ClanWarHistory`, `ClanWarSkirmishResult`, `ClanWarRow`, `ClanWarResult`, `WarLeague`.
  Needs hub 1.0.422. A title with no wars answers http 404.

## 0.18.10 — 2026-12-06 (a wizard save keeps the face's patch)

- `WizardController.HubPixelJson` now sends the face's `patch` (painted and cleared cells) back with a save. A save
  replaces the whole saved face, so before this a member who edited their face in a Unity title lost their painted
  cells (joewee's eyes). Hex cells go as `#rrggbb`; `skin` and `clear` as written. No patch, no `patch` key.

## 0.18.9 — 2026-12-06 (clan asks and invites carry a handle)

- `ClanRequestRow.handle` and `ClanInviteRow.fromHandle`: the asker's and the sender's handle, so a join request or an
  invitation shows their Tygazen face through `TZ.Avatar.Get` (FEAT-2026-1206-0015). Null when no member is behind the
  key. Needs hub 1.0.419.

## 0.18.8 — 2026-12-05 (Tygazens are human accounts)

- `RosterPage.labelling` and `BoardPage.labelling` are marked obsolete and are always null from hub 1.0.418: the
  hub no longer sends a labelling line. Every Tygazen is a human account, with an AINPCEngine persona that can be set
  up as their alter ego; nothing marks a Tygazen as AI. Existing code still compiles, with a warning.

## 0.18.7 — 2026-12-05 (PlayerBoard: no run reads as no entry)

- Fixed: `PlayerBoardPlace` for a player with no run in the window. The game center answers `entry: null`, and
  Unity's JSON reader turns that into an empty entry with rank 0, so `place.entry == null` was never true and a
  "you" row could show rank 0. Read it through the new `place.HasEntry` / `place.Entry` (null when there is no
  run), the same pattern as `NationPage.HasMe` / `Me`.

## 0.18.6 — 2026-12-05 (saved faces draw as saved)

- Fixed: `TZ.Avatar.Get` drew a different face from the member's saved one when it rendered locally (BUG-2026-1205-0011).
  The hub names colours `hairColor`, `clothingColor` and so on; the SDK only read `hair`, `clothing`, so every saved
  colour was skipped and the seed chose its own (joewee drew with green hair and a blue top). Both names are read now.
- Fixed: a saved face's `patch` (single pixels painted over the face, such as joewee's eyes) is drawn, cell for cell
  as the hub draws it: `skin` matches the cheek beside it, `clear` is transparent, a hex is that colour.
- Fixed: the sign-up wizard now sends colours under the hub's names. The hub dropped the short names without an
  error, so colours picked in the wizard were not saved.
- New test `HubFaceParityTests`: joewee's saved face from the hub must equal the hub's own PNG on every cell.

## 0.18.5 — 2026-12-05 (a player's place on one board)

- New: `ProgressClient.PlayerBoard(personaKey, boardKey, BoardQuery, done)` answers one Tygazen's place on one board
  and window (`PlayerBoardPlace`: `of`, and `entry` with rank, score, ts, submits, or null when they have no run in
  the window). It is the "you" row under a top-100 page, in the same order the page ranks. Needs hub 1.0.415.
- `BoardPage` now carries `rank` (per-run, best-per-player or total-per-player) and, on a weekly window, `resetsAt`.
  Boards can declare a `week` window (resets Monday 00:00 UTC); `BoardQuery.window` takes whatever the title declares.

## 0.18.4 — 2026-12-05 (the sign-up wizard on phones)

- **Fixed: on phones the sign-up card ran to the screen edge and BACK was jammed against the card** (Joe, via Cropsicles).
  Portrait now keeps the card inside `Screen.safeArea` (notch, home bar) plus a 16-unit side gutter, and BACK has its
  own top row, clear of the card, with the title and card starting below it. Landscape keeps BACK inside the safe area.
  The layout rebuilds when the safe area changes (rotation).
- **Fixed: the face grids sat to the left with an empty strip on the right** at most sizes. The grid cells were sized
  from a fixed 374-wide phone column instead of the pane's real width; they are now sized from the laid-out panel and
  the rows are centred in their pane at every size.
- **`avatarFrame` is now the preview's shell only** (FEAT-2026-1205-0002): each game's own ring or frame around the big
  avatar preview, top left (`texture`, `innerWindow` = the face window, 9-slice `border` if any). Grid cells are always
  the plain pixel face. A game that sets no frame gets the plain face. No API change.
- The name is **Tygazen** wherever a person reads it: console messages start `[Tygazen]`, and the menus are
  Create > Tygazen > Game Center Config / Theme (assets you already made are unaffected). Code names (`TygaZen.Init`,
  the `TygaZen.*` namespaces) are unchanged, so nothing in your code changes.
- Checked in the capture lane at 390x844 and 360x640 (with an iPhone-shaped notch and home bar), 820x1180 and
  1920x1080, every screen (spawn, every customise tab, handle, country, claim, inbox, done); EditMode 93/93, PlayMode
  66 passed 0 failed.

## 0.18.3 — 2026-12-05 (WebGL clips in Firefox)

- **Fixed: a WebGL build in Firefox kept no clips.** Firefox records WebM, and asked for `vp8,opus` over a canvas
  with no sound (every game until the player's first tap) it records nothing, no data and no error: the save never
  finished. Asked for `vp8` over one WITH sound it refuses to start. The WebGL recorder now picks the WebM format to
  match the tracks: picture only while there is no sound, picture and sound once there is. MP4 (Chrome, Edge,
  Safari) is unchanged.
- **Fixed: in Firefox, the sound arriving on the first tap errored the recorders already running** ("add a track to
  the recorded MediaStream during the recording"). Each recorder now records its own copy of the tracks there are
  when it starts.
- Measured with TygaZenClipRecorder.jslib driven as WebGLClipEncoder.cs does (Start, Hold, Save, Job), real browsers
  on macOS: Firefox 161 silent 78,536 bytes, sound joining on a tap 202,137 bytes (0.18.2: no file; with sound, the
  recorder error); Edge 158 366,115 / 372,721 (H.264 / H.264+AAC); Chrome 381,771 / 372,419; WebKit (Safari 26 engine)
  silent 364,517 MP4. Not measured: Safari WITH sound (headless WebKit leaves the AudioContext interrupted).
  No API change; no C# change.

## 0.18.2 — 2026-12-03 (footage kept while the game's backend is down)

- **Fixed: a clip's footage was dropped when the game's backend answered 5xx** on the footage routes
  (cropsicles staging: "upload ticket refused (503): gamecenter_unavailable. The event is sent without it.").
  Now a 5xx (other than 501), 408, 429 or no answer at all, on the upload ticket, the storage upload or the
  register, keeps the recording and its event and offers them again every 30 s, as 401/403/404/405/501 already
  did; said once per run. Tests: FootageIsKept_WhileTheBackendIsDown_AndTheEventCarriesItOnceItIsBack,
  BusyCodes_KeepTheRecording_BadRequestsDoNot. No API change.

## 0.18.1 — 2026-12-03 (WebGL: clips before the player's first tap)

- **Fixed: a WebGL clip taken before the player's first tap or click was a single frame.** Until then the browser
  keeps the game's audio suspended, and Chrome does not start an MP4 recording whose sound track is silent that way.
  The recorder now records the picture only while the sound is suspended, and adds the sound (restarting its idle
  recorders) the moment it runs. Measured in real Chrome on macOS with no click: 10.3 s, 310 pictures, where 0.18.0
  kept one. Headless Chrome, where audio is always allowed, could not show it.

## 0.18.0 — 2026-12-03 (GameKlipz consent)

GameKlipz policy (with Joe's OK): opt-in, asked once per game BEFORE any recording; members only; off stops
recording at once. Needs game center 1.0.410 or later.

- **Changed: nothing is recorded until the player says yes.** `TygaZen.Clips.Consent` is `Unknown` on a fresh
  install, and recording runs only with `clipsRecord` on, a yes, and a signed-in Tygazen (a guest is never
  recorded). Moments still go as events without footage.
- **New: `TygaZen.Clips.AskConsent(done)`** shows the GameKlipz card (their words and brand) once per game.
  Already answered: no card, `done(answer)` at once. Call it at a fitting moment, e.g. after sign-in.
- **`TygaZen.Clips.SetRecording(bool)` is the same answer** (your settings switch). Every answer is reported to the
  game center through your backend: forward `POST /api/gc/clips/consent` to `POST /api/v1/clips/consent` with
  your clips:ingest key, like the other clips routes. The game center publishes a clip only with that yes.

## 0.17.0 — 2026-12-03 (the player's recording switch)

- **New: `TygaZen.Clips.SetRecording(bool)`**, `TygaZen.Clips.RecordingAllowed` and `TygaZen.Clips.Recording`. A game
  can now give the player an opt-out from its settings screen: off stops the recorder at once (no picture or sound is
  kept, no footage is sent), on starts it again. The choice is kept across runs and `Init` honours it. With recording
  off a moment still goes as an event, without footage. Same calls in the web and Godot SDKs.

## 0.16.2 — 2026-12-03 (the player token on every proxy call; slow devices keep the moment)

- **New: `TygaZen.SetPlayerToken(Func<string>)`**, to set or replace the game's own player token after `Init`, for
  example once sign-in lands. The callback (also `TygaZen.Init(config, theme, playerToken)`) is asked on every
  request and sent as `Authorization: Bearer` to `clipsProxyUrl` AND, new, to `progressProxyUrl` and the other proxy
  bases. Your backend decides who the player is; a game key never goes in the build.
- **Fixed: clips are kept when your backend refuses the player token** (401/403), as for 404/405: events stay
  queued in order and footage stays on the device, sent once the backend accepts. A token that lands a second after
  boot no longer loses the first moments.
- **Fixed: on a slow device the clip keeps the moment.** Footage is saved once the first picture at or past the
  window's end is in the recording, or 10 s after the window's end, instead of after a fixed delay. Same rule in the
  Godot and web SDKs.

## 0.16.1 — 2026-12-03 (packaging only)

- The platform files that ship as source (the Apple and WebGL recorder imports, the iOS recorder and the browser
  recorder library) now ship without comments. No behaviour change: the code is identical to 0.16.0.

## 0.16.0 — 2026-12-03 (clips kept until your backend forwards; WebGL recorder)

- **Fixed: clips are no longer lost while your backend does not forward the clips routes yet** (BUG-2026-1203-0013).
  A 404 or 405 from `clipsProxyUrl` on `/api/gc/clips/events` used to count as a bad batch and drop it. It now keeps
  the events, in order, and sends them once the backend forwards. Footage the same: a recording whose upload routes
  answer 404/405 stays on the device and its event waits for it, offered again every 30 s (at most 20 recordings
  waiting at once; past that a clip goes without footage). Said once per run. Kept footage does not survive the app
  quitting; kept events do (they go on the next run, without footage).
- **Fixed: `clips batch REJECTED` is logged once per run per status code**, not every batch (BUG-2026-1203-0014).
  `clipsVerboseLogging` still logs every one.
- **New: WebGL recorder** (FEAT-2026-1201-0048). In a WebGL build `ClipMoment` keeps the Unity canvas and the game's
  sound in the browser (MediaRecorder, no camera, microphone or screen prompt) and sends it like the native
  recorders, with `trim_start` on the event when the recording starts early. Measured in Chrome (macOS): H.264 + AAC,
  the clip accepted end to end. Safari and Firefox not run yet.

## 0.15.0 — 2026-12-02 (the standard clip)

- **New: `TygaZen.Clips.ClipMoment(name, meta)`** without a window records the standard clip: 5.0 s long, the
  moment at second 3.0 (3 s before the call, 2 s after, ending on the payoff). One shape for every moment and every
  game, as GameKlipz takes them. `ClipsRuntime.StandardStart` (-3) and `StandardDuration` (5) name it.
  `ClipMoment(name, start, duration, meta)` is unchanged for a title that needs its own window.

## 0.14.0 — 2026-12-01 (neighbours; notes, pending and the list filters)

Needs game center 1.0.404 or later (QA and prod since 1 Dec). Same calls as the JS SDK 0.15.0.

- **New: neighbours** (FEAT-2026-1129-0136). A per-title relation that is not a follow: made and ended only by your
  title, no notification, no ladder XP, friendships untouched. `GraphClient.MakeNeighbours`, `EndNeighbours`,
  `Neighbours` (a member's list), `NeighbourRelation` (is this pair neighbours, since when), `NeighbourChanges`
  (the make/end log for your title, by cursor). Writes need a key with `graph:write`, so call them from your server
  or your proxy.
- **New: `Pending`** (follow requests waiting) and **`Note`** (a member's private note and favourite on another member).
- **New: `GraphListOptions`** on `Friends`, `Followers`, `Following` and `Neighbours`: made here only, favourites,
  handle search, sort. Lists carry `total`; each member carries `madeHere` and `note`.

## 0.13.0 — 2026-11-29 (1 VS 1; the ranked scope; the handle on every row)

1 VS 1 needs game center 1.0.395 or later (QA today). Same names and local refusal words as the JS SDK 0.14.0.

**1 VS 1 is a server call**: your server sends the personaKey of the Tygazen it signed in, with a `gameKey` from
server code or through your own progress proxy. The rules (the first two starters are the rivals, judging always
on, forfeit and void past the deadline, Elo 1500 and K 32) are the game center's, not the client's.

### Added
- **1 VS 1 on `ProgressClient`**, under `/api/v1/progress/versus`: `VersusStart` (durationMs 10000 to 1800000),
  `VersusResult` (`win`, `loss` or `draw`, with optional `VersusScores`), `VersusSettle` (the moderator: outcome is
  the winner's personaKey, or `draw`), `VersusUndo` (the moderator: both ratings go back), `VersusLadder`,
  `VersusAround`, `VersusPlayer`, `VersusMatch`. Writes answer a `VersusWrite` (`matchId`, `deadline`, `graceMs`,
  `rivalStarted`, `state`, `replay`, `duplicate`, `match`, plus `httpStatus`, the game center's `error` word and
  `body`). Refused before sending: `matchId-invalid` (6 to 80 of A-Z a-z 0-9 _ . : -), `personaKey-required`,
  `durationMs-invalid`, `result-invalid`, `outcome-required`, `reason-too-long`. New types: `VersusScores`,
  `VersusWrite`, `VersusMatchRead`, `VersusMatchView` (`HasOutcome`), `VersusSide`, `VersusOutcome`, `VersusMove`,
  `VersusLadderPage` (`HasRank`: yourRank is null before a first match), `VersusRatingRow`, `VersusPlayerRecord`
  (`HasLastResult`), `VersusLastResult`.
- **`Suspend` takes scope `ranked`**: the Tygazen is held out of 1 VS 1 in this title. `ProgressClient.SuspendScopes`
  lists the four.
- **`handle` on `LeaderboardEntry`, `NationContributor`, `ClanMemberRow` and `PlayerProgress`**, as the game center
  sends it. Each row with a name has a `ShownName` property (the handle, else displayName), as do `SuspectRow`,
  `VersusRatingRow` and `VersusPlayerRecord`.

### Changed
- **`Audit` refuses an unknown act** with `act-invalid` and sends nothing. It knows `versus_settle` and `versus_undo`
  beside void, unvoid, suspend and lift (`ProgressClient.AuditActs`). An empty act still reads every act.

### Fixed
- The wizard's DONE row no longer draws the flag over "you" (it read "ou"). The handle takes the spare width and
  ends in an ellipsis; the flag and "you" keep their own width (BUG-2026-1128-0013).
- The DONE row's "#", handle and "you" are drawn in `TygaZenTheme.AccentInk` (white by default): they were dark ink on the
  row's darkened Accent and could not be read.

## 0.12.0 — 2026-11-28 (fair play; the wishlist; the name to draw for a row)

Void, undo and the voided list need game center 1.0.391 or later. Suspensions, the suspects read and the audit
read need the build after it (not on QA yet as of this release). The wishlist works on prod today.

**Fair play is a moderator's job, done from your SERVER**: with a `gameKey` from editor/server code, or through
your own progress proxy that decides who may moderate. Never forward these from a player build.

### Added
- **Fair play on `ProgressClient`** (same names and local refusal words as the JS SDK 0.13.0 and the Godot SDK
  0.16.0): `VoidScore` (exactly one of matchId / personaKey), `UnvoidScore` (exactly one of voidId / matchId /
  personaKey), `Voided`, `Suspend` (scope `scores`, `clans` or `all`; empty until = until lifted), `Lift`,
  `Suspensions`, `Suspects`, `Audit`. Writes answer a `FairPlayWrite` (`voidId`, `rows`, `alreadyVoided`,
  `created`, `lifted`, `suspension`, plus `httpStatus`, the game center's `error` word and `body`). Refused
  before sending: `matchId-or-personaKey-required`, `voidId-or-matchId-or-personaKey-required`,
  `voidId-invalid`, `reason-too-long`, `personaKey-required`, `scope-invalid`. New types: `FairPlayWrite`,
  `SuspensionRow`, `SuspensionList`, `VoidedRun`, `VoidedList`, `SuspectRow`, `SuspectList`, `AuditEntry`,
  `AuditBy`, `AuditPaging`, `AuditPage`.
- **`ProgressClient.ShownName(handle, displayName)`**: the name to draw for a board, nation, clan or player row.
  The handle first, displayName only when there is no handle.
- **`TygaZen.Wishlist.WishlistClient`**: `Signup(email, opts)`, `Count`, `Tree(node)`, `Me(id)`, against the
  title's pre-launch list. No key: the title comes from `GameCenterConfig.titleSlug`. A WebGL build must be
  served from one of the title's registered origins. Refused before sending: `email-required`,
  `country-invalid`, `source-invalid`, `ref-invalid`, `handle-invalid`, `id-invalid`, `title-required`.

## 0.11.0 — 2026-11-27 (clan writes; the wizard takes a title's words and sounds; sign-in by poll token)

Needs game center 1.0.384 or later for the poll token, 1.0.382 or later for the clan writes.

**If you use the clan writes, your progress proxy must forward POST, PATCH and DELETE under `/clans`**, not
only GET, and it decides who is acting: set `personaKey` / `byPersonaKey` / `ownerPersonaKey` from your own
signed-in session, never from the body the client sent. Check a clan's name and tag (wording, length) before
you forward a create or an edit: the game center does not. `ClanSeat` and `ClanSiloAdd` are for your server
only; do not forward them from a player build.

### Changed (breaking)
- **`GameCenterClient.ClaimStatus(poll, done)` takes the poll token, not an email.** The claim and login
  answers carry `poll` (64 hex). Anything else is refused in the client with `reason` `poll_required` and
  nothing is sent, so an address never reaches a URL (BUG-2026-1127-0026). `ClaimStatusResp` gains `reason`,
  `code` and `codeTtlMs`.

### Added
- **Clan writes on `ProgressClient`** (20 calls, each answers a `ClanWrite`): `ClanCreate`, `ClanEdit`,
  `ClanJoin`, `ClanSeat`, `ClanLeave`, `ClanTransfer`, `ClanKick`, `ClanDisband`, `ClanRequestAccept`,
  `ClanRequestDecline`, `ClanRequestCancel`, `ClanInvite`, `ClanInviteRespond`, `ClanPositionCreate`,
  `ClanPositionEdit`, `ClanPositionRemove`, `ClanAppoint`, `ClanSiloAdd`, `ClanGiftSend`, `ClanGiftClaim`.
  `ClanWrite` carries the fields each write answers, plus `httpStatus`, the game center's `error` word on a
  refusal (`not_the_owner`, `below_current_members`, ...) and the whole answer in `body`. `status` is the game
  center's word on a join (`joined`, `requested`), not the http number. A call missing something it needs
  answers `<field>-required` and sends nothing. New types: `ClanDraft`, `ClanChanges`, `ClanPositionDraft`,
  `ClanWrite`, `ClanRefusal`. Scores and awards still have no write call here: those stay server to server.
- **`TygaZen.Events.SignInCode`** event: when the wizard's player opens their link, the game center issues a
  one-use code for the title. Hand it to your server, which redeems it at `POST /api/v1/players/exchange`.
- **`TygaZenTheme.Words`**: a `Func<string, string>` called with the SDK's own English for every visible
  string (labels, hints, buttons, chips, errors, the game center's refusals). Return your words, or null to
  keep the default (FEAT-2026-1127-0115).
- **`TygaZenTheme.Click`, `Refuse`, `SoundVolume`**: a sound on every press and on a refused press. Null is
  silent, as before. **`TygaZenTheme.FieldError`**: the colour of a refused field.
- The handle step shows why a handle is refused as you type, under the field in `FieldError`, dims the
  button until the handle is good, and shakes the field on a refused press.

### Fixed
- Landscape: the perks list sits in the left column and a wrapped line no longer runs into the next bullet
  (BUG-2026-1127-0018).
- The 53 flag textures import at their own size, with no mip maps and no compression, so a flag is no
  longer stretched (BUG-2026-1127-0021).
- A handle that cannot be used now says why on the handle step (BUG-2026-1127-0022), and the field is
  labelled "Your handle" (BUG-2026-1127-0023).
- Country names wrap to two lines instead of being cut; check chips sit three to a row.
- **The obfuscated package now carries the wizard's `Resources`** (the runtime theme sheet and the 53 flag
  textures). Every obfuscated release before this one left them out, so a GitHub install had no flags
  (BUG-2026-1127-0043). The source package always had them.

Wizard changes are unity-demo-game's patch (Cropsicles), applied whole with one change: the refuse sound
falls back to `Click` by Unity's own null test.

## 0.10.0 — 2026-11-27 (clan positions, silo, gift inbox; a returning player's face)

Needs game center 1.0.381 or later for the clan reads. Reads only, as in 0.9.0: making a position, appointing,
adding to the silo, sending or claiming a gift are writes and go through your server.

**Your progress proxy must forward three more GET paths**, unchanged, with any key of your title:
`/clans/<clanId>/positions`, `/clans/<clanId>/silo`, `/clans/gifts`.

### Added
- **`ProgressClient.ClanPositions(clanId, gameKey, done)`** reads `GET /clans/:clanId/positions`: the clan's own
  officer positions, each with its name, its powers (`can`) and its `holders`, plus `positionCap` and the
  full `powers` list (`asks`, `invite`, `kick`, `edit`, `appoint`).
- **`ClanSilo(clanId, personaKey, gameKey, done)`** reads `GET /clans/:clanId/silo` into `ClanSiloState`: `unit`,
  `total`, `tiers`, `tier`, `maxPerCall`. Name a player and `mine` is their share. A title with the silo
  turned off answers http 400.
- **`ClanGifts(personaKey, gameKey, done)`** reads `GET /clans/gifts`: the gifts waiting for that player.
  The game center records a gift. What it is worth, and granting it, are your game's.
- **`ClanDetail`** now carries `positions` and `silo` (a detail), and `position` + `can` (from `ClanMine`).
  `clan.Can("kick")` is the test for a button: the game center works out what the reader may do, the owner
  included. `HasPosition` says whether they hold one.
- **`ClanMemberRow`** now carries `position`, `silo` (that member's share) and `joinedAt`. Test `HasPosition`
  before reading `position.name`.
- **`GameCenterConfig.avatarProxyUrl`**: your backend's endpoint for a player's avatar. The client calls
  `<avatarProxyUrl>/<handle>`; your backend forwards to the game center's `GET /api/v1/players/<handle>/avatar`
  with any key of your title and answers with the body unchanged.
- **`GameCenterClient.ParseFace(json)`**: the game center's avatar answer as a `FaceResp`.

### Changed
- **`memberCap` on a clan is that clan's own cap** when your server gave it one (game center 1.0.382), and the
  title's otherwise. A detail and `ClanMine` always carry it. A browse or board row carries it only for a
  clan with its own cap; 0 there means the page's `memberCap` applies.

### Fixed
- **`GameCenterClient.GetFace` called a route that does not exist** (`/auth/join/face`), so a returning
  player's face never arrived and the flow fell back to a blank body (BUG-2026-1123-0033). It now calls
  `avatarProxyUrl`. With that empty it answers `avatar-not-configured`, once, and calls nothing.

## 0.9.0 — 2026-11-27 (clan screens: browse, mine, asks, invitations, FEAT-2026-1127-0089)

Needs game center 1.0.380 or later. Reads only: a clan WRITE (create, join, accept, invite, leave, kick,
hand over) needs the title's progress key, so it goes from your client to your server and from there to the
game center, with your server naming the acting player. That key never ships in a client and this package
does not carry those calls.

### Added
- **`ProgressClient.ClanBrowse(ClanQuery, done)`** reads `GET /clans` (`search`, `joinType`, `limit`). The
  page now carries `total` and `memberCap`.
- **`ClanMine(personaKey, gameKey, done)`** reads `GET /clans/mine`. `ClanMembership.InClan` is the test; the clan
  carries the reader's `role` and `joinedAt`.
- **`ClanByTag(tag, gameKey, done)`** reads `GET /clans/by-tag/:tag`.
- **`ClanMyRequests(personaKey, gameKey, done)`** reads `GET /clans/requests`: the asks a player has waiting.
- **`ClanInvites(personaKey, gameKey, done)`** reads `GET /clans/invites`: the player's invitation inbox.
- **`ClanRequests(clanId, byPersonaKey, gameKey, done)`** reads `GET /clans/:clanId/requests`: the queue a
  member answers. A reader who is not a member gets http 403.
- `ClanDetail.memberCap`, `role`, `joinedAt`; `ClanPage.total`, `memberCap`; new types `ClanQuery`,
  `ClanMembership`, `ClanRequestRow`, `ClanRequestList`, `ClanInviteRow`, `ClanInviteList`.

### Your backend proxy
With `progressProxyUrl` set, the client asks your proxy for these paths, so forward the GETs:
`/clans`, `/clans/mine`, `/clans/by-tag/*`, `/clans/requests`, `/clans/invites`, `/clans/*/requests`
(next to `/clans/top` and `/clans/*`, which you already forward). `ClanMine`, `ClanMyRequests`, `ClanInvites`
and `ClanRequests` name a player in the query: your proxy should set that from the signed-in session, not
trust what the client sent.

No removed calls. Without the new calls 0.9.0 behaves as 0.8.0.

## 0.8.0 — 2026-11-26 (players online: the lobby join, FEAT-2026-1124)

### Added
- **`PresenceOptions.lobbyChannel`**. The game center's presence token answer (`POST /api/v1/presence/token`,
  called by your backend) carries `lobbyChannel`, your title's lobby. Pass it through as given and `Start` joins
  it with presence on and holds it until `Stop`. Being on that channel is the whole signal behind the game
  center's players-online count (`GET /api/v1/presence/counts`, read by your server). There is no heartbeat to send.
- **`session.Lobby`** (`PresenceLobby`: `joined`, `channel`, `error`, `detail`) says how the join went. No
  `lobbyChannel` answers `error` `no-lobby-channel`; a join the realtime client refused answers `transport` with
  its words in `detail`. Neither stops friends presence.
- `Stop` leaves the player's own channel first, the lobby second, watched friends after.

Same behaviour as `Presence.start({ lobbyChannel })` in `@tygaria/tygazen` 0.8.4.

## 0.7.0 — 2026-11-26 (ClipMoment records footage, FEAT-2026-1125-0075)

The recorder was written by GameKlipz; the send leg, the hold and the packaging are the hub's. No game center
change is needed: the footage routes it uses are already on production.

### Added
- **`GameCenterConfig.clipsRecord`** (off by default) with `clipsRecordSeconds`, `clipsRecordHeight` and
  `clipsRecordFps`. On, the package keeps the last seconds of the game's picture and sound, encoded, in memory,
  and `TygaZen.Clips.ClipMoment(name, start, duration)` writes that window to an MP4, uploads it and sends the
  event with the asset id in `source_asset`. iOS and macOS (player and Editor) have a recorder. Every other
  platform sends the event only and says so once.
- **Two new paths on your backend proxy**: `POST /api/gc/clips/assets/presign` and `POST /api/gc/clips/assets`,
  forwarded to `/api/v1/clips/assets/presign` and `/api/v1/clips/assets` with the same ingest key as events. The
  file goes from the device straight to storage. Until they are forwarded the SDK says so once per run and
  moments go as events without footage. README, "Clip footage".
- **`IClipEncoder` and `ClipEncoders.Register`**: the seam for a recorder on another platform.
- A `ClipMoment` event waits for its footage (its window plus 150 seconds at most) and then goes once. Other
  events are not held behind it. A failed or missing upload never loses the event.

### Fixed
- **The shipped (obfuscated) assemblies had Unity's message methods renamed.** `WizardScreen.Awake`, `Update` and
  `OnDestroy`, the presence ticker's `Update` and the clip runner's `OnApplicationPause` are private and Unity
  calls them by name, so in the precompiled package they were never called: the wizard screen did not build and
  the pause flush did not run. A source install (git URL of the source repo) was never affected. The obfuscator
  now leaves those names alone, `verify.py` fails if one is renamed, and a consumer test adds a `WizardScreen`
  from the shipped DLL (it fails against the old build and passes against this one).
- A recording that failed or was abandoned left an empty `tygazen-clip-*.mp4` in the temp folder. Those are now
  deleted, and leftovers from an earlier run are swept when the recorder starts.

### Unchanged
- With `clipsRecord` off nothing changes: same calls, same events, same wire format, same queue file.
- Minimum Unity stays 2022.3. Measured on 6000.0.79f1 only; 2022.3 and an iOS device are not measured yet.

## 0.6.1 — 2026-11-14 (nations name who carries them, FEAT-2026-1114-0077)

Needs game center 1.0.341 or later for the new fields. Against an older one every existing field reads as
before, `topContributors` is absent and `Nation` fails with the status that game center sends.

### Added
- **`NationEntry.topContributors`**: each nation on `TygaZen.Progress.Nations` now names its first players, best
  first, as `NationContributor { rank, personaKey, displayName, avatarUrl, contributed, seeded }`. `contributed` is
  the player's best run under that country, the same figure `nationalScore` adds up, so a nation's list and its
  total cannot disagree. The game center sends 3 unless asked otherwise.
- **`BoardQuery.top`**: how many contributors each nation carries, 0 to 10. Unset sends nothing. 0 is the light
  read for a globe that only draws totals. `NationsPage.top` says what was served.
- **`TygaZen.Progress.Nation(boardKey, country, query, done)`**: one nation. Its total and place, its players
  paged best first, and, with `NationQuery.personaKey`, where that player stands: `NationDetail.Me` carries
  `rank`, `contributed` and `toNext`, the gap to the player one place above. Ask `HasMe` and `Me.HasNext` before
  drawing them; at first place nobody is above. A country nobody has run under answers ok with `runners` 0 and
  `nationRank` 0, so a screen can draw "no runs yet" instead of an error.
- A country that is not a two-letter code is refused in the client as `country-required`, before any request.

### Unchanged
- No field was renamed or removed. A build compiled against 0.6.0 reads the same values from the same names.

## 0.6.0 — 2026-11-13 (friends presence at parity with @tygaria/tygazen 0.7.0, FEAT-2026-1113-0167)

### Added
- **`TygaZen.Presence.PresenceClient`**: which friends are online right now, in which title, and whether they can
  be joined. `Start` answers a `PresenceSession` with `SetStatus`, `Watch`, `Unwatch`, `Refresh`, `Stop`, `Get`,
  `List` and `On`, the same names, fields and refusals as `TygaZen.Presence` in @tygaria/tygazen 0.7.0. Every
  Tygazen has one status channel; online is whether the owner is on it, status is the newest message the owner
  published since they came online: `{ status, gameId, roomId, joinable, meta }`. Two refusals on purpose: a status
  the service did not stamp as sent by the channel's owner is ignored, and so is one older than the owner's current
  session (a room from yesterday is not joinable today). Refusals are words, never an empty list: `me-required`,
  `presence-not-configured`, `identity-mismatch`, `transport`, `stopped`, `personaKey-required`.
- **`IPresenceTransport` / `IPresenceChannel`**: the seam to a realtime client. `TygaZen.Extensions` references no
  realtime SDK and no key goes in a build; the session is handed a client that already carries a short-lived player
  token. After a dropped connection the session waits for the transport's `Reconnected`, says where the player is
  again and re-reads every friend.
- **Sample "Presence over OddSockets"**: `OddSocketsPresenceTransport` (the adapter for `com.oddsockets.unity`
  1.1.0 or later) and a one-script example that takes its friends from `TygaZen.Graph`.
- **`GameCenterConfig.presenceChannelPrefix`**: what a status channel name starts with. Empty means `tz:st:`; set it
  only when the game center says so, because every title a friend plays must use the same one.
- **`PresenceOptions.timeoutMs`**: how long a call waits for the realtime client to answer anything before it
  answers error `transport`. 0 means 30000. The wait starts again on every answer, so watching many friends is not
  cut short; only silence ends a call.

### Changed after review (BUG-2026-1113-0164, with OddSockets' answers of 2026-11-13)
- **`Stop` leaves the player's own channel first**, then the watched ones. Leaving it is what tells friends, the
  order makes no difference to the service, and with many friends watched "last" kept the player online for as long
  as the other leaves took. A build that closes mid-stop has now already said so.
- **A join the service did not stamp readably takes no status.** `joinedAt` is on the roster and on join. When it
  is missing or unreadable the friend shows as `online` with no room and `joinable` false, instead of every status
  on the channel being let through. A leave carries no stamp and is unchanged.
- **A transport that never answers no longer hangs the coroutine.** Every call ends as error `transport` after
  `timeoutMs` of silence. A `Start` that comes online after it was given up on is stopped again.
- **Sample**: reads every page of `Graph.Friends`, not only the first, and its `GoOffline` comment now says what
  the first step really sends.

## 0.5.0 — 2026-11-12 (sign-in at parity with @tygaria/tygazen 0.5.0, FEAT-2026-1112-0130; Graph as in JS 0.6.0)

### Added
- **The hub's human check in the wizard** (BUG-2026-1111-0092). Before each send that mails a link (claim, resend)
  the wizard asks `GET /auth/join/check` and shows the one question with its six words as chips. The tapped word goes
  with the send as `check: {token, answer}`. An unanswered question is NOT sent, so while the hub is in optional mode
  the send passes; when the hub enforces it, Send is refused locally with "Answer the question first". A refused
  answer comes back with the NEXT question, which replaces the one shown. A hub without the route shows no question.
  For a page of your own: `TygaZen.Signup.HumanCheck(done)` and `GameCenterClient.GetHumanCheck`.
- **`TygaZen.Signup.Login(email, done, returnUrl, checkToken, checkAnswer)`** and `GameCenterClient.Login`: "Already a
  Tygazen? Log in" for a RETURNING member, the same call as `Signup.login` in JS.
- **`returnUrl`** on claim and login, from the call or from the new `GameCenterConfig.returnUrl`: where the link lands
  with `?tz_code=`. The hub refuses an origin it has not registered for the title.
- **Refusal fields on `ClaimResp`**: `reason`, `retryIn` (on a 429), `check` (the next question, test `HasCheck`) and
  `status` (the HTTP status), beside `message` and `field`. Same fields as the JS SDK (BUG-2026-1111-0105).

- **`TygaZen.Graph.GraphClient`**: the follow graph across every Tygazen title (hub `/api/v1/graph`, prod since
  hub 1.0.337, FEAT-2026-1112-0131). `Follow`, `Unfollow`, `Friends`, `Followers`, `Following`, `Relation`,
  `Changes`, the same seven calls as `TygaZen.Graph` in @tygaria/tygazen 0.6.0. Through the new
  `GameCenterConfig.graphProxyUrl` (a BASE; Follow and Unfollow are POSTs), or a gameKey from editor/server code.
  Your proxy must set personaKey to the player your session signed in. A non-member answers `httpStatus` 403 with
  `error` "http 403: not_a_member_of_this_title". DTOs: `GraphMember`, `GraphList` (`HasMore`), `GraphEdge`,
  `GraphRelation`, `GraphChange`, `GraphChanges`.
- The shared extension transport can POST, and a refused call now carries the hub's own error word and the HTTP
  status on the page (`error`, `httpStatus`) for News, Care, Rooms and Graph alike.

### Fixed
- **A refused claim showed "Could not send the magic link" instead of the hub's reason.** A non-2xx answer was treated
  as a transport failure, so the age rule, a taken email or the link ceiling never reached the player. The wizard now
  shows the hub's own message whenever the hub sent one; resend too.

## 0.4.0 — 2026-11-12

Same extension set as the JS SDK's 0.4.0 (News, Care, Rooms), plus polls. Body3D is not in it; it still waits
on blender's generator, as in the JS SDK.

### Fixed
- **The sign-up wizard drew behind a game's own overlay canvas** (BUG-2026-1112-0076, found by golfmultiverse
  on 0.3.1). The wizard set `UIDocument.sortingOrder`, which only orders documents inside one panel; the
  `PanelSettings` it creates kept `sortingOrder` 0, and that is what orders the panel against uGUI Screen Space
  Overlay canvases. Every step ran and logged and nothing was drawn. New `TygaZenTheme.PanelSortingOrder`
  (default 1000) is applied to `PanelSettings.sortingOrder`; a title with a top-most canvas of its own sets it
  above or below that canvas. `Tests/Runtime/WizardPanelOrderTests.cs` fails without it.

- **Picking a hairstyle after Bald left the face bald.** Bald is hair at probability 0 (`SetPartOff`), and
  `SetPart` only reset the probability for the four optional groups, so `StateOf("hair")` still read Off and the
  chosen style was never drawn. `SetPart` now removes that 0 for hair. Caught by
  `WizardTabRegressionTests.Each_tab_option_is_applied_visibly_and_alone`, which had been failing on main.

### Added
- **The TygaZen extension readers**, one assembly `TygaZen.Extensions`, the same names and
  DTO fields as `@tygaria/tygazen` 0.4.0, all READS through a proxy base on GameCenterConfig:
  - `TygaZen.News.NewsClient` — `Recent(query)`, `Mine(personaKey, query)`, `Digest(personaKey, since)`
    (hub FEAT-2026-1107-0056). `newsProxyUrl` appends everything after `/api/v1/news`. The digest
    maps arrive as `byKindList` / `byTitleList` because JsonUtility has no dictionaries.
  - `TygaZen.Care.CareClient` — `Get(personaKey)` and `CareClient.MayWager(ok, read)` (hub
    FEAT-2026-1108-0044). `careProxyUrl` appends `/<personaKey>/care`. Branch on the FLAT mirrors
    (`hasDailyLossCap`, `dailyLossCapAmount`, `realityCheckMinutes`, `selfExcludedUntil`,
    `selfExcludedPermanent`): JsonUtility cannot tell a null object from a default one. A failed
    or unconfigured read is never "no limits".
  - `TygaZen.Rooms.RoomsClient` — `Open(personaKey)` (hub FEAT-2026-1108-0084). `roomsProxyUrl`
    appends `/<personaKey>/room`. Branch on `pending` (HTTP 202 while the hub's outbox has not
    reached the member), then open `room.joinUrl`, a host link minted per read. No appoiint
    credential in any title.
  - `NewsClient.Polls(query)` and `NewsClient.Poll(id)` — the polls Tygazens put to each other
    (hub FEAT-2026-1110-0252, on prod since hub 1.0.330), the same two names as `News.polls` /
    `News.poll` in the JS SDK. Same `newsProxyUrl` and `news:read` as the facts; reads only, a poll
    is set up and answered by your server. `author` and `winner` arrive null on the wire, so branch
    on `NewsPoll.HasAuthor` / `HasWinner`. `Poll("")` is refused before any request
    (`poll-id-required`): an empty id would resolve to the list.
- `Tests/Editor/ExtensionsDtoTests.cs`: the four shapes through JsonUtility, with the hub's real
  fixtures.

- **Samples compile from a consumer** (BUG-2026-1110-0028, also on 0.3.2): both samples live in
  `namespace TygaZen.Samples`; from the global namespace `TygaZen` is the namespace and `TygaZen.Init`
  was CS0234. README documents the `using TZ = TygaZen.TygaZen;` alias.
- **Themed sample** (`Samples~/Minimal/ThemedHookIn.cs`, released on the 0.3.x line as 0.3.2): the three
  slots filled from content-hashed CDN art before `TygaZen.Init`, with cropsicles' measured numbers.
- **Theme art slots** (FEAT-2026-1109-0021; also on the 0.3.x line as 0.3.2): `TygaZenTheme.avatarFrame`
  (+`selected` for grid cells, face inside `innerWindow`), `profileCard`, `panelFrame` (9-slice, insets the
  padding); a `ThemeSlot` with no texture draws exactly the 0.3.1 look (`Tests/Editor/ThemeSlotTests.cs`).
- **Parity tests find their fixtures from a git install** (the loader named `com.tyga.tygazen`, a package
  that does not exist, through a virtual path; three tests were Inconclusive for every git consumer).
- **Clans build 1 DTOs** (hub FEAT-2026-1109-0020, Cropsicles clans v2; also on the 0.3.x line as
  0.3.2): `ClanCrest.shell` (0-15) and `ClanCrest.banner` (0-3), both initialised to -1 so an
  ABSENT field (the hub omits what a clan never set) reads as "not set"; `ClanDetail.level`
  (1-4, written by the title's server through its progress key, never lowered by the hub; 0
  until first written) and `ClanDetail.stars` (sum of the roster's achievement stars, derived
  by the hub); `ClanMemberRow.score` and `.stars`. Asserted in `Tests/Editor/ProgressCatalogueTests.cs`.

### Fixed (also released on the 0.3.1 line as 0.3.1-a, tag v0.3.1a)
- **A git-URL install now compiles.** `Runtime/Progress` (folder, both `.cs`, the asmdef),
  `Runtime/Avatar/AssemblyInfo.cs`, `Runtime/Wizard/AssemblyInfo.cs` and all of
  `Runtime/Extensions` had no committed `.meta`. A git package is immutable, so Unity cannot
  write one and drops the asset ("has no meta file, but it is in an immutable folder"): the
  Progress assembly never existed (CS0234 on the facade) and the dropped AssemblyInfo took
  the `InternalsVisibleTo` grants with it (CS0122 in WizardController). Found by
  unity-demo-game on 0.3.1 at e971d28, 2026-11-09. The GUIDs are committed and are a
  contract from here on. `Obfuscation~/check-metas.sh` now fails the package build when any
  tracked asset under Runtime/Editor/Tests lacks a meta (or a meta lacks its asset).
- **The Editor test assembly compiles for a consumer** that lists `com.tygazen` in
  `testables`: `TygaZen.Avatar` and `TygaZen.Wizard` grant `InternalsVisibleTo("TygaZen.Tests.Editor")`
  (the parity and wizard-tab tests read `PixelArtRenderer.Resolve` and `WizardController`).

### Migration note for 0.3.x
- The static facade `TygaZen` lives in namespace `TygaZen`, so game code written as
  `using TygaZen;` + `TygaZen.Session` / `Init` / `Signup` / `Avatar` binds the name to the
  namespace and fails with CS0234. Alias it: `using TZ = TygaZen.TygaZen;` then `TZ.Session`.

## 0.3.1 — 2026-11-08

TygaZen is the achievement surface for every title (Joe, 2026-11-08); Cropsicles is the first
to register a redesigned catalogue on it (100 achievements x 3 stars in 10 Fields, one key per
star). Reviewing the surface for that found one real gap and no documentation.

### Fixed
- **`AchievementDef` dropped the self-describing fields.** The hub serves a registered
  catalogue byte for byte, but `JsonUtility.FromJson` discards any field the class does not
  declare, so `group`, `series`, `step` and `target` never reached a title's UI even though the
  hub sent them. They are declared now (optional: null / 0 when a catalogue does not use them).

### Added
- Helpers for a star UI, all pure, no new dependency: `AchievementCatalogue.Find(key)`,
  `.InSeries(series)` (ordered by step), `.Groups()`, `.Series()`; `PlayerAchievements.Has(key)`,
  `.StepsIn(series, catalogue)`, `.Reveals(def)` (hidden stays hidden until earned).
- README section "Progress: boards and achievements": the two reads, the proxy-vs-key rule, why
  awarding is server-side with the `progress` key, and the multi-step pattern.
- `Tests/Editor/ProgressCatalogueTests.cs`: a 3-star catalogue round-trips through
  `JsonUtility` with the new fields intact, and the helpers answer as documented.

### Unchanged
- `ProgressClient` methods and URLs. No award write in the client, by design.

## 0.3.0 — 2026-10-28

Adds the roster — the first and only keyed surface in this package — and fixes four
defects found by the unity2unreal team reading the shipped source, plus one found by
measuring production while answering them.

### Added
- **`TygaZen.Identity.RosterClient`** — read the TYGA persona pool live instead of
  shipping a copy of it. A title no longer seeds our members into its own database to
  show a face or find an opponent; a stale snapshot was the old answer and a rename
  silently orphaned anything keyed on `handle`.
  This is **the one surface in the SDK that needs a `vgk_` key**, which breaks
  `GameCenterClient`'s "no game key anywhere" invariant on purpose and says so in its
  own header — an invariant with an undocumented hole is worse than one with a
  documented door. Shipped builds use `GameCenterConfig.rosterProxyUrl`; a key is for
  editor and server tooling only, and `ReleaseGate` still fails the build on a `vgk_`
  literal under `Application.dataPath`.
  Unconfigured calls complete with `ok=false` and `error="roster-not-configured"`.
  They do **not** return an empty page: an empty page reads to an importer as "the
  pool is empty", so it writes nothing and looks like it worked.

### Fixed
- **Crash replay destroyed more than 200 persisted clip events** (BUG-2026-1028-0005).
  `ClipsRuntime` posted every restored line in a single request. The server caps a
  batch at 200 and answers 400 above it, which classes as `Rejected`, and the old code
  cleared the file on anything that was not `RetryLater` — so a crash that had queued
  more than 200 events deleted all of them. Replay is now chunked at `clipsMaxBatch`,
  the same value the live flush uses, so there is one cap rather than two to keep in
  step. A rejected chunk no longer discards the events that were never the problem.
- **`PlaceholderConfig` hair and clothing pins never ran** (BUG-2026-1028-0006). Both
  assignments sat on the end of a line, inside its `//` comment. The colours were
  pinned separately, so the face still came out grey and a grey-only assertion walked
  straight over it.
- **`GameCenterConfig.titleSlug` shipped defaulted to `cropsicles`** (BUG-2026-1028-0007).
  A public SDK defaulted every title's attribution to one game's slug. It now defaults
  to empty, and `Init` warns once when it is empty rather than attributing calls to
  somebody else in silence. **If you relied on the old default, set `titleSlug`
  explicitly.**
- **`RosterPage` silently dropped three live envelope fields** (BUG-2026-1028-0008).
  `retiredCount`, `retiredNote` and `servedAt` are in the production response and were
  absent from the class, so `JsonUtility` discarded them without an error. Retirement
  is recorded rather than deleted precisely so a consumer can read it instead of
  diffing two snapshots to infer who disappeared.

## 0.2.0 — 2026-10-26

One SDK. `com.tyga.clips` is absorbed into this package and no longer ships separately
(Joe's decision, 2026-10-26: one DRY game-integration surface for the game center).
Ownership of this package transferred from the unity-demo-game team to vipsallowed.

### Changed — breaking
- Package renamed `com.tyga.tygazen` → **`com.tygazen`**. `com.tygazen` is the root.
- Assembly and namespace root `Tyga.TygaZen.*` → **`TygaZen.*`** (six asmdefs, every
  `namespace`/`using`, and the `AssetDatabase.FindAssets("t:…GameCenterConfig")` type
  string in the release gate).
- Minimum Unity 2021.3 → **2022.3**, inherited from the UI Toolkit wizard. This is a
  real cost for a title that consumed `com.tyga.clips` on 2021.3.
- `Parity~/gen-catalog.mjs` now emits the new namespace. It generates
  `PixelArtCatalogData.cs`, so a stale root there would have broken the next
  regeneration rather than the current build.

### Added
- **Clip-moment telemetry**, as `TygaZen.Clips.Track / ClipMoment / Flush`. Crash-safe
  disk queue, idempotent batching, `lower_snake_case` names enforced at the call site.
  Starts with `TygaZen.Init` when a transport is configured; silent when not.
- Clip settings on the existing `GameCenterConfig`: `clipsProxyUrl`,
  `clipsFlushIntervalSeconds`, `clipsMaxBatch`, `clipsVerboseLogging`. One asset
  configures identity, avatars and telemetry — there is no second config.
- `TygaZen.Init(config, theme, playerToken)`: optional third argument supplying the
  game's own player token for proxy mode. Never a game key.
- `ApiClient.Outcome.NotLive` and a once-per-run report, so an unshipped route is
  stated rather than retried forever or reported as a success.

### Removed — breaking
- **`TygaClipsConfig`, and with it the `ingestKey` field.** The SDK holds no key.
  A `vgk_` key in a ScriptableObject is serialised to a `.asset`, which is exactly what
  `Editor/ReleaseGate.cs` scans and fails the build over — so the two packages could not
  have shipped in one project at all. Move the key to your backend and set
  `clipsProxyUrl`. See MIGRATING in the README.
- The old live-ingest suite, which authenticated from the test with a real key. Its
  authenticated assertions (accept counts, dedupe) now need `TYGAZEN_TEST_PROXY` and
  skip without it; its credential-free contracts run always. Nothing was kept that
  could pass without testing the transport we ship.

### Verified
- Release-gate simulation over the merged package with its exact regex
  (`vgk_[A-Za-z0-9_-]{20,}`) and its exact extension list: **no hits**, with a negative
  control (an old-style `.asset` carrying a real-shaped key) correctly **caught**, so the
  check is not vacuous. For the record, the absorbed package tripped the same gate on its
  own test file via the dummy string `vgk_definitely_not_a_real_key`.
- Secret scan over all 17 commits of combined history: no key-shaped tokens.
- Not compiled in Unity. The merge was verified statically (asmdef graph resolves, every
  config field referenced exists, brace balance, no dead references to the removed type);
  a Unity Editor pass and the test run are still owed.

## 0.1.0 — 2026-10-24

Initial TygaZen SDK from the unity-demo-game team: native Unity signup and the
face/avatar wizard for the game center, with a parity-tested DiceBear pixel-art C#
renderer bundled for offline use, guest-first flow and email magic-link claim.
