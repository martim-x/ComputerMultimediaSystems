using UnityEngine;

namespace Lab12
{
    static class ShellVisual
    {
        public const float Radius = .075f;
        static Mesh shell;
        static Material steel, copper, tracer;

        public static void Fit(GameObject go, Renderer visual)
        {
            if (!shell)
            {
                shell = BuildMesh();
                steel = new Material(visual.sharedMaterial) { color = new Color(.25f,.28f,.29f) };
                steel.SetFloat("_Metallic", .8f);
                copper = new Material(steel) { color = new Color(.87f,.52f,.22f) };
                tracer = new Material(steel) { color = new Color(1,.65f,.16f) };
                tracer.EnableKeyword("_EMISSION");
                tracer.SetColor("_EmissionColor", new Color(4,1.3f,.14f));
            }
            go.transform.localScale = Vector3.one;
            go.GetComponent<SphereCollider>().radius = Radius;
            go.GetComponent<MeshFilter>().sharedMesh = shell;
            visual.sharedMaterials = new[] { steel, copper, tracer };
            var trail = go.AddComponent<TrailRenderer>();
            trail.sharedMaterial = tracer;
            trail.time = .045f;
            trail.startWidth = .065f;
            trail.endWidth = 0;
            trail.minVertexDistance = .08f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static Mesh BuildMesh()
        {
            // Сечение вдоль локальной +Z: донце, ведущий поясок, корпус и нос.
            float[] z = {-.23f,-.23f,-.2f,-.17f,-.16f,-.13f,-.12f,.07f,.15f,.23f,.29f};
            float[] r = {0,.059f,.07f,.07f,Radius,Radius,.07f,.07f,.057f,.031f,0};
            const int sides = 16;
            var vertices = new Vector3[z.Length*sides];
            var faces = new[] { new System.Collections.Generic.List<int>(), new System.Collections.Generic.List<int>(), new System.Collections.Generic.List<int>() };
            for (int i=0;i<z.Length;i++) for (int j=0;j<sides;j++)
            {
                float angle = j*2*Mathf.PI/sides;
                int a = i*sides+j, b = i*sides+(j+1)%sides;
                vertices[a] = new Vector3(r[i]*Mathf.Cos(angle),r[i]*Mathf.Sin(angle),z[i]);
                if (i==0) continue;
                var group = faces[i==1 ? 2 : i>=4 && i<=6 ? 1 : 0];
                if (r[i-1]>0) group.AddRange(new[]{a-sides,b-sides,a});
                if (r[i]>0) group.AddRange(new[]{b-sides,b,a});
            }
            var mesh = new Mesh { name="Shell", vertices=vertices, subMeshCount=3 };
            for (int i=0;i<3;i++) mesh.SetTriangles(faces[i],i);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
