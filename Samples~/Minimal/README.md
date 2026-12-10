# Minimal hook-in

1. Window > Package Manager > TygaZen SDK > Samples > Import "Minimal".
2. Assets > Create > TygaZen > Game Center Config; set `backendBaseUrl` to your game's backend.
3. Add `MinimalHookIn` to a GameObject in your first scene and assign the config.

Press Play: guests see the seven-step wizard (welcome, roll, customise, handle, board, claim, inbox).
Nothing is stored in the game except player.id and handle. Faces come from the game center and are cached on their content hash.

## Themed hook-in (0.3.2)

`ThemedHookIn` is `MinimalHookIn` with the three theme slots filled from content-hashed art on
your CDN before `TygaZen.Init`: `avatarFrame` (+ `selected` grid variant, face placed in
`innerWindow`, y from the top), `profileCard` (cover) and `panelFrame` (9-slice border in
texture px, insets the panel padding). The URLs and numbers in the file are the reference
title's; replace them with yours. A slot that fails to load stays unset and renders as 0.3.1.

## The short name `TygaZen` from your own code

`TygaZen` is both the namespace and the static entry class. From the global namespace, or from
your own namespace with the `using` at the top of the file, C# resolves the short name to the
NAMESPACE and `TygaZen.Init(...)` fails with CS0234 (BUG-2026-1110-0028). Either put your script
inside `namespace TygaZen.<Anything>` (as these samples do), or alias it:

```csharp
using TZ = TygaZen.TygaZen;
TZ.Init(config, theme);  TZ.Signup.Show(p => ...);  TZ.Avatar.Get(handle, 128, t => ...);
```
