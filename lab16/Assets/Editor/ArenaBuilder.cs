using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Lab11;
using Lab12;

public static class ArenaBuilder
{
    const string Scene = "Assets/Scenes/Battle16.unity";
    static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + name + ".wav");
    static AudioSource Sound(GameObject go, string name, float volume, bool loop = false)
    {
        var a = go.AddComponent<AudioSource>();
        a.clip = Clip(name);
        if (!a.clip) throw new System.Exception(name);
        a.volume = volume;
        a.playOnAwake = false;
        a.loop = loop;
        a.spatialBlend = .55f;
        a.minDistance = 10;
        a.dopplerLevel = 0;
        return a;
    }

    [MenuItem("Lab 16/Собрать сцену")]
    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/выстрелы.unity");
        foreach (var target in GameObject.FindGameObjectsWithTag("goal")) Object.DestroyImmediate(target);
        foreach (var name in new[]{"Box","Wall trigger","Cylinder","Capsule","Red edge trigger","Blue edge trigger"})
            Object.DestroyImmediate(GameObject.Find(name));
        var hull = GameObject.Find("Hull");
        ValleyBuilder.Build();
        ArmorBuilder.Fit(hull);
        Camera.main.gameObject.AddComponent<AimCursor>();
        hull.tag = "Player";
        var box = hull.GetComponent<BoxCollider>();
        box.center = Vector3.up*1.3f;
        box.size = new Vector3(3.4f,2.6f,6.1f);
        var fire = hull.GetComponentInChildren<TankFireController>();
        var core = fire.shellPrefab;
        core.tag = "core";
        EditorUtility.SetDirty(core);
        var effect = core.GetComponent<ShellProjectile>().explosion1;
        var blast = effect.GetComponent<AudioSource>();
        blast.spatialBlend = .65f;
        blast.minDistance = 12;
        blast.volume = .7f;
        EditorUtility.SetDirty(blast);
        var turret = hull.transform.Find("Turret");
        turret.gameObject.AddComponent<TurretSound>().servo = Sound(turret.gameObject,"servo",0,true);
        Sound(fire.gameObject,"cannon",.8f);
        Camera.main.GetComponent<TankCamera>().target = turret;
        var copy = Object.Instantiate(hull);
        copy.name = "Enemy";
        copy.tag = "goal";
        Object.DestroyImmediate(copy.GetComponent<TankController>());
        Object.DestroyImmediate(copy.GetComponent<BombSpawner>());
        Object.DestroyImmediate(copy.GetComponentInChildren<TankFireController>());
        var ai = copy.AddComponent<Bot>();
        ai.turret = copy.transform.Find("Turret");
        ai.barrel = ai.turret.Find("Barrel");
        ai.core = core;
        ai.motor = copy.GetComponent<AudioSource>();
        ai.gun = ai.barrel.GetComponent<AudioSource>();
        ai.wreck = Clip("wreck");
        ai.explosion = effect;
        var prefab = PrefabUtility.SaveAsPrefabAsset(copy,"Assets/Prefabs/Enemy.prefab");
        Object.DestroyImmediate(copy);
        var radar = hull.AddComponent<SphereCollider>();
        radar.isTrigger = true;
        radar.radius = 30;
        var battle = new GameObject("Battle").AddComponent<Battle>();
        battle.muzzle = fire.muzzle;
        battle.victory = Clip("victory");
        battle.gameObject.AddComponent<AudioSource>().playOnAwake = false;
        var points = new Vector3[]{new Vector3(0,.47f,46),new Vector3(-28,.47f,33),new Vector3(28,.47f,33),new Vector3(-31,.47f,11)};
        battle.bots = new Bot[points.Length];
        for (int i=0;i<points.Length;i++)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = "Bot " + (i+1);
            instance.transform.SetPositionAndRotation(points[i],Quaternion.Euler(0,90,0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
            battle.bots[i] = instance.GetComponent<Bot>();
        }
        var bomb = Object.Instantiate(hull.GetComponent<BombSpawner>().prefab);
        bomb.GetComponent<BombImpact>().explosion = effect;
        Sound(bomb,"fall",.075f).playOnAwake = true;
        hull.GetComponent<BombSpawner>().prefab = PrefabUtility.SaveAsPrefabAsset(bomb,"Assets/Prefabs/Airstrike.prefab");
        Object.DestroyImmediate(bomb);

        var paint = AssetDatabase.LoadAssetAtPath<Material>("Assets/Lab12/Goalorange.mat");
        var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pad.name = "Bomb zone";
        pad.transform.position = new Vector3(9,.46f,11);
        pad.transform.localScale = new Vector3(7,.02f,6);
        pad.GetComponent<Renderer>().sharedMaterial = paint;
        Object.DestroyImmediate(pad.GetComponent<Collider>());
        foreach (float x in new[]{-13f,13f})
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Cover";
            wall.transform.position = new Vector3(x,2.45f,23);
            wall.transform.localScale = new Vector3(9,4,2);
            wall.GetComponent<Renderer>().sharedMaterial = paint;
        }
        PlayerSettings.productName = "Battle 16";
        if (!EditorSceneManager.SaveScene(scene, Scene)) throw new System.Exception(Scene);
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(Scene,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("[ARENA] saved " + Scene);
    }
}
