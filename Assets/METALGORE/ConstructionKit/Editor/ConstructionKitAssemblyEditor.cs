using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Scene assembly tool for browsing generated Construction Kit modules,
/// placing them in the scene and mating compatible connector interfaces.
/// </summary>
public sealed class ConstructionKitAssemblyEditor : EditorWindow
{
    private const string PrefabsFolder = "Assets/METALGORE/ConstructionKit/Generated/Prefabs";
    private const string AssembliesFolder = "Assets/METALGORE/ConstructionKit/Generated/Assemblies";

    private sealed class ModuleEntry
    {
        public GameObject prefab;
        public string path;
        public string moduleId;
        public string family;
        public string description;
        public Vector3 dimensions;
        public int connectorCount;
    }

    private readonly List<ModuleEntry> modules = new List<ModuleEntry>();
    private readonly List<string> families = new List<string>();
    private Vector2 paletteScroll;
    private string searchText = string.Empty;
    private int familyIndex;
    private string selectedPath;
    private GameObject assemblyRoot;
    private bool placementMode;
    private bool snapToSelectedConnector = true;
    private int rotationStep;

    [MenuItem("Tools/METALGORE/Construction Kit/Assembly Editor")]
    private static void Open()
    {
        ConstructionKitAssemblyEditor window =
            GetWindow<ConstructionKitAssemblyEditor>("METALGORE Assembly");
        window.minSize = new Vector2(360f, 440f);
        window.RefreshCatalogue();
        window.Show();
    }

