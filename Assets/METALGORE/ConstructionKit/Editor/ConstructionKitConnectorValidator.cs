using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Validates connector metadata, placement and cross-module compatibility across the generated kit.</summary>
public static class ConstructionKitConnectorValidator
{
    private const string Prefabs = "Assets/METALGORE/ConstructionKit/Generated/Prefabs";
    private const string Reports = "Assets/METALGORE/ConstructionKit/Generated/Reports";
    private const float BoundaryTolerance = 0.1f;
    private const float DimensionTolerance = 0.02f;

    private sealed class ConnectorRecord
    {
        public string moduleId;
        public string connectorId;
        public string connectorType;
        public string profile;
        public Vector2 dimensions;
    }

    [MenuItem("Tools/METALGORE/Construction Kit/Validate Connectors v0.4")]
    private static void ValidateMenu()
    {
        Validate();
    }

    public static void Validate()
    {
        if (!AssetDatabase.IsValidFolder(Prefabs))
        {
            EditorUtility.DisplayDialog("METALGORE Connector Validation",
                "Generated Prefabs folder was not found. Run Rebuild Construction Kit first.", "OK");
            return;
        }

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { Prefabs });
        List<string> errors = new List<string>();
        List<string> warnings = new List<string>();
        List<ConnectorRecord> connectors = new List<ConnectorRecord>();
        int modulesChecked = 0;

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefabRoot = null;

            try
            {
                prefabRoot = PrefabUtility.LoadPrefabContents(path);
                modulesChecked++;
                ValidatePrefab(path, prefabRoot, connectors, errors, warnings);
            }
            catch (Exception exception)
            {
                errors.Add(path + ": validation threw " + exception.GetType().Name + ": " + exception.Message);
            }
            finally
            {
                if (prefabRoot != null)
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        int compatiblePairs = 0;
        int candidatePairs = 0;
        List<string> compatiblePairExamples = new List<string>();
        for (int i = 0; i < connectors.Count; i++)
        {
            for (int j = i + 1; j < connectors.Count; j++)
            {
                ConnectorRecord a = connectors[i];
                ConnectorRecord b = connectors[j];
                if (a.moduleId == b.moduleId)
                    continue;

                candidatePairs++;
                if (ConstructionKitConnector.AreCompatible(
                    a.connectorType, a.profile, a.dimensions,
                    b.connectorType, b.profile, b.dimensions, DimensionTolerance))
                {
                    compatiblePairs++;
                    if (compatiblePairExamples.Count < 40)
                    {
                        compatiblePairExamples.Add(
                            a.moduleId + " [" + a.connectorId + "] <-> "
                            + b.moduleId + " [" + b.connectorId + "]"
                            + " (" + a.connectorType + ", "
                            + a.dimensions.x.ToString("0.##") + " x "
                            + a.dimensions.y.ToString("0.##") + " m)");
                    }
                }
            }
        }

        if (compatiblePairs == 0 && connectors.Count > 1)
            warnings.Add("No cross-module connector pairs are compatible. Check interface sizes and type rules.");

        StringBuilder report = new StringBuilder();
        report.AppendLine("METALGORE Construction Kit v0.4 Connector Validation");
        report.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        report.AppendLine("Prefabs checked: " + modulesChecked);
        report.AppendLine("Connectors checked: " + connectors.Count);
        report.AppendLine("Compatible cross-module pairs: " + compatiblePairs + " / " + candidatePairs);
        report.AppendLine("Errors: " + errors.Count);
        report.AppendLine("Warnings: " + warnings.Count);
        report.AppendLine();

        if (errors.Count > 0)
        {
            report.AppendLine("ERRORS");
            for (int i = 0; i < errors.Count; i++)
                report.AppendLine("- " + errors[i]);
            report.AppendLine();
        }

        if (warnings.Count > 0)
        {
            report.AppendLine("WARNINGS");
            for (int i = 0; i < warnings.Count; i++)
                report.AppendLine("- " + warnings[i]);
            report.AppendLine();
        }

        if (compatiblePairExamples.Count > 0)
        {
            report.AppendLine("COMPATIBLE PAIR EXAMPLES (up to 40)");
            for (int i = 0; i < compatiblePairExamples.Count; i++)
                report.AppendLine("- " + compatiblePairExamples[i]);
        }

        EnsureReportsFolder();
        string reportPath = Reports + "/ConnectorValidation_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
        File.WriteAllText(reportPath, report.ToString());
        AssetDatabase.Refresh();

        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog(
            "METALGORE Connector Validation",
            "Prefabs: " + modulesChecked
            + "\nConnectors: " + connectors.Count
            + "\nCompatible pairs: " + compatiblePairs + " / " + candidatePairs
            + "\nErrors: " + errors.Count
            + "\nWarnings: " + warnings.Count
            + "\n\nReport: " + reportPath,
            "OK");
    }

