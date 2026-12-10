// The whole integration a sister game needs. Drop this on any GameObject in your first scene,
// assign the GameCenterConfig asset, and give it your player token source.
using TygaZen.Identity;
using TygaZen.Wizard;
using UnityEngine;

// INSIDE namespace TygaZen.* on purpose (BUG-2026-1110-0028): from the global namespace the
// short name `TygaZen` is the NAMESPACE, not the static class, and every TygaZen.Init line is
// CS0234. Inside TygaZen.* the class wins. For code in your own namespace, alias it instead:
//     using TZ = TygaZen.TygaZen;   then   TZ.Init(...), TZ.Signup.Show(...)
namespace TygaZen.Samples
{
public class MinimalHookIn : MonoBehaviour
{
    public GameCenterConfig config;
    public TygaZenThemeAsset theme;   // optional: your game's look (Assets > Create > TygaZen > Theme)
    public Texture2D myFace;          // filled once the player has a handle

    void Start()
    {
        // Your backend issues the player JWT (guest or account). The SDK never sees a vgk_ key.
        TygaZen.Init(config, theme ? theme.theme : null);   // keyless: the SDK talks to the game center directly
        TygaZen.Events.FaceChanged += handle => TygaZen.Avatar.Get(handle, 128, t => myFace = t);

        if (TygaZen.Session.Player == null)
            TygaZen.Signup.Show(p => Debug.Log("tygazen signed in: " + p.handle + " (" + p.id + ")"));
        else
            TygaZen.Avatar.Get(TygaZen.Session.Player.handle, 128, t => myFace = t);
    }
}
}
