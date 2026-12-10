// MinimalHookIn plus the three THEME SLOTS filled with a title's real art (com.tygazen 0.3.2).
//
// Drop this on any GameObject instead of MinimalHookIn when your game has slot art. The slots
// are plain textures on TygaZenTheme (avatarFrame, profileCard, panelFrame): assign them on a
// TygaZen > Theme asset in the editor, or, as here, fetch content-hashed files from your CDN at
// boot and fill the slots before TygaZen.Init. Unset slots render exactly as 0.3.1.
//
// The numbers below are cropsicles' (the reference title), measured from its own art on
// 2026-11-10: innerWindow is where the face sits in the frame, normalised 0-1 with y from the
// TOP (UI Toolkit, not Unity UV); border is the 9-slice in texture pixels (left, top, right,
// bottom). Replace the four URLs and the numbers with your own.
using System.Collections;
using TygaZen.Identity;
using TygaZen.Wizard;
using UnityEngine;
using UnityEngine.Networking;

// Inside namespace TygaZen.* for the reason MinimalHookIn.cs states (BUG-2026-1110-0028).
namespace TygaZen.Samples
{
public class ThemedHookIn : MonoBehaviour
{
    public GameCenterConfig config;
    public TygaZenThemeAsset theme;   // optional: colours, fonts, copy; the slots below are filled on top
    public Texture2D myFace;

    [Header("Slot art (content-hashed URLs on your CDN)")]
    public string avatarFrameUrl = "https://prodmedia.tyga.host/public/tyga.cloud/landing/cropsicles.com/tygazen/theme/avatar_frame.f8ebb2d34a1e.png";
    public Rect avatarFrameWindow = new Rect(0.2676f, 0.2979f, 0.4590f, 0.4590f);          // round hole, centre 509,540 r 235 of 1024
    public string avatarFrameSelectedUrl = "https://prodmedia.tyga.host/public/tyga.cloud/landing/cropsicles.com/tygazen/theme/avatar_frame_selected.62b48893c76d.png";
    public string profileCardUrl = "https://prodmedia.tyga.host/public/tyga.cloud/landing/cropsicles.com/tygazen/theme/profile_card.ebc57feba76d.jpg";
    public string panelFrameUrl = "https://prodmedia.tyga.host/public/tyga.cloud/landing/cropsicles.com/tygazen/theme/panel_frame.f2ede24f0812.png";
    public RectOffset panelFrameBorder = new RectOffset(111, 111, 135, 151);               // left, right, top, bottom (RectOffset order)

    IEnumerator Start()
    {
        var t = theme ? theme.theme : TygaZenTheme.Default();

        // avatarFrame: the art IS the grid cell / the face holder; the face is placed in innerWindow.
        yield return Fetch(avatarFrameUrl, tex => { t.avatarFrame.texture = tex; t.avatarFrame.innerWindow = avatarFrameWindow; });
        yield return Fetch(avatarFrameSelectedUrl, tex => t.avatarFrame.selected = tex);
        // profileCard: not sliced, scale-and-crop behind the profile.
        yield return Fetch(profileCardUrl, tex => { t.profileCard.texture = tex; t.profileCard.cover = true; });
        // panelFrame: 9-sliced; its border insets the panel padding, its centre is the panel background.
        yield return Fetch(panelFrameUrl, tex => { t.panelFrame.texture = tex; t.panelFrame.border = panelFrameBorder; });

        TygaZen.Init(config, t);
        TygaZen.Events.FaceChanged += handle => TygaZen.Avatar.Get(handle, 128, face => myFace = face);
        if (TygaZen.Session.Player == null)
            TygaZen.Signup.Show(p => Debug.Log("tygazen signed in: " + p.handle + " (" + p.id + ")"));
        else
            TygaZen.Avatar.Get(TygaZen.Session.Player.handle, 128, face => myFace = face);
    }

    // A missing or failed texture leaves the slot unset, which renders as 0.3.1: the wizard never
    // waits on art it does not have.
    static IEnumerator Fetch(string url, System.Action<Texture2D> set)
    {
        if (string.IsNullOrEmpty(url)) yield break;
        using (var req = UnityWebRequestTexture.GetTexture(url))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success) set(DownloadHandlerTexture.GetContent(req));
            else Debug.LogWarning("tygazen theme slot not loaded (" + req.responseCode + "): " + url);
        }
    }
}
}
