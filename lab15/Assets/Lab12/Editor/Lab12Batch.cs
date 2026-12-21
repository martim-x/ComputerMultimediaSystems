using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab12.Editor
{
    public static class Lab12Batch
    {
        private const string Root = "Assets/Lab12";
        private const string ScenePath = "Assets/Scenes/выстрелы.unity";
        private const string ShellPath = Root + "/Prefabs/core.prefab";
        private const string ExplosionPath = Root + "/Prefabs/explosion1.prefab";

        // Parent imports the Lab 11 Assets copy first, then invokes this hook.
        public static void BuildAllBatch()
        {
            EnsureAssets();
            string basePath = "Assets/Scenes/Управление танком.unity";
            Scene scene = EditorSceneManager.OpenScene(basePath, OpenSceneMode.Single);
            AttachToCopiedScene(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new System.Exception("Cannot save " + ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[LAB12] Scene saved");
        }

        [MenuItem("Lab 12/Build copied Lab 11 scene")]
        public static void BuildAllBatchMenu() { BuildAllBatch(); }

        public static void RunMechanicsBatch()
        {
            EnsureAssets();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject launcher = new GameObject("Test launcher");
            launcher.transform.position = new Vector3(3, 0, 0);
            launcher.transform.rotation = Quaternion.Euler(0, 90, 0);
            GameObject muzzle = new GameObject("Muzzle"); muzzle.transform.SetParent(launcher.transform, false); muzzle.transform.localPosition = new Vector3(0, 0, 2);
            TankFireController fire = launcher.AddComponent<TankFireController>(); fire.muzzle = muzzle.transform; fire.shellPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ShellPath);
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Cube); target.name = "Pushable goal"; target.tag = "goal"; target.transform.position = new Vector3(6, 0, 2);
            Rigidbody targetBody = target.AddComponent<Rigidbody>(); targetBody.mass = 2;
            GameObject shell = fire.Fire();
            if (shell == null || Vector3.Distance(shell.transform.position, muzzle.transform.position) > 0.001f || Vector3.Dot(shell.transform.forward, muzzle.transform.forward) < 0.999f) throw new System.Exception("Rotated muzzle spawn test failed");
            if (shell.GetComponent<Rigidbody>() == null || !shell.GetComponent<Rigidbody>().isKinematic) throw new System.Exception("Shell Rigidbody must be kinematic");
            if (shell.GetComponent<Collider>() == null || shell.GetComponent<Renderer>() == null) throw new System.Exception("Shell collider/visual missing");
            Debug.Log("LAB12_FIXTURE_PASS spawn offset/rotation, kinematic projectile, real colliders, dynamic goal");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static void AttachToCopiedScene(Scene scene)
        {
            GameObject hull = GameObject.Find("Hull");
            if (hull == null) throw new System.Exception("Lab11 scene missing Hull");
            Transform muzzle = hull.transform.Find("Turret/Barrel/Muzzle");
            if (muzzle == null) throw new System.Exception("Expected direct chain Hull/Turret/Barrel/Muzzle");
            EnsureGoalTag();
            GameObject shell = CreateShellPrefab();
            TankFireController controller = muzzle.parent.gameObject.AddComponent<TankFireController>();
            controller.muzzle = muzzle; controller.shellPrefab = shell; controller.muzzleOffset = 0f;
            var positions = new[] { new Vector3(0,1.9f,15), new Vector3(-6,1.9f,18), new Vector3(6,1.9f,18) };
            for (int i=0;i<positions.Length;i++)
            {
                var target=GameObject.CreatePrimitive(PrimitiveType.Cube);
                target.name=$"Goal {i+1}"; target.tag="goal"; target.transform.position=positions[i];
                target.transform.localScale=new Vector3(2f,2.9f,1.2f);
                target.GetComponent<Renderer>().sharedMaterial=MakeMaterial("Goal orange",new Color(1f,.45f,.13f));
                target.AddComponent<Rigidbody>().mass=2f;
            }
            foreach (Vector3 p in new[] { new Vector3(10,.5f,31), new Vector3(-11,.5f,28), new Vector3(14,.5f,15) })
            {
                var plume=new GameObject("Dust plume"); plume.transform.position=p;
                plume.transform.rotation=Quaternion.Euler(-90,0,0);
                var system=plume.AddComponent<ParticleSystem>(); var main=system.main;
                main.loop=true; main.startColor=new Color(.64f,.51f,.35f,.48f); main.startLifetime=3f;
                main.startSpeed=1.6f; main.startSize=new ParticleSystem.MinMaxCurve(.25f,.82f);
                var emission=system.emission; emission.rateOverTime=9f;
                system.GetComponent<ParticleSystemRenderer>().sharedMaterial=ParticleMaterial();
            }
        }
        private static void EnsureAssets()
        {
            foreach (string p in new[] { "Assets/Lab12", "Assets/Lab12/Prefabs", "Assets/Lab12/Tests", "Assets/Scenes" }) if (!AssetDatabase.IsValidFolder(p)) { string parent = Path.GetDirectoryName(p).Replace("\\", "/"); AssetDatabase.CreateFolder(parent, Path.GetFileName(p)); }
            EnsureGoalTag();
            CreateShellPrefab(); CreateExplosionPrefab();
        }
        private static void EnsureGoalTag()
        {
            var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = so.FindProperty("tags");
            for (int i = 0; i < tags.arraySize; i++) if (tags.GetArrayElementAtIndex(i).stringValue == "goal") return;
            tags.InsertArrayElementAtIndex(tags.arraySize); tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = "goal"; so.ApplyModifiedProperties();
        }
        private static GameObject CreateShellPrefab()
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(ShellPath); if (existing != null) return existing;
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere); go.name = "core"; go.transform.localScale = Vector3.one * 0.35f;
            go.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Shell blue", new Color(0.1f, 0.65f, 1f));
            Rigidbody rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            ShellProjectile projectile = go.AddComponent<ShellProjectile>(); projectile.explosion1 = CreateExplosionPrefab();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, ShellPath); Object.DestroyImmediate(go); return prefab;
        }
        private static GameObject CreateExplosionPrefab()
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(ExplosionPath);
            if (existing != null)
            {
                var contents=PrefabUtility.LoadPrefabContents(ExplosionPath);
                contents.GetComponent<ParticleSystemRenderer>().sharedMaterial=ParticleMaterial();
                PrefabUtility.SaveAsPrefabAsset(contents,ExplosionPath);
                PrefabUtility.UnloadPrefabContents(contents);
                return AssetDatabase.LoadAssetAtPath<GameObject>(ExplosionPath);
            }
            GameObject go = new GameObject("explosion1");
            ParticleSystem ps = go.AddComponent<ParticleSystem>(); var main = ps.main; main.duration = 0.8f; main.startLifetime = 0.65f; main.startSpeed = 4; main.startSize = 0.45f; main.startColor = new Color(1f, 0.35f, 0.05f); main.loop = false;
            var emission = ps.emission; emission.rateOverTime = 0; emission.SetBursts(new[] { new ParticleSystem.Burst(0, 36) });
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=ParticleMaterial();
            AudioSource audio = go.AddComponent<AudioSource>();
            audio.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/explosion.wav");
            audio.playOnAwake = true;
            audio.spatialBlend = 1f;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, ExplosionPath); Object.DestroyImmediate(go); return prefab;
        }
        private static Material ParticleMaterial()
        {
            const string path=Root+"/Particles.mat";
            var existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing) return existing;
            var material=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            material.SetFloat("_Surface",1); material.SetFloat("_SrcBlend",5); material.SetFloat("_DstBlend",10);
            material.SetFloat("_ZWrite",0); material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue=3000;
            AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Material MakeMaterial(string name, Color color)
        {
            string path = Root + "/" + name.Replace(" ", "") + ".mat"; Material m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m != null) return m;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit"); if (shader == null) shader = Shader.Find("Standard"); m = new Material(shader); m.color = color; AssetDatabase.CreateAsset(m, path); return m;
        }
    }
}
