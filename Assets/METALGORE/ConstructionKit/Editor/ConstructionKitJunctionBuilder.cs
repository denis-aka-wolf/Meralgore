using System;
using UnityEditor;
using UnityEngine;

/// <summary>Generates the v0.3 structural junction catalogue.</summary>
public static class ConstructionKitJunctionBuilder
{
    private const string Root = "Assets/METALGORE/ConstructionKit/Generated";
    private const string Prefabs = Root + "/Prefabs";
    private const string Materials = Root + "/Materials";

    private sealed class Definition
    {
        public string id;
        public Vector3 size;
        public string[] ports;
        public int shape;

        public Definition(string id, Vector3 size, int shape, params string[] ports)
        {
            this.id = id;
            this.size = size;
            this.shape = shape;
            this.ports = ports;
        }
    }

    [MenuItem("Tools/METALGORE/Construction Kit/Generate Junctions v0.3")]
    private static void GenerateMenu() => Generate();

    internal static void RebuildGeneratedAssets() => Generate(true, false);

    private static void Generate(bool forceRebuild = false, bool showDialog = true)
    {
        EnsureFolders();
        Material concrete = LoadMaterial("MKG_Concrete");
        Material steel = LoadMaterial("MKG_Steel");
        Material dark = LoadMaterial("MKG_DarkSteel");

        Definition[] definitions =
        {
            new Definition("NODE_01_T_STRUCTURAL", new Vector3(8,8,8), 0, "NORTH","SOUTH","WEST"),
            new Definition("NODE_02_X_STRUCTURAL", new Vector3(8,8,8), 1, "NORTH","SOUTH","EAST","WEST"),
            new Definition("NODE_03_CORNER_STRUCTURAL", new Vector3(8,8,8), 2, "NORTH","EAST"),
            new Definition("NODE_04_PILLAR_BEAM", new Vector3(12,8,12), 3, "NORTH","SOUTH","UP","DOWN"),
            new Definition("NODE_05_PILLAR_BASE", new Vector3(12,4,12), 4, "UP","DOWN"),
            new Definition("NODE_06_PILLAR_CAP", new Vector3(12,4,12), 5, "UP","DOWN"),
            new Definition("NODE_07_BRIDGE_TRANSITION", new Vector3(16,4,12), 6, "NORTH","SOUTH","UP","DOWN"),
            new Definition("NODE_08_PLATFORM_CANTILEVER", new Vector3(12,4,12), 7, "NORTH","SOUTH","WEST","UP","DOWN"),
            new Definition("NODE_09_BEAM_CROSS", new Vector3(12,4,12), 8, "NORTH","SOUTH","EAST","WEST"),
            new Definition("NODE_10_SHAFT_COLLAR", new Vector3(16,8,16), 9, "UP","DOWN"),
            new Definition("NODE_11_SUPPORT_TRANSFER", new Vector3(16,8,12), 10, "NORTH","SOUTH","EAST","WEST","UP","DOWN"),
            new Definition("NODE_12_EXPANSION_JOINT", new Vector3(8,4,8), 11, "NORTH","SOUTH")
        };

        int created = 0;
        int preserved = 0;
        foreach (Definition definition in definitions)
        {
            string path = Prefabs + "/" + definition.id + ".prefab";
            if (!forceRebuild && AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                preserved++;
                continue;
            }

            GameObject root = new GameObject(definition.id);
            root.AddComponent<ConstructionKitModule>().Configure(
                definition.id, "JUNCTION", "Structural connection node", definition.size, definition.ports);
            BuildGeometry(root.transform, definition, concrete, steel, dark);
            AddPorts(root.transform, definition);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("METALGORE Construction Kit v0.3: created " + created + " junctions; preserved " + preserved + " existing Prefabs.");
        if (showDialog) EditorUtility.DisplayDialog("METALGORE Construction Kit",
            "v0.3 junction catalogue complete.\nCreated: " + created + "\nPreserved: " + preserved +
            "\n\n" + Prefabs, "OK");
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/METALGORE"))
            AssetDatabase.CreateFolder("Assets", "METALGORE");
        if (!AssetDatabase.IsValidFolder("Assets/METALGORE/ConstructionKit"))
            AssetDatabase.CreateFolder("Assets/METALGORE", "ConstructionKit");
        if (!AssetDatabase.IsValidFolder(Root))
            AssetDatabase.CreateFolder("Assets/METALGORE/ConstructionKit", "Generated");
        if (!AssetDatabase.IsValidFolder(Prefabs))
            AssetDatabase.CreateFolder(Root, "Prefabs");
        if (!AssetDatabase.IsValidFolder(Materials))
            AssetDatabase.CreateFolder(Root, "Materials");
    }

    private static Material LoadMaterial(string name)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(Materials + "/" + name + ".mat");
        if (material == null)
            throw new InvalidOperationException("Missing Construction Kit material: " + name);
        return material;
    }

