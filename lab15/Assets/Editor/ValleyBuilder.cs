using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class ValleyBuilder
{
    const float Size = 320;
    const string Root = "Assets/Valley/";
    static float Ramp(float a, float b, float v) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a,b,v));
    static float Road(float x, float z)
    {
        float main = x - 12*Mathf.Sin(z*.041f) - 16*Mathf.Sin(z*.076f)*Ramp(35,90,Mathf.Abs(z));
        float fork = z - 27 - 8*Mathf.Sin(x*.063f);
        return Mathf.Min(Mathf.Abs(main), Mathf.Abs(fork)*1.25f);
    }

    static float Height(float x, float z)
    {
        // Плоские огневые коридоры, подъём справа от старта, волнистые края долины.
        float edge = Mathf.Max(Mathf.Abs(x),Mathf.Abs(z-15)*.85f);
        float noise = Mathf.PerlinNoise(7+x*.019f,9+z*.019f);
        float rise = Ramp(34,53,Mathf.Abs(x)) * (1-Ramp(10,33,Mathf.Abs(z)));
        float hills = Ramp(35,83,edge) * (4+13*noise+2*Mathf.Sin(z*.12f));
        float ridge = Ramp(95,154,Mathf.Max(Mathf.Abs(x),Mathf.Abs(z))) * (16+24*noise);
        float shoulder = 2.8f * Ramp(6,16,Mathf.Abs(x)) * (1-Ramp(16,24,Mathf.Abs(x))) * (1-Ramp(1,9,Mathf.Abs(z)));
        return .45f + shoulder + rise*5 + hills + ridge;
    }

    static TerrainLayer Layer(string name, float tile)
    {
        string path = Root + name + ".terrainlayer";
        var layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
        if (!layer) { layer = new TerrainLayer(); AssetDatabase.CreateAsset(layer,path); }
        layer.diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/"+name+".jpg");
        layer.tileSize = Vector2.one*tile;
        layer.smoothness = .04f;
        EditorUtility.SetDirty(layer);
        return layer;
    }

    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Valley")) AssetDatabase.CreateFolder("Assets","Valley");
        var terrain = Terrain.activeTerrain;
        var data = AssetDatabase.LoadAssetAtPath<TerrainData>(Root+"Valley.asset");
        if (!data) { data = new TerrainData(); AssetDatabase.CreateAsset(data,Root+"Valley.asset"); }
        data.heightmapResolution = 513;
        data.size = new Vector3(Size,70,Size);
        var h = new float[513,513];
        for (int j=0;j<=512;j++) for(int i=0;i<=512;i++)
            h[j,i] = Height((i-256)*Size/512,(j-256)*Size/512)/70;
        data.SetHeights(0,0,h);
        data.terrainLayers = new[]{Layer("leafy_grass",5), Layer("rocky_trail",4),
            Layer("grass_path_2",6),Layer("aerial_grass_rock",17)};
        data.alphamapResolution = 512;
        var map = new float[512,512,4];
        var blades = new int[512,512];
        for(int j=0;j<512;j++) for(int i=0;i<512;i++)
        {
            float x=(i-255.5f)*Size/512, z=(j-255.5f)*Size/512;
            float d=Road(x,z);
            float noise=Mathf.PerlinNoise(x*.21f+80,z*.21f+33);
            float track=(1-Ramp(2.7f,4.2f,d+noise))*(.45f+.55f*(1-Ramp(.3f,1.15f,Mathf.Abs(d-1.42f))));
            float field=Ramp(2.6f,5.5f,d+noise);
            float rock=field*Ramp(5,24,Height(x,z))*.87f;
            map[j,i,0]=field-rock;
            map[j,i,1]=track*(1-field);
            map[j,i,2]=(1-track)*(1-field);
            map[j,i,3]=rock;
            if(field>.9f && rock<.6f && noise>.29f && !(Mathf.Abs(x-9)<3.8f && Mathf.Abs(z-11)<3.3f))
                blades[j,i]=noise>.6f ? 3 : 1;
        }
        data.SetAlphamaps(0,0,map);
        data.SetDetailResolution(512,16);
        data.detailPrototypes = new[]{new DetailPrototype {
            prototypeTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/grass_blade.png"),
            renderMode=DetailRenderMode.GrassBillboard, minHeight=.18f,maxHeight=.52f,
            minWidth=.43f,maxWidth=.85f,noiseSpread=.38f,
            healthyColor=new Color(.8f,.93f,.58f),dryColor=new Color(.95f,.82f,.47f) }};
        data.SetDetailLayer(0,0,0,blades);
        var tree = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tree_Lab7.prefab");
        data.treePrototypes = new[]{new TreePrototype{prefab=tree}};
        var grove = new List<TreeInstance>();
        var rng = new System.Random(271);
        for (int i=0;i<1500;i++)
        {
            float u=(float)rng.NextDouble(),v=(float)rng.NextDouble();
            float x=(u-.5f)*Size,z=(v-.5f)*Size;
            bool firingLane = Mathf.Abs(x)<36 && z>-19 && z<52;
            bool pocket = Mathf.Abs(Mathf.Abs(x)-17)<5 && z>19 && z<49;
            if ((firingLane && !pocket) || Road(x,z)<6 ||
                (Mathf.Abs(z)<6 && Mathf.Abs(x)<56) || Mathf.PerlinNoise(42+x*.043f,11+z*.043f)<.46f) continue;
            float scale=.82f+(float)rng.NextDouble()*.93f;
            grove.Add(new TreeInstance { position=new Vector3(u,0,v),widthScale=scale,heightScale=scale,
                color=Color.white,lightmapColor=Color.white,rotation=(float)rng.NextDouble()*6.28f });
        }
        data.SetTreeInstances(grove.ToArray(),true);
        data.RefreshPrototypes();
        terrain.transform.position = new Vector3(-Size/2,0,-Size/2);
        terrain.terrainData=data;
        terrain.GetComponent<TerrainCollider>().terrainData=data;
        terrain.drawTreesAndFoliage=true;
        terrain.detailObjectDistance=65;
        terrain.detailObjectDensity=1;
        terrain.treeDistance=330;
        terrain.treeBillboardDistance=320;
        terrain.basemapDistance=250;
        terrain.Flush();
        EditorUtility.SetDirty(data);
        var sun=GameObject.Find("Sun").GetComponent<Light>();
        sun.transform.rotation=Quaternion.Euler(44,32,0);
        sun.intensity=1.65f;
        sun.shadows=LightShadows.Soft;
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=60;
        RenderSettings.fogEndDistance=225;
        RenderSettings.fogColor=new Color(.72f,.81f,.86f);
        Debug.Log($"[VALLEY] {grove.Count} trees");
    }
}
