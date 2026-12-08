using System.IO;
using System.Linq;
using Lab11;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Lab11Arena
{
    const string ScenePath = "Assets/Scenes/Управление танком.unity";
    const string TerrainPath = "Assets/ArenaTerrain.asset";

    [MenuItem("Lab11/Собрать сцену")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Prefabs");
        AssetDatabase.Refresh();
        var data = AssetDatabase.LoadAssetAtPath<TerrainData>(TerrainPath);
        if (!data) { data = new TerrainData(); AssetDatabase.CreateAsset(data, TerrainPath); }
        data.heightmapResolution = 129;
        data.size = new Vector3(100, 18, 110);
        var height = new float[129,129];
        for (int z=0;z<129;z++) for (int x=0;x<129;x++)
        {
            float u=x/128f, v=z/128f;
            float edge=Mathf.Max(Mathf.Abs(u-.5f), Mathf.Abs(v-.5f));
            height[z,x]=.025f+Mathf.SmoothStep(0,1,Mathf.InverseLerp(.34f,.48f,edge))*(.36f+.34f*Mathf.PerlinNoise(u*8,v*8));
        }
        data.SetHeights(0,0,height);
        var layer=AssetDatabase.LoadAssetAtPath<TerrainLayer>("Assets/ArenaGround.terrainlayer");
        if (!layer) { layer=new TerrainLayer(); AssetDatabase.CreateAsset(layer,"Assets/ArenaGround.terrainlayer"); }
        var ground=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Models/Textures/tank_camo.png");
        layer.diffuseTexture=ground; layer.tileSize=new Vector2(18,18); data.terrainLayers=new[]{layer};
        EditorUtility.SetDirty(layer); EditorUtility.SetDirty(data);
        var terrain=Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();
        terrain.name="Terrain"; terrain.transform.position=new Vector3(-50,0,-40);
        var terrainMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Terrain_Lab7.mat");
        if (terrainMat) terrain.materialTemplate=terrainMat;

        var hull=new GameObject("Hull");
        hull.transform.position=new Vector3(0,.47f,0);
        var turret=Child(hull.transform,"Turret",new Vector3(0,1.88f,-.2f));
        var barrel=Child(turret,"Barrel",new Vector3(0,.317f,1.36f));
        Child(barrel,"Muzzle",new Vector3(0,0,3.04f));
        var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/tank.fbx");
        var visual=(GameObject)PrefabUtility.InstantiatePrefab(model,scene);
        PrefabUtility.UnpackPrefabInstance(visual,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        visual.transform.SetParent(hull.transform,false);
        visual.transform.localRotation=Quaternion.Euler(0,180,0);
        visual.transform.localPosition=new Vector3(0,-.000f,0);
        foreach(var c in visual.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        foreach(var mesh in visual.transform.Cast<Transform>().ToArray())
        {
            string n=mesh.name;
            if(n.StartsWith("Tank_Gun")||n.StartsWith("Tank_Muzzle")||n=="Tank_BoreHole"||n=="Tank_Mantlet") mesh.SetParent(barrel,true);
            else if(n.StartsWith("Tank_Turret")||n.StartsWith("Tank_Antenna")||n.StartsWith("Tank_Cupola")||n.StartsWith("Tank_MG_")||n=="Tank_HatchHandle"||n=="Tank_LoaderHatch") mesh.SetParent(turret,true);
        }
        var body=hull.AddComponent<Rigidbody>(); body.mass=1000; body.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ; body.interpolation=RigidbodyInterpolation.Interpolate;
        var hullCollider=hull.AddComponent<BoxCollider>(); hullCollider.center=new Vector3(0,.9f,0); hullCollider.size=new Vector3(3.4f,1.8f,6.1f);
        var driver=hull.AddComponent<TankController>(); driver.turret=turret; driver.barrel=barrel;
        var engine=hull.AddComponent<AudioSource>(); engine.clip=Clip("engine"); engine.loop=true; engine.playOnAwake=false; engine.spatialBlend=.25f; engine.volume=.36f;

        var capsule=Prop(PrimitiveType.Capsule,"Bomb",Vector3.zero,new Vector3(.38f,.46f,.38f),"M_RubberOrange");
        capsule.GetComponent<Rigidbody>().collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        capsule.AddComponent<BombImpact>().impact=Clip("impact");
        var bomb=PrefabUtility.SaveAsPrefabAsset(capsule,"Assets/Prefabs/Bomb.prefab"); Object.DestroyImmediate(capsule);
        hull.AddComponent<BombSpawner>().prefab=bomb;

        var wall=Prop(PrimitiveType.Cube,"Box",new Vector3(0,2.4f,28),new Vector3(8,3.9f,.65f),"M_MetalRed").GetComponent<Rigidbody>();
        wall.isKinematic=true;
        Prop(PrimitiveType.Cylinder,"Cylinder",new Vector3(-7,1.95f,28),new Vector3(1.7f,1.5f,1.7f),"M_MetalBlue");
        Prop(PrimitiveType.Capsule,"Capsule",new Vector3(7,2.2f,28),new Vector3(1.5f,1.75f,1.5f),"M_RubberOrange");
        Zone("Wall trigger",new Vector3(0,1.6f,22),new Vector3(9,3,4)).AddComponent<WallSpinner>().wall=wall;
        for(int i=0;i<2;i++)
        {
            float x=i==0?-29:29; string label=i==0?"Red":"Blue";
            var lamp=new GameObject(label+" Point Light").AddComponent<Light>();
            lamp.transform.position=new Vector3(x,5,11); lamp.type=LightType.Point; lamp.range=100; lamp.color=i==0?Color.red:Color.blue; lamp.intensity=0;
            Zone(label+" edge trigger",new Vector3(x,2,11),new Vector3(5,5,40)).AddComponent<EdgeFlash>().lamp=lamp;
        }
        var music=new GameObject("Background ambience").AddComponent<AudioSource>(); music.clip=Clip("ambience"); music.loop=true; music.playOnAwake=true; music.volume=.22f;
        var sun=new GameObject("Sun").AddComponent<Light>(); sun.type=LightType.Directional; sun.intensity=1.35f; sun.transform.rotation=Quaternion.Euler(48,-35,0);
        var cam=new GameObject("Main Camera").AddComponent<Camera>(); cam.tag="MainCamera"; cam.gameObject.AddComponent<AudioListener>();
        cam.transform.position=new Vector3(0,7,-13); cam.transform.LookAt(new Vector3(0,1,6));
        cam.gameObject.AddComponent<TankCamera>().target=hull.transform;
        if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new System.InvalidOperationException("Could not save lab11 scene");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("[LAB11] Scene saved");
    }

    static Transform Child(Transform parent,string name,Vector3 position)
    { var t=new GameObject(name).transform; t.SetParent(parent,false); t.localPosition=position; return t; }
    static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/{name}.wav");
    static GameObject Prop(PrimitiveType type,string name,Vector3 position,Vector3 scale,string material)
    {
        var go=GameObject.CreatePrimitive(type); go.name=name; go.transform.position=position; go.transform.localScale=scale;
        var mat=AssetDatabase.LoadAssetAtPath<Material>($"Assets/Materials/{material}.mat"); if(mat) go.GetComponent<Renderer>().sharedMaterial=mat;
        go.AddComponent<Rigidbody>(); return go;
    }
    static GameObject Zone(string name,Vector3 position,Vector3 size)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.position=position; go.transform.localScale=size;
        go.GetComponent<MeshRenderer>().enabled=false; go.GetComponent<BoxCollider>().isTrigger=true; return go;
    }
}
