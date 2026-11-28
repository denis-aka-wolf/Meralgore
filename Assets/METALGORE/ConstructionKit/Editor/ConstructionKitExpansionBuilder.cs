using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Generates the second, detail-focused Construction Kit catalogue without touching v0.1 assets.</summary>
public sealed class ConstructionKitExpansionBuilder : EditorWindow
{
    private const string Root = "Assets/METALGORE/ConstructionKit/Generated";
    private const string Prefabs = Root + "/Prefabs";
    private const string Materials = Root + "/Materials";

    private enum Kind { Wall, Door, Ceiling, Stairs, Catwalk, Pipe, Duct, Cable, Facade, Machine, Cover, Ladder, Beacon, Sign }
    private sealed class Part
    {
        public string id, family, description;
        public Vector3 size;
        public Kind kind;
        public int variant;
        public Part(string id, string family, string description, Vector3 size, Kind kind, int variant)
        { this.id=id; this.family=family; this.description=description; this.size=size; this.kind=kind; this.variant=variant; }
    }

    private Material steel, dark, concrete, white, red;

    [MenuItem("Tools/METALGORE/Construction Kit/Generate Expansion v0.2")]
    private static void Open() => GetWindow<ConstructionKitExpansionBuilder>("METALGORE Expansion");

    private void OnGUI()
    {
        EditorGUILayout.LabelField("METALGORE Construction Kit / Expansion v0.2", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Adds detailed architecture, circulation, utilities, machinery, cover and signage. Existing v0.1 Prefabs are never overwritten.", MessageType.Info);
        EditorGUILayout.LabelField("New modules", Parts().Count.ToString());
        if (GUILayout.Button("Generate Expansion Prefabs", GUILayout.Height(36))) Generate();
    }

    private static List<Part> Parts() => new List<Part>
    {
        new Part("WALL_01_SOLID","WALL","Large structural wall panel",new Vector3(16,12,1.2f),Kind.Wall,0),
        new Part("WALL_02_REINFORCED","WALL","Wall with deep vertical structural piers",new Vector3(16,16,2),Kind.Wall,1),
        new Part("WALL_03_RECESSED_BAY","WALL","Deep recessed architectural wall bay",new Vector3(16,16,2),Kind.Wall,2),
        new Part("WALL_04_WINDOW","WALL","Heavy observation window frame",new Vector3(16,12,2),Kind.Wall,3),
        new Part("WALL_05_CORNER","WALL","Large L-shaped wall corner",new Vector3(16,12,16),Kind.Wall,4),
        new Part("WALL_06_BUTTRESS","WALL","Wall with projecting monumental buttress",new Vector3(16,18,4),Kind.Wall,5),
        new Part("DOOR_01_FRAME","DOOR","Oversized industrial doorway frame",new Vector3(12,14,3),Kind.Door,0),
        new Part("DOOR_02_BLAST","DOOR","Armoured blast door and heavy frame",new Vector3(10,12,2),Kind.Door,1),
        new Part("DOOR_03_SHUTTER","DOOR","Segmented security shutter",new Vector3(12,14,2),Kind.Door,2),
        new Part("CEILING_01_SLAB","CEILING","Large structural ceiling slab",new Vector3(16,1.2f,16),Kind.Ceiling,0),
        new Part("CEILING_02_HANGING","CEILING","Suspended overhead machinery frame",new Vector3(16,4,12),Kind.Ceiling,1),
        new Part("CEILING_03_HATCH","CEILING","Recessed overhead access hatch",new Vector3(16,1.2f,16),Kind.Ceiling,2),
        new Part("STAIRS_01_BROAD","STAIRS","Broad monumental stair flight",new Vector3(12,6,20),Kind.Stairs,0),
        new Part("STAIRS_02_LANDING","STAIRS","Large intermediate stair landing",new Vector3(16,2,12),Kind.Stairs,1),
        new Part("STAIRS_03_DOUBLE","STAIRS","Wide split industrial stair flight",new Vector3(20,8,24),Kind.Stairs,2),
        new Part("CATWALK_01_STRAIGHT","CATWALK","Elevated maintenance walkway",new Vector3(24,2,6),Kind.Catwalk,0),
        new Part("CATWALK_02_CORNER","CATWALK","Right-angle catwalk junction",new Vector3(12,2,12),Kind.Catwalk,1),
        new Part("CATWALK_03_WIDE","CATWALK","Wide service deck with supports",new Vector3(24,2,12),Kind.Catwalk,2),
        new Part("PIPE_01_MAIN_RUN","PIPE","Large horizontal industrial conduit",new Vector3(16,2,2),Kind.Pipe,0),
        new Part("PIPE_02_ELBOW","PIPE","Heavy 90-degree conduit elbow",new Vector3(4,4,4),Kind.Pipe,1),
        new Part("PIPE_03_VERTICAL_RISER","PIPE","Vertical industrial riser",new Vector3(2,16,2),Kind.Pipe,2),
        new Part("PIPE_04_MANIFOLD","PIPE","Multi-branch pipe manifold",new Vector3(10,4,4),Kind.Pipe,3),
        new Part("DUCT_01_MAIN","DUCT","Large rectangular ventilation duct",new Vector3(16,3,4),Kind.Duct,0),
        new Part("DUCT_02_ELBOW","DUCT","Ventilation duct elbow junction",new Vector3(6,4,6),Kind.Duct,1),
        new Part("DUCT_03_EXHAUST","DUCT","Large exhaust grille housing",new Vector3(8,6,3),Kind.Duct,2),
        new Part("CABLE_01_TRAY","CABLE","Industrial cable tray straight run",new Vector3(16,1,2),Kind.Cable,0),
        new Part("CABLE_02_JUNCTION","CABLE","Cable tray four-way junction",new Vector3(6,1,6),Kind.Cable,1),
        new Part("CABLE_03_DROP","CABLE","Vertical cable drop assembly",new Vector3(2,8,2),Kind.Cable,2),
        new Part("FACADE_01_VERTICAL_RIB","FACADE","Large vertical facade rib",new Vector3(2,16,2),Kind.Facade,0),
        new Part("FACADE_02_HORIZONTAL_BAND","FACADE","Heavy horizontal facade band",new Vector3(16,2,2),Kind.Facade,1),
        new Part("FACADE_03_PANEL","FACADE","Inset industrial facade panel",new Vector3(8,8,1),Kind.Facade,2),
        new Part("FACADE_04_CORNER","FACADE","Large external corner cladding",new Vector3(4,12,4),Kind.Facade,3),
        new Part("MACHINE_01_GENERATOR","MACHINE","Heavy generator housing",new Vector3(10,8,8),Kind.Machine,0),
        new Part("MACHINE_02_TURBINE","MACHINE","Large turbine service housing",new Vector3(12,10,10),Kind.Machine,1),
        new Part("MACHINE_03_COOLING_STACK","MACHINE","Vertical cooling stack",new Vector3(8,16,8),Kind.Machine,2),
        new Part("MACHINE_04_CONTROL_BANK","MACHINE","Industrial control cabinet bank",new Vector3(8,6,3),Kind.Machine,3),
        new Part("COVER_01_BARRICADE","COVER","Heavy waist-high combat barricade",new Vector3(8,2,2),Kind.Cover,0),
        new Part("COVER_02_BLOCK","COVER","Large rectangular cover block",new Vector3(6,3,4),Kind.Cover,1),
        new Part("COVER_03_ARMOURED","COVER","Armoured heavy cover segment",new Vector3(10,3,3),Kind.Cover,2),
        new Part("LADDER_01_FIXED","ACCESS","Fixed industrial access ladder",new Vector3(2,8,1),Kind.Ladder,0),
        new Part("LADDER_02_CAGED","ACCESS","Caged vertical maintenance ladder",new Vector3(3,12,2),Kind.Ladder,1),
        new Part("BEACON_01_WARNING","LIGHTING","Tall red industrial warning beacon",new Vector3(1,4,1),Kind.Beacon,0),
        new Part("BEACON_02_FLOODLIGHT","LIGHTING","Cold-white floodlight housing",new Vector3(3,2,2),Kind.Beacon,1),
        new Part("SIGN_01_SECTOR","SIGNAGE","Large sector identification panel",new Vector3(6,4,.4f),Kind.Sign,0),
        new Part("SIGN_02_DIRECTION","SIGNAGE","Industrial directional sign panel",new Vector3(4,2,.4f),Kind.Sign,1)
    };

    internal static void RebuildGeneratedAssets() => Generate(true, false);

    private static void Generate(bool forceRebuild = false, bool showDialog = true)
    {
        EnsureFolders();
        var window=CreateInstance<ConstructionKitExpansionBuilder>();
        window.LoadMaterials();
        int created=0, skipped=0;
        foreach(Part part in Parts())
        {
            string path=Prefabs+"/"+part.id+".prefab";
            if(!forceRebuild && AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null){skipped++;continue;}
            window.CreatePrefab(part,path); created++;
        }
        window.CreatePreview();
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        DestroyImmediate(window);
        Debug.Log("METALGORE Construction Kit expansion: created "+created+", preserved "+skipped+" existing modules.");
        if(showDialog) EditorUtility.DisplayDialog("METALGORE Kit","Created "+created+" new modules. Preserved "+skipped+" existing Prefabs.\nPreview: ConstructionKit_Expansion_Preview","OK");
    }

    private static void EnsureFolders()
    {
        if(!AssetDatabase.IsValidFolder("Assets/METALGORE")) AssetDatabase.CreateFolder("Assets","METALGORE");
        if(!AssetDatabase.IsValidFolder("Assets/METALGORE/ConstructionKit")) AssetDatabase.CreateFolder("Assets/METALGORE","ConstructionKit");
        if(!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets/METALGORE/ConstructionKit","Generated");
        if(!AssetDatabase.IsValidFolder(Prefabs)) AssetDatabase.CreateFolder(Root,"Prefabs");
        if(!AssetDatabase.IsValidFolder(Materials)) AssetDatabase.CreateFolder(Root,"Materials");
        if(!AssetDatabase.IsValidFolder(Root+"/Assemblies")) AssetDatabase.CreateFolder(Root,"Assemblies");
    }

    private void LoadMaterials()
    {
        steel=Load("MKG_Steel"); dark=Load("MKG_DarkSteel"); concrete=Load("MKG_Concrete");
        white=Load("MKG_ColdWhiteGlow"); red=Load("MKG_RedWarningGlow");
    }
    private static Material Load(string name)
    {
        Material m=AssetDatabase.LoadAssetAtPath<Material>(Materials+"/"+name+".mat");
        if(m==null) throw new InvalidOperationException("Missing shared kit material: "+name);
        return m;
    }

    private void CreatePrefab(Part p,string path)
    {
        GameObject root=new GameObject(p.id);
        var metadata=root.AddComponent<ConstructionKitModule>();
        metadata.Configure(p.id,p.family,p.description,p.size,new[]{"NORTH","SOUTH","EAST","WEST","UP","DOWN"});
        Build(root.transform,p);
        AddConnectors(root.transform,p.size,p.family);
        PrefabUtility.SaveAsPrefabAsset(root,path);
        DestroyImmediate(root);
    }

    private void Build(Transform t,Part p)
    {
        Vector3 s=p.size;
        switch(p.kind)
        {
            case Kind.Wall:
                if(p.variant==4){Box(t,"North",new Vector3(0,s.y/2,s.z*.46f),new Vector3(s.x,s.y,s.z*.08f),concrete);Box(t,"West",new Vector3(-s.x*.46f,s.y/2,0),new Vector3(s.x*.08f,s.y,s.z),concrete);break;}
                Box(t,"Wall_Core",new Vector3(0,s.y/2,0),s,p.variant==1?dark:concrete);
                if(p.variant==1||p.variant==5) for(int i=-2;i<=2;i++) Box(t,"Pier_"+i,new Vector3(i*s.x*.19f,s.y/2,-s.z*.58f),new Vector3(.8f,s.y*1.08f,s.z*.5f),steel);
                if(p.variant==2){Box(t,"Recess",new Vector3(0,s.y*.52f,-s.z*.56f),new Vector3(s.x*.58f,s.y*.62f,.2f),dark,false);Box(t,"Header",new Vector3(0,s.y*.86f,-s.z*.7f),new Vector3(s.x*.72f,1,.4f),steel);}
                if(p.variant==3){Box(t,"Glass",new Vector3(0,s.y*.55f,-s.z*.55f),new Vector3(s.x*.62f,s.y*.52f,.12f),white,false);Box(t,"Mullion",new Vector3(0,s.y*.55f,-s.z*.68f),new Vector3(.35f,s.y*.55f,.35f),steel,false);}
                if(p.variant==5) Box(t,"Buttress",new Vector3(0,s.y*.52f,-s.z*.9f),new Vector3(s.x*.3f,s.y*.88f,s.z*.5f),dark);
                break;
            case Kind.Door:
                Box(t,"Frame_L",new Vector3(-s.x*.46f,s.y/2,0),new Vector3(s.x*.08f,s.y,s.z),concrete);
                Box(t,"Frame_R",new Vector3(s.x*.46f,s.y/2,0),new Vector3(s.x*.08f,s.y,s.z),concrete);
                Box(t,"Header",new Vector3(0,s.y*.94f,0),new Vector3(s.x,s.y*.12f,s.z),steel);
                if(p.variant==1){Box(t,"Blast_Leaf",new Vector3(0,s.y*.46f,-s.z*.15f),new Vector3(s.x*.78f,s.y*.78f,s.z*.55f),dark);for(int i=-2;i<=2;i++)Box(t,"Rib_"+i,new Vector3(i*s.x*.13f,s.y*.46f,-s.z*.48f),new Vector3(.3f,s.y*.68f,.2f),concrete);}
                if(p.variant==2)for(int i=0;i<7;i++)Box(t,"Shutter_"+i,new Vector3(0,s.y*(.18f+i*.095f),-.25f),new Vector3(s.x*.78f,.65f,.4f),dark);
                break;
            case Kind.Ceiling:
                Box(t,"Slab",Vector3.zero,s,concrete);
                if(p.variant==1){for(int i=-3;i<=3;i++)Box(t,"Hanger_"+i,new Vector3(i*2,-s.y*.9f,0),new Vector3(.65f,3,s.z*.9f),dark);Box(t,"Trunk",new Vector3(0,-2.8f,0),new Vector3(s.x*.75f,.6f,2),steel);}
                if(p.variant==2){Box(t,"Recess",new Vector3(0,-s.y*.55f,0),new Vector3(6,.12f,6),dark,false);Box(t,"Hatch",new Vector3(0,-s.y*.42f,0),new Vector3(5,.12f,5),steel,false);}
                break;
            case Kind.Stairs:
                if(p.variant==1){Box(t,"Landing",new Vector3(0,-.4f,0),s,steel);break;}
                int steps=8;
                for(int i=0;i<steps;i++){float k=(i+1f)/steps;Box(t,"Step_"+i,new Vector3(0,-s.y*.5f+k*s.y*.5f,-s.z*.5f+k*s.z*.5f),new Vector3(s.x*(p.variant==2?.43f:.92f),s.y/steps,s.z/steps+.15f),steel);if(p.variant==2)Box(t,"Step_R_"+i,new Vector3(s.x*.28f,-s.y*.5f+k*s.y*.5f,-s.z*.5f+k*s.z*.5f),new Vector3(s.x*.43f,s.y/steps,s.z/steps+.15f),concrete);}
                break;
            case Kind.Catwalk:
                Box(t,"Deck",new Vector3(0,-.55f,0),new Vector3(s.x,1.1f,s.z),steel);
                Box(t,"Girder_L",new Vector3(0,-1.5f,-s.z*.42f),new Vector3(s.x,1,s.z*.12f),dark);
                Box(t,"Girder_R",new Vector3(0,-1.5f,s.z*.42f),new Vector3(s.x,1,s.z*.12f),dark);
                if(p.variant!=1){Box(t,"Rail_L",new Vector3(0,1.3f,-s.z*.48f),new Vector3(s.x,.18f,.18f),concrete);Box(t,"Rail_R",new Vector3(0,1.3f,s.z*.48f),new Vector3(s.x,.18f,.18f),concrete);}
                if(p.variant==1){Box(t,"Corner_A",new Vector3(-s.x*.25f,0,0),new Vector3(s.x*.5f,1,s.z),steel);Box(t,"Corner_B",new Vector3(0,0,s.z*.25f),new Vector3(s.x,1,s.z*.5f),steel);}
                if(p.variant==2){Box(t,"Support_L",new Vector3(-s.x*.38f,-4,0),new Vector3(1,8,1),concrete);Box(t,"Support_R",new Vector3(s.x*.38f,-4,0),new Vector3(1,8,1),concrete);}
                break;
            case Kind.Pipe:
                if(p.variant==0||p.variant==2){GameObject run=Cylinder(t,"Pipe",Vector3.zero,1.25f,p.variant==0?s.x:s.y,steel,false);if(p.variant==0)run.transform.localRotation=Quaternion.Euler(0,0,90);if(p.variant==0)for(int i=-2;i<=2;i++)Cylinder(t,"Collar_"+i,new Vector3(i*s.x*.18f,0,0),1.55f,.45f,concrete,false);}
                else {GameObject h=Cylinder(t,"Elbow_H",new Vector3(-1,0,0),1.25f,2.2f,steel,false);h.transform.localRotation=Quaternion.Euler(0,0,90);Cylinder(t,"Elbow_V",new Vector3(0,1,0),1.25f,2.2f,steel,false);if(p.variant==3){GameObject a=Cylinder(t,"Branch_A",new Vector3(2,0,0),.8f,4,concrete,false);a.transform.localRotation=Quaternion.Euler(0,0,90);GameObject b=Cylinder(t,"Branch_B",new Vector3(-2,0,0),.8f,4,concrete,false);b.transform.localRotation=Quaternion.Euler(0,0,90);}}
                break;
            case Kind.Duct:
                Box(t,"Duct",Vector3.zero,s,steel);
                if(p.variant==1){Box(t,"Elbow_H",new Vector3(-s.x*.25f,0,0),new Vector3(s.x*.5f,s.y,s.z),steel);Box(t,"Elbow_V",new Vector3(0,s.y*.5f,s.z*.25f),new Vector3(s.x*.5f,s.y,s.z*.5f),concrete);}
                if(p.variant==2){Box(t,"Grille",new Vector3(0,0,-s.z*.55f),new Vector3(s.x*.8f,s.y*.72f,.2f),dark,false);for(int i=-3;i<=3;i++)Box(t,"Vane_"+i,new Vector3(i*s.x*.1f,0,-s.z*.7f),new Vector3(.15f,s.y*.6f,.2f),concrete,false);}
                break;
            case Kind.Cable:
                Box(t,"Tray_Base",new Vector3(0,-.25f,0),new Vector3(s.x,.35f,s.z),dark);
                Box(t,"Side_L",new Vector3(0,.25f,-s.z*.45f),new Vector3(s.x,.65f,.15f),steel,false);
                Box(t,"Side_R",new Vector3(0,.25f,s.z*.45f),new Vector3(s.x,.65f,.15f),steel,false);
                if(p.variant==0)for(int i=-6;i<=6;i++)Box(t,"Crossbar_"+i,new Vector3(i*s.x/12f,0,0),new Vector3(.12f,.15f,s.z*.8f),concrete,false);
                if(p.variant==1){Box(t,"Branch_X",Vector3.zero,new Vector3(s.x,.3f,1.5f),steel);Box(t,"Branch_Z",Vector3.zero,new Vector3(1.5f,.3f,s.z),steel);}
                if(p.variant==2)Box(t,"Drop",new Vector3(0,-s.y*.5f,0),new Vector3(1.3f,s.y,1.3f),dark);
                break;
            case Kind.Facade:
                if(p.variant==0||p.variant==1)Box(t,"RibOrBand",Vector3.zero,s,p.variant==0?concrete:steel);
                if(p.variant==2){Box(t,"Frame",Vector3.zero,s,concrete);Box(t,"Inset",new Vector3(0,0,-.55f),new Vector3(s.x*.78f,s.y*.78f,.12f),dark,false);Box(t,"Light",new Vector3(0,s.y*.42f,-.65f),new Vector3(s.x*.55f,.12f,.08f),white,false);}
                if(p.variant==3){Box(t,"Face_A",new Vector3(-s.x*.25f,0,0),new Vector3(s.x*.5f,s.y,s.z),steel);Box(t,"Face_B",new Vector3(0,0,s.z*.25f),new Vector3(s.x,s.y,s.z*.5f),concrete);}
                break;
            case Kind.Machine:
                Box(t,"Housing",new Vector3(0,s.y*.5f,0),s,dark);Box(t,"Base",new Vector3(0,.5f,0),new Vector3(s.x*1.12f,1,s.z*1.12f),concrete);
                if(p.variant==0){for(int i=-2;i<=2;i++)Box(t,"Rib_"+i,new Vector3(i*s.x*.16f,s.y*.5f,-s.z*.55f),new Vector3(.3f,s.y*.7f,.25f),steel);Box(t,"Status",new Vector3(0,s.y*.52f,-s.z*.58f),new Vector3(s.x*.5f,s.y*.28f,.15f),white,false);}
                if(p.variant==1){GameObject casing=Cylinder(t,"Turbine_Casing",new Vector3(0,s.y*.5f,-s.z*.3f),s.x*.68f,s.z*.8f,steel,false);casing.transform.localRotation=Quaternion.Euler(90,0,0);Cylinder(t,"Hub",new Vector3(0,s.y*.5f,-s.z*.72f),s.x*.24f,.5f,concrete,false);}
                if(p.variant==2){Box(t,"Stack_Top",new Vector3(0,s.y,0),new Vector3(s.x*1.2f,1,s.z*1.2f),concrete);for(int i=-2;i<=2;i++)Box(t,"Louver_"+i,new Vector3(0,s.y*.5f,i*s.z*.16f),new Vector3(s.x*.9f,.3f,.2f),steel,false);}
                if(p.variant==3){for(int i=-1;i<=1;i++)Box(t,"Cabinet_"+i,new Vector3(i*s.x*.29f,s.y*.5f,-s.z*.55f),new Vector3(s.x*.25f,s.y*.78f,.12f),concrete,false);Box(t,"Display",new Vector3(0,s.y*.8f,-s.z*.62f),new Vector3(s.x*.6f,.18f,.08f),white,false);}
                break;
            case Kind.Cover:
                Box(t,"Core",new Vector3(0,s.y*.5f,0),s,p.variant==2?dark:concrete);
                Box(t,"Armour",new Vector3(0,s.y*.85f,-s.z*.54f),new Vector3(s.x*.9f,s.y*.25f,.2f),steel,false);
                if(p.variant==2)for(int i=-2;i<=2;i++)Box(t,"Rib_"+i,new Vector3(i*s.x*.17f,s.y*.5f,-s.z*.58f),new Vector3(.3f,s.y*.85f,.25f),steel,false);
                break;
            case Kind.Ladder:
                Box(t,"Rail_L",new Vector3(-s.x*.4f,s.y*.5f,0),new Vector3(.18f,s.y,.18f),steel);Box(t,"Rail_R",new Vector3(s.x*.4f,s.y*.5f,0),new Vector3(.18f,s.y,.18f),steel);
                for(int i=0;i<Mathf.FloorToInt(s.y/1.1f);i++)Box(t,"Rung_"+i,new Vector3(0,i*1.1f+.5f,0),new Vector3(s.x*.8f,.14f,.22f),concrete);
                if(p.variant==1){Box(t,"Cage_L",new Vector3(-s.x*.6f,s.y*.5f,.3f),new Vector3(.12f,s.y,.12f),concrete,false);Box(t,"Cage_R",new Vector3(s.x*.6f,s.y*.5f,.3f),new Vector3(.12f,s.y,.12f),concrete,false);}
                break;
            case Kind.Beacon:
                if(p.variant==0){Cylinder(t,"Base",new Vector3(0,.3f,0),.8f,.6f,steel);Cylinder(t,"Red_Lens",new Vector3(0,s.y*.62f,0),.55f,s.y*.55f,red,false);}
                else {Box(t,"Housing",Vector3.zero,s,dark);Box(t,"Lens",new Vector3(0,0,-s.z*.55f),new Vector3(s.x*.78f,s.y*.7f,.12f),white,false);}
                break;
            case Kind.Sign:
                Box(t,"Board",Vector3.zero,s,dark);Box(t,"Header",new Vector3(0,s.y*.35f,-s.z*.55f),new Vector3(s.x*.72f,.16f,.08f),p.variant==0?red:white,false);Box(t,"Glyph",new Vector3(0,-s.y*.08f,-s.z*.56f),new Vector3(s.x*.48f,s.y*.38f,.08f),concrete,false);
                break;
        }
    }

    private void CreatePreview()
    {
        GameObject root=new GameObject("ConstructionKit_Expansion_Preview");
        Add(root.transform,"WALL_01_SOLID",new Vector3(-20,0,0));
        Add(root.transform,"WALL_04_WINDOW",new Vector3(20,0,0),Quaternion.Euler(0,180,0));
        Add(root.transform,"DOOR_01_FRAME",new Vector3(0,0,20));
        Add(root.transform,"STAIRS_01_BROAD",new Vector3(0,2,-14));
        Add(root.transform,"CATWALK_01_STRAIGHT",new Vector3(0,18,28));
        Add(root.transform,"PIPE_01_MAIN_RUN",new Vector3(-16,12,0));
        Add(root.transform,"DUCT_03_EXHAUST",new Vector3(16,14,0));
        Add(root.transform,"MACHINE_01_GENERATOR",new Vector3(-12,0,-4));
        Add(root.transform,"MACHINE_03_COOLING_STACK",new Vector3(12,0,-4));
        Add(root.transform,"COVER_01_BARRICADE",new Vector3(0,0,-4));
        Add(root.transform,"BEACON_01_WARNING",new Vector3(0,0,-28));
        Add(root.transform,"SIGN_01_SECTOR",new Vector3(0,10,20));
        PrefabUtility.SaveAsPrefabAsset(root,Root+"/Assemblies/ConstructionKit_Expansion_Preview.prefab");
        DestroyImmediate(root);
    }

    private static void Add(Transform parent,string id,Vector3 position,Quaternion rotation=default)
    {
        GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+id+".prefab");
        if(prefab==null)return;
        GameObject instance=PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        if(instance==null)return;
        instance.transform.SetParent(parent,false);instance.transform.localPosition=position;
        instance.transform.localRotation=rotation==default?Quaternion.identity:rotation;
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
    private static GameObject Box(Transform parent,string name,Vector3 pos,Vector3 size,Material mat,bool collider=true)
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent,false);
        go.transform.localPosition=pos;go.transform.localScale=size;go.GetComponent<MeshRenderer>().sharedMaterial=mat;
        if(!collider)DestroyImmediate(go.GetComponent<Collider>());return go;
    }
    private static GameObject Cylinder(Transform parent,string name,Vector3 pos,float diameter,float length,Material mat,bool collider=true)
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);go.name=name;go.transform.SetParent(parent,false);
        go.transform.localPosition=pos;go.transform.localScale=new Vector3(diameter,length*.5f,diameter);
        go.GetComponent<MeshRenderer>().sharedMaterial=mat;if(!collider)DestroyImmediate(go.GetComponent<Collider>());return go;
    }
}
