using UnityEngine;

public static class GunSight
{
    static GUIStyle panel;

    public static void Reload(Lab12.TankFireController gun)
    {
        if (!gun || Event.current.type != EventType.Repaint) return;
        float left = gun.Remaining;
        float tenths = Mathf.Ceil(left * 10f) / 10f;
#if UNITY_WEBGL && !UNITY_EDITOR
        string text = left > 0 ? $"Reloading  {tenths:0.0} s" : "Ready";
#else
        string text = left > 0 ? $"Перезарядка  {tenths:0.0} с" : "Орудие готово";
#endif
        float x = Mathf.Round(Screen.width * .5f) - 78;
        float y = Mathf.Round(Screen.height * .5f) + 32;
        Panel(new Rect(x,y,156,24), text);
        var previous = GUI.color;
        GUI.color = new Color(.05f,.06f,.08f,.85f);
        GUI.DrawTexture(new Rect(x,y+24,156,4),Texture2D.whiteTexture);
        GUI.color = left > 0 ? new Color(1f,.72f,.15f) : new Color(.39f,.94f,.57f);
        float fraction = Mathf.Clamp01(1f-left/Lab12.TankFireController.ReloadSeconds);
        if (fraction > 0) GUI.DrawTexture(new Rect(x,y+24,156*fraction,4),Texture2D.whiteTexture);
        GUI.color = previous;
    }

    public static void Panel(Rect rect, string text)
    {
        if (panel == null)
            panel = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(4,4,0,0),
                contentOffset = Vector2.zero,
                wordWrap = false
            };
        float width = Mathf.Max(rect.width, Mathf.Ceil(panel.CalcSize(new GUIContent(text)).x) + 4);
        rect.x = Mathf.Clamp(Mathf.Round(rect.center.x - width * .5f), 0, Mathf.Max(0,Screen.width-width));
        rect.width = width;
        rect.y = Mathf.Round(rect.y);
        GUI.Box(rect, text, panel);
    }
    static void Stroke(float x, float y, float w, float h, Color color)
    {
        GUI.color = new Color(0,0,0,.7f);
        GUI.DrawTexture(new Rect(x-1,y-1,w+2,h+2), Texture2D.whiteTexture);
        GUI.color = color;
        GUI.DrawTexture(new Rect(x,y,w,h), Texture2D.whiteTexture);
    }

    public static void Draw(Camera cam)
    {
        if (Event.current.type != EventType.Repaint) return;
        Color previous = GUI.color;
        float x = Screen.width*.5f, y = Screen.height*.5f;
        Stroke(x-14,y-1,8,2,Color.white);
        Stroke(x+6,y-1,8,2,Color.white);
        Stroke(x-1,y-14,2,8,Color.white);
        Stroke(x-1,y+6,2,8,Color.white);
        var rig = cam.GetComponent<Lab11.TankCamera>();
        if (rig)
        {
            var p = cam.WorldToScreenPoint(rig.Impact);
            if (p.z < 0) p.x = Screen.width-p.x;
            x = Mathf.Clamp(p.x, 10, Screen.width-10);
            y = p.z < 0 ? Screen.height-10 : Mathf.Clamp(Screen.height-p.y,10,Screen.height-10);
            var gold = new Color(1,.82f,.06f);
            Stroke(x-5,y-1,10,2,gold);
            Stroke(x-1,y-5,2,10,gold);
            Stroke(x-1,y-1,2,2,gold);
        }
        GUI.color = previous;
    }
}