    private static void ValidatePrefab(
        string path,
        GameObject prefabRoot,
        List<ConnectorRecord> records,
        List<string> errors,
        List<string> warnings)
    {
        ConstructionKitModule module = prefabRoot.GetComponent<ConstructionKitModule>();
        if (module == null)
        {
            errors.Add(path + ": root ConstructionKitModule component is missing.");
            return;
        }

        if (string.IsNullOrEmpty(module.ModuleId))
            errors.Add(path + ": module ID is empty.");

        ConstructionKitConnector[] moduleConnectors =
            prefabRoot.GetComponentsInChildren<ConstructionKitConnector>(true);
        if (moduleConnectors.Length == 0)
            warnings.Add(path + ": module has no connectors.");

        Bounds renderBounds;
        bool hasRenderBounds = ConstructionKitConnectorAuthoring.TryGetLocalRenderBounds(
            prefabRoot.transform, out renderBounds);
        if (!hasRenderBounds && moduleConnectors.Length > 0)
            errors.Add(path + ": connector markers exist but no mesh bounds could be calculated.");

        string[] declaredIds = module.ConnectorIds ?? new string[0];
        HashSet<string> seenIds = new HashSet<string>();
        HashSet<string> declaredIdsSeen = new HashSet<string>();
        for (int i = 0; i < declaredIds.Length; i++)
        {
            if (string.IsNullOrEmpty(declaredIds[i]))
                errors.Add(path + ": module metadata contains an empty connector ID.");
            else if (!declaredIdsSeen.Add(declaredIds[i]))
                errors.Add(path + ": module metadata contains duplicate connector ID '" + declaredIds[i] + "'.");
        }

        foreach (ConstructionKitConnector connector in moduleConnectors)
        {
            string connectorLabel = path + " / " + connector.name;
            string id = connector.ConnectorId;

            if (string.IsNullOrEmpty(id))
                errors.Add(connectorLabel + ": connector ID is empty.");
            else
            {
                if (!seenIds.Add(id))
                    errors.Add(connectorLabel + ": duplicate connector ID '" + id + "'.");
                if (Array.IndexOf(declaredIds, id) < 0)
                    errors.Add(connectorLabel + ": connector ID is missing from ConstructionKitModule metadata.");
            }

            if (!ConstructionKitConnector.IsKnownType(connector.ConnectorType))
                errors.Add(connectorLabel + ": unknown connector type '" + connector.ConnectorType + "'.");

            if (string.IsNullOrEmpty(connector.Profile))
                errors.Add(connectorLabel + ": connector profile is empty.");

            Vector2 size = connector.Dimensions;
            if (!IsFinitePositive(size.x) || !IsFinitePositive(size.y))
                errors.Add(connectorLabel + ": dimensions must be finite and greater than zero.");

            Vector3 localPosition = prefabRoot.transform.InverseTransformPoint(connector.transform.position);
            Vector3 localForward = prefabRoot.transform.InverseTransformDirection(connector.transform.forward).normalized;
            Vector3 localUp = prefabRoot.transform.InverseTransformDirection(connector.transform.up).normalized;

            if (Mathf.Abs(connector.transform.lossyScale.x - 1f) > 0.001f
                || Mathf.Abs(connector.transform.lossyScale.y - 1f) > 0.001f
                || Mathf.Abs(connector.transform.lossyScale.z - 1f) > 0.001f)
                errors.Add(connectorLabel + ": connector marker must have unit world scale.");

            if (Mathf.Abs(Vector3.Dot(localForward, localUp)) > 0.001f
                || Mathf.Abs(localForward.magnitude - 1f) > 0.001f
                || Mathf.Abs(localUp.magnitude - 1f) > 0.001f)
                errors.Add(connectorLabel + ": connector forward/up axes are invalid.");

            if (hasRenderBounds && !IsOnDeclaredFace(id, localPosition, renderBounds))
                errors.Add(connectorLabel + ": marker is not positioned on its corresponding generated mesh boundary.");

            records.Add(new ConnectorRecord
            {
                moduleId = module.ModuleId,
                connectorId = id,
                connectorType = connector.ConnectorType,
                profile = connector.Profile,
                dimensions = size
            });
        }

        for (int i = 0; i < declaredIds.Length; i++)
        {
            if (Array.IndexOf(GetConnectorIds(moduleConnectors), declaredIds[i]) < 0)
                errors.Add(path + ": metadata declares connector '" + declaredIds[i] + "' but no matching component exists.");
        }
    }

    private static string[] GetConnectorIds(ConstructionKitConnector[] connectors)
    {
        string[] ids = new string[connectors.Length];
        for (int i = 0; i < connectors.Length; i++)
            ids[i] = connectors[i].ConnectorId;
        return ids;
    }

    private static bool IsOnDeclaredFace(string id, Vector3 position, Bounds bounds)
    {
        switch (id)
        {
            case "NORTH": return Mathf.Abs(position.z - bounds.max.z) <= BoundaryTolerance;
            case "SOUTH": return Mathf.Abs(position.z - bounds.min.z) <= BoundaryTolerance;
            case "EAST": return Mathf.Abs(position.x - bounds.max.x) <= BoundaryTolerance;
            case "WEST": return Mathf.Abs(position.x - bounds.min.x) <= BoundaryTolerance;
            case "UP": return Mathf.Abs(position.y - bounds.max.y) <= BoundaryTolerance;
            case "DOWN": return Mathf.Abs(position.y - bounds.min.y) <= BoundaryTolerance;
            default: return false;
        }
    }

    private static bool IsFinitePositive(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value) && value > 0f;
    }

    private static void EnsureReportsFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/METALGORE"))
            AssetDatabase.CreateFolder("Assets", "METALGORE");
        if (!AssetDatabase.IsValidFolder("Assets/METALGORE/ConstructionKit"))
            AssetDatabase.CreateFolder("Assets/METALGORE", "ConstructionKit");
        if (!AssetDatabase.IsValidFolder("Assets/METALGORE/ConstructionKit/Generated"))
            AssetDatabase.CreateFolder("Assets/METALGORE/ConstructionKit", "Generated");
        if (!AssetDatabase.IsValidFolder(Reports))
            AssetDatabase.CreateFolder("Assets/METALGORE/ConstructionKit/Generated", "Reports");
    }
}
