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
    static int nextLab = 16;
    int lab;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLab() => nextLab = 16;

    void Awake()
    {
        lab = nextLab;
        if (lab == 16) return;
        foreach (var root in gameObject.scene.GetRootGameObjects())
            if (root.name == "Cover") root.SetActive(false);

        // Стартовые позиции из Battle13, Battle14 и Battle15.
        Vector3[] positions = lab == 15
            ? new[] { new Vector3(0,.47f,40), new Vector3(-29,.47f,21), new Vector3(29,.47f,21) }
            : new[] { new Vector3(0,.47f,35) };
        for (int i=0; i<bots.Length; i++)
        {
            var bot = bots[i];
            if (i >= positions.Length)
            {
                bot.gameObject.SetActive(false);
                continue;
            }
            bot.GetComponent<Rigidbody>().position = positions[i];
            bot.Engage = lab >= 14;
            bot.Damageable = lab >= 15;
        }
    }

    void Update()
    {
        int selected = Input.GetKeyDown(KeyCode.Alpha1) ? 13 : Input.GetKeyDown(KeyCode.Alpha2) ? 14 :
            Input.GetKeyDown(KeyCode.Alpha3) ? 15 : Input.GetKeyDown(KeyCode.Alpha4) ? 16 : 0;
        if (selected != 0 || Input.GetKeyDown(KeyCode.R))
        {
            nextLab = selected == 0 ? lab : selected;
            SceneManager.LoadScene(gameObject.scene.buildIndex);
            return;
        }
        remaining = 0;
        foreach (var bot in bots) if (bot && bot.isActiveAndEnabled) remaining++;
        if (lab >= 15 && !won && remaining == 0 && victory)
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
        string title = "LAB " + lab + "   /   Enemies: " + remaining + "   /   R - Restart";
        const string keys = "1 Aim    2 Pursuit    3 Battle    4 Cover";
        const string win = "Victory! All targets destroyed";
        const string unit = " m";
#else
        string title = "ЛР " + lab + "   /   Танков на поле: " + remaining + "   /   R — заново";
        const string keys = "1 Наведение    2 Погоня    3 Бой    4 Укрытия";
        const string win = "Победа! Все цели уничтожены";
        const string unit = " м";
#endif
        GunSight.Panel(new Rect(12,12,292,27), title);
        GunSight.Panel(new Rect(12,41,292,25), keys);
        if (won) GunSight.Panel(new Rect(Screen.width/2-110,80,220,35), win);
        foreach (var bot in bots)
        {
            if (!bot || !bot.isActiveAndEnabled) continue;
            var p = cam.WorldToScreenPoint(bot.turret.position + Vector3.up*2);
            if (p.z <= 0 || p.x < 0 || p.x > Screen.width) continue;
            int d = Mathf.RoundToInt(Vector3.Distance(bot.transform.position, muzzle.root.position));
            string label = d + unit;
            if (bot.Damageable) label += "  |  " + bot.life + "/3";
            GunSight.Panel(new Rect(p.x-86,Screen.height-p.y-12,172,24), label + "  " + bot.State);
        }
        GunSight.Draw(cam);
        GunSight.Reload(playerGun);
    }
}
