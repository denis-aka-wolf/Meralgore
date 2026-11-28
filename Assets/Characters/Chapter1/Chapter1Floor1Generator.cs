using System;
using System.Collections.Generic;
using UnityEngine;

public class Chapter1Floor1Generator : MonoBehaviour
{
    [SerializeField] private int seed = -1;
    [SerializeField] private bool randomizeSeedEachRun = true;
    [SerializeField] private bool generateOnAwake = true;

    private const float LocationWidth = 190f;
    private const float LocationDepth = 180f;
    private const float LaneSpacing = 190f;
    private const float RowSpacing = 180f;

    private readonly List<Material> _materials = new List<Material>();
    private readonly List<FloorMapRoom> _rooms = new List<FloorMapRoom>();

    public int CurrentSeed { get; private set; }
    public IReadOnlyList<FloorMapNode> Nodes { get; private set; }
    public IReadOnlyList<FloorMapRoom> Rooms => _rooms;
    public Transform PlayerSpawn { get; private set; }

    private void Awake()
    {
        if (generateOnAwake)
            Generate();
    }

    [ContextMenu("Generate Floor 1")]
    public void Generate()
    {
        ClearGeneratedContent();

        CurrentSeed = randomizeSeedEachRun || seed < 0
            ? UnityEngine.Random.Range(1, int.MaxValue)
            : seed;

        List<FloorMapNode> nodes = FloorMapLayout.Generate(CurrentSeed);
        Nodes = nodes;
        var random = new System.Random(CurrentSeed);

        Material floor = CreateMaterial("Megastructure_Floor", MeralgorePalette.Floor);
        Material walls = CreateMaterial("Megastructure_Walls", MeralgorePalette.Walls);
        Material structure = CreateMaterial("Megastructure_Structure", MeralgorePalette.Structure);
        Material route = CreateMaterial("Megastructure_MainRoute", MeralgorePalette.MainRoute);
        Material props = CreateMaterial("Megastructure_Props", MeralgorePalette.Props);
        Material signal = CreateMaterial("Megastructure_Signal", MeralgorePalette.Signal);
        Material boss = CreateMaterial("Megastructure_Boss", MeralgorePalette.Boss);
        Material glow = CreateEmissiveMaterial("Megastructure_Cold_Glow", MeralgorePalette.MainRoute, 1.35f);

        int maxRow = 0;
        foreach (FloorMapNode node in nodes)
            maxRow = Mathf.Max(maxRow, node.Row);

        float floorWidth = LaneSpacing * 2f + LocationWidth + 30f;
        float floorLength = maxRow * RowSpacing + LocationDepth + 30f;
        float floorCenterZ = maxRow * RowSpacing * 0.5f;
        CreateCube(transform, "Continuous_Combat_Floor",
            new Vector3(0f, -0.5f, floorCenterZ),
            new Vector3(floorWidth, 1f, floorLength), floor);
        CreatePlayablePerimeterFence(transform, floorWidth, floorLength, floorCenterZ, structure);

        CreateMegastructureBackdrop(transform, maxRow, walls, structure, glow, random);
        CreateAtmosphere(maxRow);

        var roomObjects = new Transform[nodes.Count];
        var roomComponents = new FloorMapRoom[nodes.Count];

        foreach (FloorMapNode node in nodes)
        {
            Vector3 center = GetPosition(node);
            GameObject roomObject = new GameObject($"Space_{node.Id + 1:00}_{node.Type}");
            roomObject.transform.SetParent(transform, false);
            roomObject.transform.localPosition = center;
            roomObjects[node.Id] = roomObject.transform;

            var room = roomObject.AddComponent<FloorMapRoom>();
            room.Initialize(node, this);
            roomComponents[node.Id] = room;
            _rooms.Add(room);

            Material routeMaterial = GetRoomMaterial(node.Type, route, signal, boss);
            CreateRoomGeometry(roomObject.transform, node, structure, routeMaterial, props, glow, random);
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            FloorMapNode node = nodes[i];
            foreach (int connectedId in node.Connections)
            {
                if (connectedId <= node.Id)
                    continue;

                FloorMapNode connectedNode = nodes[connectedId];
                Vector3 from = GetPosition(node);
                Vector3 to = GetPosition(connectedNode);
                CreateLink(from, to, node, connectedNode, roomComponents, signal);
            }
        }

        GameObject spawn = new GameObject("PlayerSpawn");
        spawn.transform.SetParent(roomObjects[0], false);
        // Keep the start point on the continuous floor, whose negative-Z edge is only -15.
        spawn.transform.localPosition = new Vector3(0f, 0f, 48f);
        PlayerSpawn = spawn.transform;

        FloorRunController runController = GetComponent<FloorRunController>();
        if (runController == null)
            runController = gameObject.AddComponent<FloorRunController>();
        runController.Initialize(this);
    }