    private static void BuildGeometry(Transform root, Definition d, Material concrete, Material steel, Material dark)
    {
        Vector3 s = d.size;
        switch (d.shape)
        {
            case 0:
                Box(root, "Core", Vector3.zero, new Vector3(4,4,4), concrete);
                Box(root, "North_Arm", new Vector3(0,0,s.z*.25f), new Vector3(4,4,s.z*.5f), steel);
                Box(root, "South_Arm", new Vector3(0,0,-s.z*.25f), new Vector3(4,4,s.z*.5f), steel);
                Box(root, "West_Arm", new Vector3(-s.x*.25f,0,0), new Vector3(s.x*.5f,4,4), steel);
                break;
            case 1:
            case 8:
                Box(root, "Core", Vector3.zero, new Vector3(4,4,4), concrete);
                Box(root, "NorthSouth", Vector3.zero, new Vector3(4,4,s.z), steel);
                Box(root, "EastWest", Vector3.zero, new Vector3(s.x,4,4), steel);
                break;
            case 2:
                Box(root, "Core", Vector3.zero, new Vector3(4,4,4), concrete);
                Box(root, "North_Arm", new Vector3(0,0,s.z*.25f), new Vector3(4,4,s.z*.5f), steel);
                Box(root, "East_Arm", new Vector3(s.x*.25f,0,0), new Vector3(s.x*.5f,4,4), steel);
                break;
            case 3:
            case 10:
                Box(root, "Core", Vector3.zero, new Vector3(s.x*.65f,s.y*.65f,s.z*.65f), concrete);
                Box(root, "NorthSouth_Beam", Vector3.zero, new Vector3(4,4,s.z), steel);
                Box(root, "EastWest_Beam", Vector3.zero, new Vector3(s.x,4,4), steel);
                Box(root, "Vertical_Pier", new Vector3(0,-s.y*.25f,0), new Vector3(5,s.y*.5f,5), dark);
                break;
            case 4:
                Box(root, "Footing", new Vector3(0,-1,0), new Vector3(s.x,s.y*.5f,s.z), concrete);
                Box(root, "Pier_Seat", new Vector3(0,s.y*.25f,0), new Vector3(s.x*.55f,s.y*.5f,s.z*.55f), steel);
                break;
            case 5:
                Box(root, "Cap", new Vector3(0,1,0), new Vector3(s.x,s.y*.5f,s.z), concrete);
                Box(root, "Bearing", new Vector3(0,-s.y*.25f,0), new Vector3(s.x*.55f,s.y*.5f,s.z*.55f), dark);
                break;
            case 6:
                Box(root, "Transition_Core", Vector3.zero, new Vector3(s.x*.7f,s.y,s.z*.7f), concrete);
                Box(root, "Upper_Deck", new Vector3(0,s.y*.5f,0), new Vector3(s.x,s.y*.35f,s.z), steel);
                Box(root, "Bearing_L", new Vector3(-s.x*.3f,-s.y*.45f,0), new Vector3(1,s.y*.45f,s.z*.7f), dark);
                Box(root, "Bearing_R", new Vector3(s.x*.3f,-s.y*.45f,0), new Vector3(1,s.y*.45f,s.z*.7f), dark);
                break;
            case 7:
                Box(root, "Cantilever_Core", Vector3.zero, new Vector3(s.x*.65f,s.y,s.z*.65f), concrete);
                Box(root, "Deck", new Vector3(0,s.y*.5f,s.z*.25f), new Vector3(s.x,s.y*.3f,s.z*.5f), steel);
                Box(root, "Diagonal_Brace", new Vector3(-s.x*.2f,-s.y*.35f,s.z*.2f), new Vector3(1,s.y*.9f,s.z*.8f), dark);
                break;
            case 9:
                Box(root, "Shaft_Collar", Vector3.zero, s, concrete);
                Box(root, "Shaft_Opening", Vector3.zero, new Vector3(s.x*.55f,s.y*1.1f,s.z*.55f), dark);
                Box(root, "Rim_North", new Vector3(0,s.y*.6f,0), new Vector3(s.x,1,s.z*.2f), steel);
                Box(root, "Rim_South", new Vector3(0,-s.y*.6f,0), new Vector3(s.x,1,s.z*.2f), steel);
                break;
            case 11:
                Box(root, "Joint_A", new Vector3(0,0,-s.z*.22f), new Vector3(s.x,s.y,s.z*.42f), concrete);
                Box(root, "Joint_B", new Vector3(0,0,s.z*.22f), new Vector3(s.x,s.y,s.z*.42f), steel);
                Box(root, "Gap_Insert", Vector3.zero, new Vector3(s.x*.82f,s.y*.45f,.18f), dark);
                break;
        }
    }

    private static void AddPorts(Transform root, Definition d)
    {
        Vector3 s = d.size;
        foreach (string port in d.ports)
        {
            Vector3 position;
            Vector3 direction;
            Vector2 dimensions;
            switch (port)
            {
                case "NORTH": position = new Vector3(0,0,s.z*.5f); direction = Vector3.forward; dimensions = new Vector2(s.x,s.y); break;
                case "SOUTH": position = new Vector3(0,0,-s.z*.5f); direction = Vector3.back; dimensions = new Vector2(s.x,s.y); break;
                case "EAST": position = new Vector3(s.x*.5f,0,0); direction = Vector3.right; dimensions = new Vector2(s.z,s.y); break;
                case "WEST": position = new Vector3(-s.x*.5f,0,0); direction = Vector3.left; dimensions = new Vector2(s.z,s.y); break;
                case "UP": position = new Vector3(0,s.y*.5f,0); direction = Vector3.up; dimensions = new Vector2(s.x,s.z); break;
                default: position = new Vector3(0,-s.y*.5f,0); direction = Vector3.down; dimensions = new Vector2(s.x,s.z); break;
            }

            GameObject marker = new GameObject("CONNECTOR_" + port);
            marker.transform.SetParent(root, false);
            marker.transform.localPosition = position;
            marker.transform.localRotation = Quaternion.LookRotation(direction,
                direction == Vector3.up || direction == Vector3.down ? Vector3.forward : Vector3.up);
            marker.AddComponent<ConstructionKitConnector>().Configure(port, "STRUCTURAL", "RECTANGULAR", dimensions);
        }
    }

    private static void Box(Transform parent, string name, Vector3 position, Vector3 size, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}
