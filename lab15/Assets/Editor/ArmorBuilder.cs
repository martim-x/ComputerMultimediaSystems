using UnityEngine;
using UnityEditor;
using System.Linq;

public static class ArmorBuilder
{
    static Material Paint(string key, Color color, float metal, float smooth, bool lit=false)
    {
        string path = "Assets/Materials/Armor_"+key+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat)
        {
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat,path);
        }
        mat.SetColor("_BaseColor",color);
        mat.SetFloat("_Metallic",metal);
        mat.SetFloat("_Smoothness",smooth);
        if(lit)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor",color.linear*1.6f);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    public static void Fit(GameObject hull)
    {
        var olive=Paint("Olive",new Color(.43f,.46f,.28f),.17f,.26f);
        var sage=Paint("Sage",new Color(.54f,.56f,.37f),.24f,.32f);
        var steel=Paint("Steel",new Color(.22f,.24f,.25f),.55f,.42f);
        var lens=Paint("Optics",new Color(.13f,.72f,.96f),.45f,.91f,true);
        var tail=Paint("Lights",new Color(.98f,.15f,.055f),.1f,.67f,true);
        var turret=hull.transform.Find("Turret");
        var barrel=turret.Find("Barrel");
        foreach(var mesh in hull.GetComponentsInChildren<MeshRenderer>())
        {
            string n=mesh.name;
            if(n.StartsWith("Track") || n.Contains("Grille") || n.Contains("Exhaust") || n.Contains("Gun"))
                mesh.sharedMaterial=steel;
            else if(n.StartsWith("Tank_") && !n.Contains("Bore") && !n.Contains("MG_"))
                mesh.sharedMaterial=n.Contains("Hatch") ? sage : olive;
        }
        var kit=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Armor.fbx"),hull.transform,false);
        kit.transform.localRotation=Quaternion.Euler(0,180,0);
        foreach(var part in kit.GetComponentsInChildren<MeshRenderer>().ToArray())
        {
            string n=part.name;
            part.sharedMaterial=n.EndsWith("Glass") ? lens : n.EndsWith("Red") ? tail :
                n.EndsWith("Sage") ? sage : n.EndsWith("Steel") ? steel : olive;
            part.transform.SetParent(n.StartsWith("Gun_") ? barrel : n.StartsWith("Turret_") ? turret : hull.transform,true);
            if(n=="Turret_Glass") part.name="Sight";
        }
        Object.DestroyImmediate(kit);
        hull.GetComponent<Lab11.TankController>().moveSpeed = 10.5f;
        var body=hull.GetComponent<Rigidbody>();
        body.constraints=RigidbodyConstraints.None;
        body.centerOfMass=Vector3.up*.55f;
    }
}