    private void ClearGeneratedContent()
    {
        if (Application.isPlaying)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            foreach (Material material in _materials)
                Destroy(material);
        }
        else
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(transform.GetChild(i).gameObject);

            foreach (Material material in _materials)
                DestroyImmediate(material);
        }

        _materials.Clear();
        _rooms.Clear();
        PlayerSpawn = null;
    }

    private static Vector3 GetPosition(FloorMapNode node)
    {
        return new Vector3(node.Lane * LaneSpacing, 0f, node.Row * RowSpacing);
    }

    private void CreateRoomGeometry(
        Transform room,
        FloorMapNode node,
        Material structure,
        Material route,
        Material props,
        Material glow,
        System.Random random)
    {
        // Encounter territories are logical trigger volumes over one continuous physical floor.
        CreateCube(room, "Territory_Route_Marker", new Vector3(0f, 0.035f, 0f),
            new Vector3(2.4f, 0.07f, LocationDepth - 18f), route);
        CreateOpenTerritoryArchitecture(room, node, structure, props, glow, random);
        CreateTerritoryIdentity(room, node, route, signal: props);
    }

    private void CreateOpenTerritoryArchitecture(
        Transform room, FloorMapNode node, Material structure, Material props, Material glow, System.Random random)
    {
        // Keep the central combat lane readable and mostly unobstructed.
        for (int i = 0; i < 3; i++)
        {
            float x = (float)(random.NextDouble() * 112f - 56f);
            float z = (float)(random.NextDouble() * 92f - 46f);
            if (Mathf.Abs(x) < 17f && Mathf.Abs(z) < 20f) continue;
            float width = random.Next(5, 13);
            float height = random.Next(3, 10);
            CreateCube(room, $"Combat_Cover_{i:00}", new Vector3(x, height * 0.5f, z),
                new Vector3(width, height, random.Next(4, 10)), props);
        }

        // Two elevated side routes, with long ramps rather than tiny room balconies.
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 53f;
            CreateCube(room, side < 0 ? "West_Transit_Deck" : "East_Transit_Deck",
                new Vector3(x, 12f, 0f), new Vector3(28f, 1.2f, 190f), structure);
            GameObject deckLight = CreateCube(room, side < 0 ? "West_Deck_Light" : "East_Deck_Light",
                new Vector3(x, 12.68f, 0f), new Vector3(0.28f, 0.12f, 176f), glow);
            DisableCollider(deckLight);
            CreateRampBetween(room, side < 0 ? "West_Access_Ramp" : "East_Access_Ramp",
                new Vector3(side * 13f, 0.4f, -72f),
                new Vector3(side * 53f, 12f, -18f), 18f, structure);
        }

        // Each territory gets a different large-scale architectural signature.
        switch (node.Id % 4)
        {
            case 0:
                CreateCube(room, "Variant_Industrial_Gantry", new Vector3(0f, 25f, 30f),
                    new Vector3(118f, 3f, 9f), structure);
                CreateCube(room, "Variant_Gantry_Hanger", new Vector3(42f, 17f, 30f),
                    new Vector3(8f, 22f, 8f), props);
                break;
            case 1:
                CreateCube(room, "Variant_Central_Transit", new Vector3(-12f, 21f, 0f),
                    new Vector3(12f, 1.2f, 112f), structure);
                CreateCube(room, "Variant_Suspended_Mass", new Vector3(35f, 42f, 18f),
                    new Vector3(34f, 8f, 30f), props);
                break;
            case 2:
                CreateCube(room, "Variant_Cross_Transit", new Vector3(0f, 16f, 26f),
                    new Vector3(112f, 1.2f, 12f), structure);
                CreateCube(room, "Variant_Transfer_Platform", new Vector3(-35f, 29f, -28f),
                    new Vector3(34f, 2f, 28f), props);
                break;
            default:
                CreateCube(room, "Variant_Overpass_A", new Vector3(-28f, 24f, 12f),
                    new Vector3(12f, 2f, 100f), structure);
                CreateCube(room, "Variant_Overpass_B", new Vector3(28f, 34f, -20f),
                    new Vector3(12f, 2f, 76f), props);
                break;
        }

        // Massive supports rise well above the playable deck and visually connect to the upper void.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int depth = -1; depth <= 1; depth += 2)
            {
                float x = side * 82f;
                float z = depth * 76f;
                CreateCube(room, $"Megastructure_Pylon_{side}_{depth}",
                    new Vector3(x, 48f, z), new Vector3(11f, 96f, 11f), structure);
            }

            // High side girders frame the space without roofing over the combat area.
            CreateCube(room, side < 0 ? "West_Upper_Girder" : "East_Upper_Girder",
                new Vector3(side * 82f, 96f, 0f), new Vector3(11f, 5f, 184f), structure);
        }

        // Suspended machinery overhead. Deliberately discontinuous: never cap the whole arena.
        CreateCube(room, "Overhead_Machinery", new Vector3(-38f, 52f, 12f),
            new Vector3(52f, 6f, 20f), structure);

        if (node.Type == FloorRoomType.Boss)
        {
            CreateCube(room, "Boss_Engagement_Ring", new Vector3(0f, 0.18f, 0f),
                new Vector3(54f, 0.16f, 54f), props);
            CreateCube(room, "Boss_Reactor_Spine", new Vector3(0f, 23f, 47f),
                new Vector3(34f, 46f, 9f), structure);
        }
    }

    private static GameObject CreateRampBetween(
        Transform parent, string objectName, Vector3 start, Vector3 end, float width, Material material)
    {
        Vector3 delta = end - start;
        GameObject ramp = CreateCube(parent, objectName, (start + end) * 0.5f,
            new Vector3(width, 1.5f, delta.magnitude), material);
        ramp.transform.localRotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        return ramp;
    }

    private void CreateMegastructureBackdrop(
        Transform parent, int maxRow, Material walls, Material structure, Material glow, System.Random random)
    {
        float runLength = maxRow * RowSpacing;

        // Mid-distance architecture creates a readable second spatial plane.
        // Keep every large silhouette outside the playable bounds so it never feels like a wall around the arena.
        for (int i = 0; i < 14; i++)
        {
            int side = i % 2 == 0 ? -1 : 1;
            float progress = i / 13f;
            float z = -140f + (runLength + 280f) * progress + random.Next(-55, 56);
            float x = side * random.Next(345, 455);
            float height = random.Next(150, 330);
            float width = random.Next(18, 38);
            GameObject monolith = CreateCube(parent, $"Midground_Monolith_{i:00}",
                new Vector3(x, height * 0.5f, z),
                new Vector3(width, height, random.Next(55, 115)), i % 3 == 0 ? walls : structure);
            DisableCollider(monolith);

            if (i % 2 == 0)
            {
                GameObject signalSpine = CreateCube(parent, $"Midground_Signal_Spine_{i:00}",
                    new Vector3(x - side * (width * 0.5f + 0.2f), height * 0.55f, z),
                    new Vector3(0.45f, height * 0.72f, 1.1f), glow);
                DisableCollider(signalSpine);
            }
        }

        // A continuous skyline begins far beyond the playable perimeter and follows the whole floor.
        for (int i = 0; i < 22; i++)
        {
            int side = i % 2 == 0 ? -1 : 1;
            float progress = i / 21f;
            float z = -240f + (runLength + 480f) * progress + random.Next(-70, 71);
            float x = side * random.Next(470, 850);
            float height = random.Next(260, 620);
            float width = random.Next(28, 76);
            GameObject tower = CreateCube(parent, $"Distant_Megastructure_Tower_{i:00}",
                new Vector3(x, height * 0.5f, z),
                new Vector3(width, height, width * random.Next(2, 5)),
                i % 4 == 0 ? walls : structure);
            tower.transform.localRotation = Quaternion.Euler(0f, random.Next(0, 180), 0f);
            DisableCollider(tower);
        }

        for (int i = 0; i < 8; i++)
        {
            int side = i % 2 == 0 ? -1 : 1;
            float z = -180f + (runLength + 360f) * (i / 7f);
            float x = side * random.Next(760, 1050);
            float height = random.Next(340, 720);
            GameObject shaft = CreateCube(parent, $"Distant_Giant_Shaft_{i:00}",
                new Vector3(x, height * 0.5f, z),
                new Vector3(random.Next(28, 54), height, random.Next(28, 54)), walls);
            DisableCollider(shaft);
        }

        for (int i = 0; i < 7; i++)
        {
            float progress = i / 6f;
            float z = -120f + (runLength + 240f) * progress;
            float y = random.Next(240, 520);
            GameObject bridge = CreateCube(parent, $"Distant_Transit_Span_{i:00}",
                new Vector3(0f, y, z),
                new Vector3(random.Next(1100, 1650), random.Next(10, 22), random.Next(24, 44)), structure);
            bridge.transform.localRotation = Quaternion.Euler(0f, random.Next(-5, 6), 0f);
            DisableCollider(bridge);

            GameObject bridgeSignal = CreateCube(parent, $"Distant_Transit_Span_Light_{i:00}",
                new Vector3(0f, y - 5.8f, z),
                new Vector3(900f, 0.35f, 0.55f), glow);
            DisableCollider(bridgeSignal);
        }

        for (int i = 0; i < 5; i++)
        {
            float z = -200f + runLength * (i / 4f);
            GameObject truss = CreateCube(parent, $"Distant_Upper_Truss_{i:00}",
                new Vector3(0f, 520f + random.Next(-50, 51), z),
                new Vector3(1450f, random.Next(12, 24), random.Next(18, 34)), walls);
            DisableCollider(truss);
        }
    }

    private static void CreatePlayablePerimeterFence(
        Transform parent, float floorWidth, float floorLength, float floorCenterZ, Material material)
    {
        const float fenceHeight = 5.5f;
        const float sideInset = 1.5f;
        const float barSpacing = 2.5f;
        const float postSpacing = 12f;
        const float railThickness = 0.42f;

        float halfWidth = floorWidth * 0.5f;
        float halfLength = floorLength * 0.5f;
        float minZ = floorCenterZ - halfLength + sideInset;
        float maxZ = floorCenterZ + halfLength - sideInset;
        float minX = -halfWidth + sideInset;
        float maxX = halfWidth - sideInset;
        float sideLength = maxZ - minZ;
        float endLength = maxX - minX;
        float centerY = fenceHeight * 0.5f;

        var vertices = new List<Vector3>();
        var triangles = new List<int>();

        // Side panels: three continuous rails, vertical bars and reinforced posts.
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * (halfWidth - sideInset);
            AddFenceBox(vertices, triangles, new Vector3(x, 0.35f, floorCenterZ),
                new Vector3(0.7f, 0.7f, sideLength));
            AddFenceBox(vertices, triangles, new Vector3(x, 2.65f, floorCenterZ),
                new Vector3(railThickness, 0.38f, sideLength));
            AddFenceBox(vertices, triangles, new Vector3(x, fenceHeight - 0.25f, floorCenterZ),
                new Vector3(0.7f, 0.5f, sideLength));

            int barCount = Mathf.CeilToInt(sideLength / barSpacing);
            for (int i = 0; i <= barCount; i++)
            {
                float z = minZ + Mathf.Min(i * barSpacing, sideLength);
                AddFenceBox(vertices, triangles, new Vector3(x, centerY, z),
                    new Vector3(0.24f, fenceHeight - 0.8f, 0.24f));
            }

            int postCount = Mathf.CeilToInt(sideLength / postSpacing);
            for (int i = 0; i <= postCount; i++)
            {
                float z = minZ + Mathf.Min(i * postSpacing, sideLength);
                AddFenceBox(vertices, triangles, new Vector3(x, centerY, z),
                    new Vector3(0.72f, fenceHeight, 0.72f));
            }
        }

        // End panels close the playable perimeter.
        foreach (float z in new[] { minZ, maxZ })
        {
            AddFenceBox(vertices, triangles, new Vector3(0f, 0.35f, z),
                new Vector3(endLength, 0.7f, 0.7f));
            AddFenceBox(vertices, triangles, new Vector3(0f, 2.65f, z),
                new Vector3(endLength, 0.38f, railThickness));
            AddFenceBox(vertices, triangles, new Vector3(0f, fenceHeight - 0.25f, z),
                new Vector3(endLength, 0.5f, 0.7f));

            int barCount = Mathf.CeilToInt(endLength / barSpacing);
            for (int i = 0; i <= barCount; i++)
            {
                float x = minX + Mathf.Min(i * barSpacing, endLength);
                AddFenceBox(vertices, triangles, new Vector3(x, centerY, z),
                    new Vector3(0.24f, fenceHeight - 0.8f, 0.24f));
            }

            int postCount = Mathf.CeilToInt(endLength / postSpacing);
            for (int i = 0; i <= postCount; i++)
            {
                float x = minX + Mathf.Min(i * postSpacing, endLength);
                AddFenceBox(vertices, triangles, new Vector3(x, centerY, z),
                    new Vector3(0.72f, fenceHeight, 0.72f));
            }
        }

        var fenceMesh = new Mesh
        {
            name = "Industrial_Perimeter_Fence_Mesh",
            indexFormat = UnityEngine.Rendering.IndexFormat.UInt32
        };
        fenceMesh.SetVertices(vertices);
        fenceMesh.SetTriangles(triangles, 0);
        fenceMesh.RecalculateNormals();
        fenceMesh.RecalculateBounds();

        var fenceObject = new GameObject("Playable_Perimeter_Fence");
        fenceObject.transform.SetParent(parent, false);
        int groundLayer = LayerMask.NameToLayer("Ground");
        fenceObject.layer = groundLayer >= 0 ? groundLayer : 0;
        fenceObject.AddComponent<MeshFilter>().sharedMesh = fenceMesh;
        fenceObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        fenceObject.AddComponent<MeshCollider>().sharedMesh = fenceMesh;
    }

    private static void AddFenceBox(
        List<Vector3> vertices, List<int> triangles, Vector3 center, Vector3 size)
    {
        Vector3 half = size * 0.5f;
        int start = vertices.Count;

        vertices.Add(center + new Vector3(-half.x, -half.y, -half.z));
        vertices.Add(center + new Vector3( half.x, -half.y, -half.z));
        vertices.Add(center + new Vector3( half.x,  half.y, -half.z));
        vertices.Add(center + new Vector3(-half.x,  half.y, -half.z));
        vertices.Add(center + new Vector3(-half.x, -half.y,  half.z));
        vertices.Add(center + new Vector3( half.x, -half.y,  half.z));
        vertices.Add(center + new Vector3( half.x,  half.y,  half.z));
        vertices.Add(center + new Vector3(-half.x,  half.y,  half.z));

        int[] boxTriangles =
        {
            0, 2, 1, 0, 3, 2,
            4, 5, 6, 4, 6, 7,
            0, 1, 5, 0, 5, 4,
            3, 7, 6, 3, 6, 2,
            0, 4, 7, 0, 7, 3,
            1, 2, 6, 1, 6, 5
        };

        for (int i = 0; i < boxTriangles.Length; i++)
            triangles.Add(start + boxTriangles[i]);
    }

    private static void DisableCollider(GameObject target)
    {
        Collider targetCollider = target.GetComponent<Collider>();
        if (targetCollider != null)
            targetCollider.enabled = false;
    }

    private void CreateTerritoryIdentity(Transform room, FloorMapNode node, Material route, Material signal)
    {
        // A simple monumental marker makes the district legible without enclosing it.
        CreateCube(room, "District_Signature_Pillar",
            new Vector3(0f, 16f, 62f), new Vector3(8f, 32f, 5f),
            node.Type == FloorRoomType.Boss ? signal : route);
    }

    private void CreateLink(
        Vector3 from,
        Vector3 to,
        FloorMapNode fromNode,
        FloorMapNode toNode,
        FloorMapRoom[] rooms,
        Material signalMaterial)
    {
        Vector3 delta = to - from;
        Vector3 direction = delta.normalized;
        Vector3 midpoint = (from + to) * 0.5f;

        // The global floor already connects every district. Only a broad combat barrier
        // remains for encounter locking; there are no narrow walkways or guardrails.
        GameObject link = new GameObject($"Link_{fromNode.Id + 1:00}_{toNode.Id + 1:00}");
        link.transform.SetParent(transform, false);
        link.transform.localPosition = new Vector3(midpoint.x, 0.05f, midpoint.z);
        link.transform.localRotation = Quaternion.LookRotation(direction, Vector3.up);

        GameObject gateObject = CreateCube(link.transform, "Combat_Gate",
            new Vector3(0f, 11f, 0f), new Vector3(220f, 22f, 1.5f), signalMaterial);
        gateObject.SetActive(false);
        FloorMapLink gate = gateObject.AddComponent<FloorMapLink>();
        rooms[fromNode.Id].AddLink(gate);
        rooms[toNode.Id].AddLink(gate);
    }

    private Material CreateEmissiveMaterial(string materialName, Color color, float intensity)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");
        if (shader == null)
            return null;

        var material = new Material(shader) { name = materialName };
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_EmissionColor"))
        {
            material.SetColor("_EmissionColor", color * intensity);
            material.EnableKeyword("_EMISSION");
        }

        _materials.Add(material);
        return material;
    }

    private void CreateAtmosphere(int maxRow)
    {
        // Cold atmospheric perspective: preserve the near combat space and
        // progressively dissolve the middle and far architectural layers.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.36f, 0.40f, 0.42f, 1f);
        // Keep the first 60-80 metres readable, then strongly fade distant megastructure.
        RenderSettings.fogDensity = 0.0028f;

        // The level spans well beyond Unity's common default camera clipping distance.
        Camera[] sceneCameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera sceneCamera in sceneCameras)
            sceneCamera.farClipPlane = Mathf.Max(sceneCamera.farClipPlane, 4000f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.19f, 0.22f, 0.24f, 1f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.reflectionIntensity = 0.18f;

        var lightingRoot = new GameObject("Megastructure_Atmospheric_Lighting");
        lightingRoot.transform.SetParent(transform, false);

        var keyObject = new GameObject("Distant_Diffuse_Key_Light");
        keyObject.transform.SetParent(lightingRoot.transform, false);
        keyObject.transform.localRotation = Quaternion.Euler(32f, -28f, 0f);
        Light keyLight = keyObject.AddComponent<Light>();
        keyLight.type = LightType.Directional;
        keyLight.color = new Color(0.72f, 0.81f, 0.86f);
        keyLight.intensity = 0.55f;
        keyLight.shadows = LightShadows.None;
        RenderSettings.sun = keyLight;

        int lightCount = Mathf.Max(4, maxRow + 1);
        for (int i = 0; i < lightCount; i++)
        {
            float z = i * RowSpacing + RowSpacing * 0.5f;
            float side = i % 2 == 0 ? -1f : 1f;
            var lightObject = new GameObject($"Cold_Ambient_Source_{i:00}");
            lightObject.transform.SetParent(lightingRoot.transform, false);
            lightObject.transform.localPosition = new Vector3(side * 112f, 58f, z);

            Light areaLight = lightObject.AddComponent<Light>();
            areaLight.type = LightType.Point;
            areaLight.color = new Color(0.62f, 0.82f, 0.79f);
            areaLight.intensity = 950f;
            areaLight.range = 145f;
            areaLight.shadows = LightShadows.None;
        }
    }

    private Material CreateMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
        {
            Debug.LogError($"No supported shader was found for generated material '{materialName}'.");
            return null;
        }

        var material = new Material(shader) { name = materialName };
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        _materials.Add(material);
        return material;
    }

    private static Material GetRoomMaterial(
        FloorRoomType type,
        Material route,
        Material signal,
        Material boss)
    {
        switch (type)
        {
            case FloorRoomType.Shop:
            case FloorRoomType.Golden:
                return signal;
            case FloorRoomType.Cursed:
                return boss;
            case FloorRoomType.Boss:
                return boss;
            default:
                return route;
        }
    }

    private static GameObject CreateCube(
        Transform parent,
        string objectName,
        Vector3 localPosition,
        Vector3 scale,
        Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = objectName;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = localPosition;
        cube.transform.localScale = scale;

        int groundLayer = LayerMask.NameToLayer("Ground");
        cube.layer = groundLayer >= 0 ? groundLayer : 0;

        Renderer renderer = cube.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;

        return cube;
    }

}