    private ModuleEntry SelectedModule
    {
        get
        {
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i].path == selectedPath)
                    return modules[i];
            }

            return null;
        }
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        RefreshCatalogue();
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        placementMode = false;
    }

    private void OnGUI()
    {
        DrawHeader();
        DrawAssemblyControls();
        EditorGUILayout.Space(6f);
        DrawCatalogue();
        EditorGUILayout.Space(6f);
        DrawPlacementControls();
    }

    private void DrawHeader()
    {
        EditorGUILayout.LabelField("METALGORE / ASSEMBLY EDITOR", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Browse generated modules and assemble reusable architecture directly in the Scene view. " +
            "Placement supports surface positioning and typed connector snapping.",
            MessageType.Info);
    }

    private void DrawAssemblyControls()
    {
        EditorGUILayout.LabelField("ASSEMBLY", EditorStyles.boldLabel);
        assemblyRoot = (GameObject)EditorGUILayout.ObjectField(
            "Assembly Root", assemblyRoot, typeof(GameObject), true);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Create Assembly Root"))
            CreateAssemblyRoot();

        using (new EditorGUI.DisabledScope(assemblyRoot == null))
        {
            if (GUILayout.Button("Save Assembly Prefab"))
                SaveAssemblyPrefab();
        }
        EditorGUILayout.EndHorizontal();

        if (assemblyRoot != null)
        {
            string status = assemblyRoot.scene.IsValid()
                ? "Scene object"
                : "Asset reference";
            EditorGUILayout.LabelField("Target", assemblyRoot.name + "  /  " + status);
        }

        GameObject selectedModule = GetSelectedSceneModuleRoot();
        using (new EditorGUI.DisabledScope(selectedModule == null))
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Duplicate Selected"))
                DuplicateSelectedModule();
            if (GUILayout.Button("Delete Selected"))
                DeleteSelectedModule();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Rotate Selected -90°"))
                RotateSelectedModule(-90f);
            if (GUILayout.Button("Rotate Selected +90°"))
                RotateSelectedModule(90f);
            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawCatalogue()
    {
        EditorGUILayout.LabelField("MODULE CATALOGUE", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        searchText = EditorGUILayout.TextField(searchText, GUI.skin.FindStyle("ToolbarSearchTextField"));
        if (GUILayout.Button("Refresh", GUILayout.Width(68f)))
            RefreshCatalogue();
        EditorGUILayout.EndHorizontal();

        string[] familyOptions = new string[families.Count + 1];
        familyOptions[0] = "ALL FAMILIES";
        for (int i = 0; i < families.Count; i++)
            familyOptions[i + 1] = families[i];

        familyIndex = Mathf.Clamp(familyIndex, 0, familyOptions.Length - 1);
        familyIndex = EditorGUILayout.Popup("Family", familyIndex, familyOptions);

        int visibleCount = 0;
        paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.MinHeight(150f));
        for (int i = 0; i < modules.Count; i++)
        {
            ModuleEntry entry = modules[i];
            if (!MatchesFilter(entry))
                continue;

            visibleCount++;
            bool selected = entry.path == selectedPath;
            GUIStyle style = selected ? EditorStyles.helpBox : EditorStyles.miniButton;
            string label = entry.moduleId + "   [" + entry.connectorCount + "]";
            if (GUILayout.Button(label, style, GUILayout.Height(24f)))
            {
                selectedPath = entry.path;
                GUI.FocusControl(null);
            }
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.LabelField(
            visibleCount + " modules shown / " + modules.Count + " indexed",
            EditorStyles.miniLabel);

        ModuleEntry current = SelectedModule;
        if (current != null)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(current.moduleId, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Family", current.family);
            EditorGUILayout.LabelField("Dimensions", current.dimensions.ToString("F1") + " m");
            EditorGUILayout.LabelField("Connectors", current.connectorCount.ToString());
            if (!string.IsNullOrEmpty(current.description))
                EditorGUILayout.LabelField(current.description, EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }
    }

    private void DrawPlacementControls()
    {
        EditorGUILayout.LabelField("SCENE PLACEMENT", EditorStyles.boldLabel);
        snapToSelectedConnector = EditorGUILayout.ToggleLeft(
            "Snap to selected Connector when compatible", snapToSelectedConnector);

        EditorGUILayout.LabelField("Free placement rotation", (rotationStep * 90).ToString() + "°");

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Rotate -90°"))
        {
            rotationStep = (rotationStep + 3) % 4;
            SceneView.RepaintAll();
        }

        if (GUILayout.Button("Rotate +90°"))
        {
            rotationStep = (rotationStep + 1) % 4;
            SceneView.RepaintAll();
        }
        EditorGUILayout.EndHorizontal();

        ModuleEntry selected = SelectedModule;
        using (new EditorGUI.DisabledScope(selected == null))
        {
            string buttonLabel = placementMode ? "Stop Scene Placement" : "Place Selected in Scene";
            if (GUILayout.Button(buttonLabel, GUILayout.Height(34f)))
            {
                placementMode = !placementMode;
                SceneView.lastActiveSceneView?.Focus();
                SceneView.RepaintAll();
            }
        }

        if (placementMode)
        {
            EditorGUILayout.HelpBox(
                "Move the cursor over the Scene view and click to place. " +
                "Q / E rotates free placement. Escape exits placement mode. " +
                "Select a Connector marker in the Hierarchy to use connector snapping.",
                MessageType.Warning);
        }
        else
        {
            EditorGUILayout.HelpBox(
                "Select a module, then activate placement. Select a Connector child in the Hierarchy " +
                "before placement to attach the new module to it.",
                MessageType.None);
        }
    }

    private bool MatchesFilter(ModuleEntry entry)
    {
        if (familyIndex > 0 && entry.family != families[familyIndex - 1])
            return false;

        if (string.IsNullOrEmpty(searchText))
            return true;

        return entry.moduleId.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
            || entry.family.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
            || entry.description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private void RefreshCatalogue()
    {
        modules.Clear();
        families.Clear();

        if (!AssetDatabase.IsValidFolder(PrefabsFolder))
        {
            Repaint();
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsFolder });
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                continue;

            ConstructionKitModule metadata = prefab.GetComponent<ConstructionKitModule>();
            if (metadata == null)
                continue;

            ConstructionKitConnector[] connectors =
                prefab.GetComponentsInChildren<ConstructionKitConnector>(true);

            ModuleEntry entry = new ModuleEntry
            {
                prefab = prefab,
                path = path,
                moduleId = metadata.ModuleId,
                family = metadata.Family,
                description = metadata.Description,
                dimensions = metadata.NominalDimensions,
                connectorCount = connectors.Length
            };
            modules.Add(entry);

            if (!families.Contains(entry.family))
                families.Add(entry.family);
        }

        modules.Sort((a, b) => string.Compare(a.moduleId, b.moduleId, StringComparison.Ordinal));
        families.Sort(StringComparer.Ordinal);

        if (SelectedModule == null)
            selectedPath = modules.Count > 0 ? modules[0].path : null;

        Repaint();
    }

    private void CreateAssemblyRoot()
    {
        GameObject root = new GameObject("METALGORE_ASSEMBLY");
        Undo.RegisterCreatedObjectUndo(root, "Create Construction Kit Assembly");
        assemblyRoot = root;
        Selection.activeGameObject = root;
        EditorSceneManagerMarkDirty(root);
    }

    private static void EditorSceneManagerMarkDirty(GameObject sceneObject)
    {
        if (sceneObject != null && sceneObject.scene.IsValid())
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sceneObject.scene);
    }

    private void SaveAssemblyPrefab()
    {
        if (assemblyRoot == null || !assemblyRoot.scene.IsValid())
        {
            EditorUtility.DisplayDialog(
                "METALGORE Assembly Editor",
                "Assign a scene Assembly Root before saving.",
                "OK");
            return;
        }

        if (assemblyRoot.transform.parent != null)
        {
            EditorUtility.DisplayDialog(
                "METALGORE Assembly Editor",
                "The Assembly Root must be a scene root GameObject. Move it to the scene root before saving.",
                "OK");
            return;
        }

        if (!AssetDatabase.IsValidFolder(AssembliesFolder))
            AssetDatabase.CreateFolder("Assets/METALGORE/ConstructionKit/Generated", "Assemblies");

        string path = EditorUtility.SaveFilePanelInProject(
            "Save METALGORE Assembly",
            assemblyRoot.name,
            "prefab",
            "Choose a location for the reusable assembly Prefab.",
            AssembliesFolder);

        if (string.IsNullOrEmpty(path))
            return;

        bool success;
        PrefabUtility.SaveAsPrefabAsset(assemblyRoot, path, out success);
        if (!success)
        {
            EditorUtility.DisplayDialog(
                "METALGORE Assembly Editor",
                "Unity could not save the assembly Prefab. Check the Console.",
                "OK");
            return;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("METALGORE Assembly Editor: saved assembly Prefab to " + path);
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<GameObject>(path));
    }

    private GameObject GetSelectedSceneModuleRoot()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
            return null;

        ConstructionKitModule module = selected.GetComponentInParent<ConstructionKitModule>();
        if (module == null || !module.gameObject.scene.IsValid())
            return null;

        if (assemblyRoot != null
            && module.transform != assemblyRoot.transform
            && !module.transform.IsChildOf(assemblyRoot.transform))
            return null;

        return module.gameObject;
    }

    private void DuplicateSelectedModule()
    {
        GameObject source = GetSelectedSceneModuleRoot();
        if (source == null)
            return;

        GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(source) as GameObject;
        GameObject duplicate = sourcePrefab != null
            ? PrefabUtility.InstantiatePrefab(sourcePrefab, source.transform.parent) as GameObject
            : Instantiate(source, source.transform.parent);

        if (duplicate == null)
            return;

        Undo.RegisterCreatedObjectUndo(duplicate, "Duplicate Construction Kit Module");
        duplicate.transform.SetPositionAndRotation(
            source.transform.position + source.transform.right * 3f,
            source.transform.rotation);
        Selection.activeGameObject = duplicate;
        EditorSceneManagerMarkDirty(duplicate);
    }

    private void DeleteSelectedModule()
    {
        GameObject selected = GetSelectedSceneModuleRoot();
        if (selected == null)
            return;

        Undo.DestroyObjectImmediate(selected);
        Selection.activeGameObject = assemblyRoot;
        if (assemblyRoot != null)
            EditorSceneManagerMarkDirty(assemblyRoot);
    }

    private void RotateSelectedModule(float degrees)
    {
        GameObject selected = GetSelectedSceneModuleRoot();
        if (selected == null)
            return;

        Undo.RecordObject(selected.transform, "Rotate Construction Kit Module");
        selected.transform.rotation =
            Quaternion.AngleAxis(degrees, Vector3.up) * selected.transform.rotation;
        EditorSceneManagerMarkDirty(selected);
        SceneView.RepaintAll();
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!placementMode)
            return;

        ModuleEntry selected = SelectedModule;
        if (selected == null)
            return;

        Event current = Event.current;
        if (current.type == EventType.KeyDown)
        {
            if (current.keyCode == KeyCode.Escape)
            {
                placementMode = false;
                Repaint();
                current.Use();
                return;
            }

            if (current.keyCode == KeyCode.Q)
            {
                rotationStep = (rotationStep + 3) % 4;
                current.Use();
                sceneView.Repaint();
            }
            else if (current.keyCode == KeyCode.E)
            {
                rotationStep = (rotationStep + 1) % 4;
                current.Use();
                sceneView.Repaint();
            }
        }

        if (current.type == EventType.Layout)
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        Vector3 position;
        Quaternion rotation;
        string placementIssue;
        bool canPlace = TryGetPlacementPose(
            selected, current.mousePosition, sceneView, out position, out rotation, out placementIssue);

        if (canPlace)
            DrawPlacementPreview(selected, position, rotation);

        if (!canPlace && !string.IsNullOrEmpty(placementIssue))
        {
            Handles.BeginGUI();
            GUILayout.BeginArea(new Rect(12f, 12f, 340f, 48f), EditorStyles.helpBox);
            GUILayout.Label(placementIssue, EditorStyles.wordWrappedMiniLabel);
            GUILayout.EndArea();
            Handles.EndGUI();
        }

        if (current.type == EventType.MouseDown && current.button == 0 && !current.alt)
        {
            if (canPlace)
            {
                PlaceModule(selected, position, rotation);
                current.Use();
            }
            else if (!string.IsNullOrEmpty(placementIssue))
            {
                ShowNotification(new GUIContent(placementIssue));
                current.Use();
            }
        }
    }

    private bool TryGetPlacementPose(
        ModuleEntry entry,
        Vector2 mousePosition,
        SceneView sceneView,
        out Vector3 position,
        out Quaternion rotation,
        out string issue)
    {
        position = Vector3.zero;
        rotation = Quaternion.Euler(0f, rotationStep * 90f, 0f);
        issue = string.Empty;

        ConstructionKitConnector target = GetSelectedTargetConnector();
        if (snapToSelectedConnector && target != null)
        {
            ConstructionKitConnector source = FindCompatibleConnector(entry.prefab, target);
            if (source == null)
            {
                issue = "Selected Connector is incompatible with " + entry.moduleId + ".";
                return false;
            }

            if (!source.TryGetSnapPose(entry.prefab.transform, target, out position, out rotation))
            {
                issue = "Could not calculate a snap pose for the selected Connector.";
                return false;
            }

            return true;
        }

        Ray ray = HandleUtility.GUIPointToWorldRay(mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 10000f))
        {
            position = hit.point;
            return true;
        }

        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        float distance;
        if (groundPlane.Raycast(ray, out distance))
        {
            position = ray.GetPoint(distance);
            return true;
        }

        issue = "Move the cursor over a surface or the ground plane.";
        return false;
    }

    private static ConstructionKitConnector GetSelectedTargetConnector()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
            return null;

        ConstructionKitConnector connector = selected.GetComponent<ConstructionKitConnector>();
        return connector != null ? connector : selected.GetComponentInParent<ConstructionKitConnector>();
    }

    private static ConstructionKitConnector FindCompatibleConnector(
        GameObject prefab,
        ConstructionKitConnector target)
    {
        ConstructionKitConnector[] candidates =
            prefab.GetComponentsInChildren<ConstructionKitConnector>(true);

        for (int i = 0; i < candidates.Length; i++)
        {
            if (candidates[i].IsCompatibleWith(target))
                return candidates[i];
        }

        return null;
    }

    private void DrawPlacementPreview(ModuleEntry entry, Vector3 position, Quaternion rotation)
    {
        Bounds bounds;
        if (!ConstructionKitConnectorAuthoring.TryGetLocalRenderBounds(entry.prefab.transform, out bounds))
            return;

        Matrix4x4 previousMatrix = Handles.matrix;
        Color previousColor = Handles.color;

        Handles.matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
        Handles.color = snapToSelectedConnector && GetSelectedTargetConnector() != null
            ? new Color(0.25f, 0.9f, 0.75f, 1f)
            : new Color(0.85f, 0.9f, 0.95f, 1f);
        Handles.DrawWireCube(bounds.center, bounds.size);
        Handles.matrix = previousMatrix;
        Handles.color = previousColor;

        Handles.Label(position + Vector3.up * (bounds.max.y + 0.5f), entry.moduleId);
    }

    private void PlaceModule(ModuleEntry entry, Vector3 position, Quaternion rotation)
    {
        GameObject instance = PrefabUtility.InstantiatePrefab(entry.prefab) as GameObject;
        if (instance == null)
        {
            Debug.LogError("METALGORE Assembly Editor: could not instantiate " + entry.path);
            return;
        }

        Undo.RegisterCreatedObjectUndo(instance, "Place Construction Kit Module");
        if (assemblyRoot != null && assemblyRoot.scene.IsValid())
            Undo.SetTransformParent(instance.transform, assemblyRoot.transform, "Add Module to Assembly");

        instance.transform.SetPositionAndRotation(position, rotation);
        Selection.activeGameObject = instance;
        EditorSceneManagerMarkDirty(instance);
    }
}
