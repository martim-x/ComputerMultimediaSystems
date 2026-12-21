using UnityEngine;
using UnityEngine.SceneManagement;

public class Battle : MonoBehaviour
{
    public Bot[] bots;
    public Transform muzzle;
    Lab12.TankFireController playerGun;

    void Start()
    {
        if (muzzle) playerGun = muzzle.GetComponentInParent<Lab12.TankFireController>();
    }
    public AudioClip victory;
    bool won;
    int remaining;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(0);
        remaining = 0;
        foreach (var bot in bots) if (bot) remaining++;
        if (!won && remaining == 0 && victory)
        {
            won = true;
            GetComponent<AudioSource>().PlayOneShot(victory);
        }
    }

    void OnGUI()
    {
        var cam = Camera.main;
        if (!cam || !muzzle) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        // В WebGL у встроенного шрифта нет системного кириллического дублёра.
        GUI.color = new Color(.05f,.08f,.12f,.85f);
        GUI.DrawTexture(new Rect(12,12,270,27),Texture2D.whiteTexture);
        GUI.color = Color.white;
        GunSight.Panel(new Rect(12,12,270,27), "LAB 15   /   Enemies: " + remaining + "   /   R - Restart");
        if (won) GunSight.Panel(new Rect(Screen.width/2-110,60,220,35), "Victory! All targets destroyed");
        const string unit = " m";
#else
        GunSight.Panel(new Rect(12,12,270,27), "ЛР 15   /   Танков на поле: " + remaining + "   /   R — заново");
        if (won) GunSight.Panel(new Rect(Screen.width/2-110,60,220,35), "Победа! Все цели уничтожены");
        const string unit = " м";
#endif
        foreach (var bot in bots)
        {
            if (!bot) continue;
            var p = cam.WorldToScreenPoint(bot.turret.position + Vector3.up*2);
            if (p.z <= 0) continue;
            int d = Mathf.RoundToInt(Vector3.Distance(bot.transform.position, muzzle.root.position));
            GunSight.Panel(new Rect(p.x-86,Screen.height-p.y-12,172,24), d + unit + "  |  " + bot.life + "/3" + "  " + bot.State);
        }
        GunSight.Draw(cam);
        GunSight.Reload(playerGun);
    }
}
