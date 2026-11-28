using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Builds reusable greybox module Prefabs and a sample arena assembly.</summary>
public sealed class ConstructionKitGreyboxBuilder : EditorWindow
{
    private const string Root = "Assets/METALGORE/ConstructionKit/Generated";
    private const string Materials = Root + "/Materials";
    private const string Prefabs = Root + "/Prefabs";
    private const string Assemblies = Root + "/Assemblies";
    private static readonly string[] Connectors = { "NORTH", "SOUTH", "EAST", "WEST", "UP", "DOWN" };

    private enum Shape { Floor, Monolith, Support, Bridge, Platform, Ramp, Industrial, Railing, Light }

    private sealed class Module
    {
        public string id, family, description;
        public Vector3 size;
        public Shape shape;
        public int variant;
        public Module(string id, string family, string description, Vector3 size, Shape shape, int variant)
        { this.id=id; this.family=family; this.description=description; this.size=size; this.shape=shape; this.variant=variant; }
    }

    private Material steel, darkSteel, concrete, whiteGlow, redGlow;

    [MenuItem("Tools/METALGORE/Construction Kit/Greybox Builder")]
    private static void Open() => GetWindow<ConstructionKitGreyboxBuilder>("METALGORE Kit");

    [MenuItem("Tools/METALGORE/Construction Kit/Generate v0.1 Prefabs")]
    private static void GenerateMenu() => Generate();

    private void OnGUI()
    {
        EditorGUILayout.LabelField("METALGORE Construction Kit v0.1", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Creates 24 reusable greybox Prefabs, shared materials and an Arena_Greybox_Preview assembly. Existing generated assets with matching names are replaced.", MessageType.Info);
        if (GUILayout.Button("Generate 24 Modules + Arena Preview", GUILayout.Height(36))) Generate();
        EditorGUILayout.LabelField("Output", Root);
    }

    private static List<Module> Definitions() => new List<Module>
    {
        new Module("FLOOR_01_SOLID","FLOOR","Large structural floor plate",new Vector3(16,.6f,16),Shape.Floor,0),
        new Module("FLOOR_02_SEAMED","FLOOR","Panel with recessed structural seams",new Vector3(16,.6f,16),Shape.Floor,1),
        new Module("FLOOR_03_HATCH","FLOOR","Heavy service hatch",new Vector3(16,.6f,16),Shape.Floor,2),
        new Module("FLOOR_04_GRATE","FLOOR","Broad drainage grille",new Vector3(16,.6f,16),Shape.Floor,3),
        new Module("MONOLITH_01_WIDE","MONOLITH","Wide monumental tower",new Vector3(18,72,18),Shape.Monolith,0),
        new Module("MONOLITH_02_SLENDER","MONOLITH","Tall narrow vertical pier",new Vector3(12,96,12),Shape.Monolith,1),
        new Module("MONOLITH_03_SHAFT","MONOLITH","Heavy infrastructure shaft",new Vector3(24,84,24),Shape.Monolith,2),
        new Module("MONOLITH_04_COMPOSITE","MONOLITH","Stepped composite tower",new Vector3(28,88,22),Shape.Monolith,3),
        new Module("SUPPORT_01_PILLAR","SUPPORT","Load-bearing pillar with broad foot",new Vector3(12,32,12),Shape.Support,0),
        new Module("SUPPORT_02_BEAM","SUPPORT","Wide structural crossbeam",new Vector3(32,4,6),Shape.Support,1),
        new Module("SUPPORT_03_TRUSS","SUPPORT","Deep industrial transfer truss",new Vector3(32,8,8),Shape.Support,2),
        new Module("BRIDGE_01_SPAN","BRIDGE","Wide straight elevated bridge",new Vector3(48,3,16),Shape.Bridge,0),
        new Module("BRIDGE_02_GANTRY","BRIDGE","Heavy elevated transit gantry",new Vector3(48,4,20),Shape.Bridge,1),
        new Module("BRIDGE_03_CROSSING","BRIDGE","Wide crossing bridge segment",new Vector3(32,3,32),Shape.Bridge,2),
        new Module("PLATFORM_01_DECK","PLATFORM","Large open elevated platform",new Vector3(32,3,24),Shape.Platform,0),
        new Module("PLATFORM_02_CANTILEVER","PLATFORM","Heavy cantilever platform",new Vector3(24,3,20),Shape.Platform,1),
        new Module("RAMP_01_WIDE","RAMP","Broad accessible industrial ramp",new Vector3(28,8,18),Shape.Ramp,0),
        new Module("INDUSTRIAL_01_SERVICE","INDUSTRIAL","Low rectangular service block",new Vector3(12,6,10),Shape.Industrial,0),
        new Module("INDUSTRIAL_02_MACHINE","INDUSTRIAL","Large machinery housing",new Vector3(20,12,16),Shape.Industrial,1),
        new Module("INDUSTRIAL_03_CONTAINER","INDUSTRIAL","Heavy logistics container",new Vector3(16,8,12),Shape.Industrial,2),
        new Module("RAILING_01_STRAIGHT","RAILING","Straight protective barrier",new Vector3(16,3.2f,1.2f),Shape.Railing,0),
        new Module("RAILING_02_CORNER","RAILING","Corner protective barrier",new Vector3(16,3.2f,16),Shape.Railing,1),
        new Module("LIGHT_01_LINEAR","LIGHTING","Cold white linear industrial light",new Vector3(8,.35f,.5f),Shape.Light,0),
        new Module("LIGHT_02_WARNING","LIGHTING","Red warning light strip",new Vector3(4,.35f,.5f),Shape.Light,1)
    };

    internal static void RebuildGeneratedAssets() => Generate(false);

    private static void Generate(bool showDialog = true)
    {
        Folder("Assets","METALGORE"); Folder("Assets/METALGORE","ConstructionKit");
        Folder("Assets/METALGORE/ConstructionKit","Generated");
        Folder(Root,"Materials"); Folder(Root,"Prefabs"); Folder(Root,"Assemblies");
        var builder=CreateInstance<ConstructionKitGreyboxBuilder>();
        builder.MakeMaterials();
        List<Module> modules=Definitions();
        foreach(Module module in modules) builder.MakePrefab(module);
        builder.MakePreview();
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        DestroyImmediate(builder);
        Debug.Log($"METALGORE Construction Kit: generated {modules.Count} module Prefabs and Arena_Greybox_Preview.");
        if(showDialog) EditorUtility.DisplayDialog("METALGORE Kit",$"Generated {modules.Count} modules and Arena_Greybox_Preview.\n\n{Root}","OK");
    }

    private static void Folder(string parent,string child)
    { if(!AssetDatabase.IsValidFolder(parent+"/"+child)) AssetDatabase.CreateFolder(parent,child); }

    private void MakeMaterials()
    {
        steel=Mat("MKG_Steel",new Color32(48,54,58,255),.72f,.58f,false);
        darkSteel=Mat("MKG_DarkSteel",new Color32(23,26,29,255),.68f,.42f,false);
        concrete=Mat("MKG_Concrete",new Color32(85,91,93,255),.22f,.28f,false);
        whiteGlow=Mat("MKG_ColdWhiteGlow",new Color(.78f,.84f,.86f),0,.3f,true);
        redGlow=Mat("MKG_RedWarningGlow",new Color(.85f,.045f,.055f),0,.3f,true);
    }

    private static Material Mat(string name,Color color,float metallic,float smoothness,bool emission)
    {
        string path=Materials+"/"+name+".mat";
        Material m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Standard");
            if(shader==null) throw new InvalidOperationException("URP/Lit and Standard shaders were not found.");
            m=new Material(shader); AssetDatabase.CreateAsset(m,path);
        }
        if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor",color);
        if(m.HasProperty("_Color")) m.SetColor("_Color",color);
        if(m.HasProperty("_Metallic")) m.SetFloat("_Metallic",metallic);
        if(m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness",smoothness);
        if(emission){m.EnableKeyword("_EMISSION");if(m.HasProperty("_EmissionColor"))m.SetColor("_EmissionColor",color*1.8f);}
        EditorUtility.SetDirty(m); return m;
    }

    private void MakePrefab(Module d)
    {
        GameObject root=new GameObject(d.id);
        ConstructionKitModule data=root.AddComponent<ConstructionKitModule>();
        data.Configure(d.id,d.family,d.description,d.size,Connectors);
        Build(root.transform,d);
        AddConnectors(root.transform,d.size,d.family);
        PrefabUtility.SaveAsPrefabAsset(root,Prefabs+"/"+d.id+".prefab");
        DestroyImmediate(root);
    }

    private void Build(Transform root,Module d)
    {
        Vector3 s=d.size;
        switch(d.shape)
        {
            case Shape.Floor:
                Box(root,"Plate",new Vector3(0,-.15f,0),s,steel);
                if(d.variant==1){Box(root,"Seam_X",new Vector3(0,.17f,0),new Vector3(.12f,.025f,15.6f),darkSteel,false);Box(root,"Seam_Z",new Vector3(0,.17f,0),new Vector3(15.6f,.025f,.12f),darkSteel,false);}
                if(d.variant==2){Box(root,"Hatch_Frame",new Vector3(0,.2f,0),new Vector3(6,.08f,6),darkSteel,false);Box(root,"Hatch_Plate",new Vector3(0,.27f,0),new Vector3(5.4f,.12f,5.4f),concrete);for(int i=-2;i<=2;i++)Box(root,"Hatch_Rib_"+i,new Vector3(i*.85f,.35f,0),new Vector3(.12f,.08f,4.8f),steel,false);}
                if(d.variant==3){Box(root,"Grate_Recess",new Vector3(0,.18f,0),new Vector3(12,.04f,3),darkSteel,false);for(int i=-5;i<=5;i++)Box(root,"Grate_Bar_"+i,new Vector3(i*.95f,.23f,0),new Vector3(.16f,.08f,3),concrete,false);}
                break;
            case Shape.Monolith:
                Box(root,"Tower_Core",new Vector3(0,s.y/2,0),s,darkSteel);
                Box(root,"Tower_Base",new Vector3(0,2,0),new Vector3(s.x*1.35f,4,s.z*1.35f),concrete);
                Box(root,"Tower_Cap",new Vector3(0,s.y-2,0),new Vector3(s.x*1.18f,4,s.z*1.18f),steel);
                if(d.variant==0||d.variant==3){Box(root,"Front_Face",new Vector3(0,s.y*.52f,-s.z*.51f),new Vector3(s.x*.52f,s.y*.62f,.28f),concrete,false);Box(root,"Light_Spine",new Vector3(s.x*.32f,s.y*.52f,-s.z*.67f),new Vector3(.28f,s.y*.48f,.12f),whiteGlow,false);}
                if(d.variant==2)Box(root,"Upper_Mass",new Vector3(0,s.y*.78f,0),new Vector3(s.x*1.28f,s.y*.18f,s.z*1.28f),concrete);
                if(d.variant==3)Box(root,"Offset_Block",new Vector3(s.x*.35f,s.y*.72f,0),new Vector3(s.x*.58f,s.y*.42f,s.z*.72f),concrete);
                break;
            case Shape.Support:
                if(d.variant==0){Box(root,"Pillar_Shaft",new Vector3(0,s.y/2,0),s,concrete);Box(root,"Pillar_Foot",new Vector3(0,1,0),new Vector3(s.x*1.6f,2,s.z*1.6f),darkSteel);Box(root,"Pillar_Cap",new Vector3(0,s.y-1,0),new Vector3(s.x*1.35f,2,s.z*1.35f),steel);}
                else{Box(root,"Main_Beam",Vector3.zero,s,concrete);Box(root,"Lower_Flange",new Vector3(0,-s.y*.62f,0),new Vector3(s.x,s.y*.22f,s.z*1.18f),darkSteel);if(d.variant==2)for(int i=-3;i<=3;i++)Box(root,"Web_"+i,new Vector3(i*4,0,0),new Vector3(.55f,s.y*.9f,s.z*1.05f),steel,false);}
                break;
            case Shape.Bridge:
                Box(root,"Deck",new Vector3(0,-.7f,0),new Vector3(s.x,1.4f,s.z),steel);
                Box(root,"Underside",new Vector3(0,-1.65f,0),new Vector3(s.x*.94f,.6f,s.z*.92f),darkSteel);
                Box(root,"Girder_L",new Vector3(0,.35f,-s.z*.43f),new Vector3(s.x,1.2f,.7f),concrete);
                Box(root,"Girder_R",new Vector3(0,.35f,s.z*.43f),new Vector3(s.x,1.2f,.7f),concrete);
                if(d.variant!=2){Box(root,"Rail_L",new Vector3(0,1.65f,-s.z*.48f),new Vector3(s.x,.18f,.18f),darkSteel,false);Box(root,"Rail_R",new Vector3(0,1.65f,s.z*.48f),new Vector3(s.x,.18f,.18f),darkSteel,false);}
                if(d.variant==1)for(int i=-3;i<=3;i++)Box(root,"Crossmember_"+i,new Vector3(i*6,-2.2f,0),new Vector3(.65f,1.2f,s.z),concrete);
                break;
            case Shape.Platform:
                Box(root,"Deck",new Vector3(0,-.8f,0),new Vector3(s.x,1.6f,s.z),steel);
                Box(root,"Underside",new Vector3(0,-2.1f,0),new Vector3(s.x*.9f,1,s.z*.9f),darkSteel);
                if(d.variant==0){Box(root,"Support_L",new Vector3(-s.x*.36f,-s.y*2,0),new Vector3(2,s.y*2.8f,2),concrete);Box(root,"Support_R",new Vector3(s.x*.36f,-s.y*2,0),new Vector3(2,s.y*2.8f,2),concrete);}
                else Box(root,"Cantilever_Rib",new Vector3(0,-3,s.z*.25f),new Vector3(s.x*.72f,2,s.z*.35f),concrete);
                break;
            case Shape.Ramp:
                GameObject surface=Box(root,"Ramp_Surface",new Vector3(0,0,0),new Vector3(s.x,1.2f,s.z),steel);
                surface.transform.localRotation=Quaternion.Euler(-16,0,0);
                GameObject support=Box(root,"Ramp_Support",new Vector3(0,-s.y*.35f,0),new Vector3(s.x*.92f,s.y*.55f,s.z*.88f),darkSteel);
                support.transform.localRotation=Quaternion.Euler(-16,0,0);
                Box(root,"Ramp_Edge_L",new Vector3(-s.x*.48f,.8f,0),new Vector3(.45f,1.2f,s.z),concrete,false);
                Box(root,"Ramp_Edge_R",new Vector3(s.x*.48f,.8f,0),new Vector3(.45f,1.2f,s.z),concrete,false);
                break;
            case Shape.Industrial:
                Box(root,"Housing",new Vector3(0,s.y/2,0),s,darkSteel);
                Box(root,"Front_Panel",new Vector3(0,s.y*.52f,-s.z*.51f),new Vector3(s.x*.72f,s.y*.62f,.18f),concrete,false);
                Box(root,"Top_Ridge",new Vector3(0,s.y+.35f,0),new Vector3(s.x*.8f,.7f,s.z*.8f),steel,false);
                if(d.variant==1)for(int i=-2;i<=2;i++)Box(root,"Cooling_Rib_"+i,new Vector3(i*2.2f,s.y*.5f,s.z*.52f),new Vector3(.55f,s.y*.72f,.5f),steel,false);
                if(d.variant==2)for(int i=-2;i<=2;i++)Box(root,"Container_Rib_"+i,new Vector3(i*2.2f,s.y*.5f,-s.z*.58f),new Vector3(.14f,s.y*.78f,.14f),steel,false);
                break;
            case Shape.Railing:
                if(d.variant==0){Box(root,"Lower_Rail",new Vector3(0,.55f,0),new Vector3(s.x,.22f,.22f),darkSteel);Box(root,"Upper_Rail",new Vector3(0,1.55f,0),new Vector3(s.x,.28f,.28f),concrete);for(int i=-4;i<=4;i++)Box(root,"Post_"+i,new Vector3(i*2,1.55f,0),new Vector3(.28f,3.1f,.28f),steel);}
                else{Box(root,"Rail_North",new Vector3(0,1.55f,-s.z*.46f),new Vector3(s.x,.28f,.28f),concrete);Box(root,"Rail_East",new Vector3(s.x*.46f,1.55f,0),new Vector3(.28f,3.1f,s.z),concrete);for(int i=-4;i<=4;i++){Box(root,"North_Post_"+i,new Vector3(i*2,1.55f,-s.z*.46f),new Vector3(.28f,3.1f,.28f),steel);Box(root,"East_Post_"+i,new Vector3(s.x*.46f,1.55f,i*2),new Vector3(.28f,3.1f,.28f),steel);}}
                break;
            case Shape.Light:
                Box(root,"Housing",Vector3.zero,s,darkSteel,false);
                Box(root,"Emissive_Core",new Vector3(0,0,-s.z*.55f),new Vector3(s.x*.86f,s.y*.42f,.08f),d.variant==0?whiteGlow:redGlow,false);
                break;
        }
    }

    private static GameObject Box(Transform parent,string name,Vector3 position,Vector3 size,Material material,bool collider=true)
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=size;
        go.GetComponent<MeshRenderer>().sharedMaterial=material;
        if(!collider)DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static void AddConnectors(Transform root,Vector3 size,string family)
    {
        Vector3 h=size*.5f;
        string type=ConnectorTypeFor(family);
        Connector(root,"NORTH",new Vector3(0,0,h.z),Vector3.forward,type,new Vector2(size.x,size.y));
        Connector(root,"SOUTH",new Vector3(0,0,-h.z),Vector3.back,type,new Vector2(size.x,size.y));
        Connector(root,"EAST",new Vector3(h.x,0,0),Vector3.right,type,new Vector2(size.z,size.y));
        Connector(root,"WEST",new Vector3(-h.x,0,0),Vector3.left,type,new Vector2(size.z,size.y));
        Connector(root,"UP",new Vector3(0,size.y,0),Vector3.up,type,new Vector2(size.x,size.z));
        Connector(root,"DOWN",Vector3.zero,Vector3.down,type,new Vector2(size.x,size.z));
    }

    private static string ConnectorTypeFor(string family)
    {
        switch(family)
        {
            case "FLOOR": case "BRIDGE": case "PLATFORM": case "RAMP":
            case "STAIRS": case "CATWALK": return "WALKWAY";
            case "PIPE": return "PIPE";
            case "DUCT": return "DUCT";
            case "SUPPORT": case "MONOLITH": case "WALL": case "FACADE": return "STRUCTURAL";
            default: return "SERVICE";
        }
    }

    private static void Connector(Transform root,string id,Vector3 pos,Vector3 dir,string type,Vector2 dimensions)
    {
        GameObject go=new GameObject("CONNECTOR_"+id);
        go.transform.SetParent(root,false);
        go.transform.localPosition=pos;
        go.transform.localRotation=Quaternion.LookRotation(dir,(dir==Vector3.up||dir==Vector3.down)?Vector3.forward:Vector3.up);
        go.AddComponent<ConstructionKitConnector>().Configure(id,type,"RECTANGULAR",dimensions);
    }

    private void MakePreview()
    {
        GameObject root=new GameObject("Arena_Greybox_Preview");
        string[,] floor={
            {"FLOOR_01_SOLID","FLOOR_02_SEAMED","FLOOR_03_HATCH","FLOOR_04_GRATE"},
            {"FLOOR_02_SEAMED","FLOOR_01_SOLID","FLOOR_01_SOLID","FLOOR_02_SEAMED"},
            {"FLOOR_03_HATCH","FLOOR_01_SOLID","FLOOR_04_GRATE","FLOOR_01_SOLID"},
            {"FLOOR_01_SOLID","FLOOR_02_SEAMED","FLOOR_01_SOLID","FLOOR_03_HATCH"}};
        for(int z=0;z<4;z++)for(int x=0;x<4;x++)Add(root.transform,floor[z,x],new Vector3(-24+x*16,0,-24+z*16));
        Add(root.transform,"MONOLITH_01_WIDE",new Vector3(-40,0,-40));
        Add(root.transform,"MONOLITH_02_SLENDER",new Vector3(40,0,-40));
        Add(root.transform,"MONOLITH_03_SHAFT",new Vector3(-40,0,40));
        Add(root.transform,"MONOLITH_04_COMPOSITE",new Vector3(40,0,40));
        Add(root.transform,"BRIDGE_01_SPAN",new Vector3(0,28,0));
        Add(root.transform,"BRIDGE_02_GANTRY",new Vector3(0,48,0),Quaternion.Euler(0,90,0));
        Add(root.transform,"PLATFORM_01_DECK",new Vector3(-22,14,0));
        Add(root.transform,"PLATFORM_02_CANTILEVER",new Vector3(22,18,8));
        Add(root.transform,"RAMP_01_WIDE",new Vector3(-8,5,-20));
        Add(root.transform,"SUPPORT_01_PILLAR",new Vector3(-16,0,0));
        Add(root.transform,"SUPPORT_02_BEAM",new Vector3(0,26,0));
        Add(root.transform,"SUPPORT_03_TRUSS",new Vector3(0,44,0));
        Add(root.transform,"INDUSTRIAL_01_SERVICE",new Vector3(-12,0,12));
        Add(root.transform,"INDUSTRIAL_02_MACHINE",new Vector3(16,0,12));
        Add(root.transform,"INDUSTRIAL_03_CONTAINER",new Vector3(0,0,-12));
        Add(root.transform,"RAILING_01_STRAIGHT",new Vector3(-24,1.6f,30));
        Add(root.transform,"RAILING_02_CORNER",new Vector3(24,1.6f,30));
        Add(root.transform,"LIGHT_01_LINEAR",new Vector3(-10,32,-8));
        Add(root.transform,"LIGHT_02_WARNING",new Vector3(10,32,-8));
        PrefabUtility.SaveAsPrefabAsset(root,Assemblies+"/Arena_Greybox_Preview.prefab");
        DestroyImmediate(root);
    }

    private static void Add(Transform parent,string id,Vector3 position,Quaternion rotation=default)
    {
        GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+id+".prefab");
        if(prefab==null){Debug.LogWarning("Missing kit prefab: "+id);return;}
        GameObject instance=PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        if(instance==null)return;
        instance.transform.SetParent(parent,false);instance.transform.localPosition=position;
        instance.transform.localRotation=rotation==default?Quaternion.identity:rotation;
    }
}
