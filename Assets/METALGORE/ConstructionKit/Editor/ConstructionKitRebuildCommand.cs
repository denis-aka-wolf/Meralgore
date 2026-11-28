using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Rebuilds the complete standard Construction Kit catalogue while first
/// preserving a timestamped copy of all existing generated Prefabs and Materials.
/// </summary>
public static class ConstructionKitRebuildCommand
{
    private const string Root = "Assets/METALGORE/ConstructionKit/Generated";
    private const string BackupRoot = Root + "/RebuildBackups";

    [MenuItem("Tools/METALGORE/Construction Kit/Rebuild Construction Kit")]
    private static void Rebuild()
    {
        if (!EditorUtility.DisplayDialog(
            "Rebuild METALGORE Construction Kit",
            "This rebuilds the standard v0.1, v0.2 and v0.3 generated modules and both preview assemblies.\n\n" +
            "Existing generated assets will first be copied to a timestamped backup. " +
            "Custom files are not deleted, but edits made directly to standard generated Prefabs will be replaced.\n\nContinue?",
            "Create Backup & Rebuild", "Cancel"))
            return;

        string backupFolderName = "Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string backupPath = BackupRoot + "/" + backupFolderName;
        try
        {
            EnsureFolder("Assets", "METALGORE");
            EnsureFolder("Assets/METALGORE", "ConstructionKit");
            EnsureFolder("Assets/METALGORE/ConstructionKit", "Generated");
            EnsureFolder(Root, "RebuildBackups");
            EnsureFolder(BackupRoot, backupFolderName);
            BackupGeneratedAssets(backupPath);

            // v0.1 creates/updates the five shared materials and the base catalogue.
            ConstructionKitGreyboxBuilder.RebuildGeneratedAssets();
            // v0.2 and v0.3 force-update their known catalogue IDs rather than skipping them.
            ConstructionKitExpansionBuilder.RebuildGeneratedAssets();
            ConstructionKitJunctionBuilder.RebuildGeneratedAssets();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("METALGORE Construction Kit rebuild completed. Backup: " + backupPath);
            EditorUtility.DisplayDialog(
                "Construction Kit Rebuilt",
                "The standard catalogue rebuild completed.\n\n" +
                "v0.1: 24 modules\nv0.2: 45 modules\nv0.3: 12 junctions\n" +
                "Preview assemblies: 2\n\nBackup: " + backupPath,
                "OK");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "Construction Kit Rebuild Failed",
                "The rebuild stopped because of an error. The backup was retained at:\n" +
                backupPath + "\n\nSee the Unity Console for details. Some generated assets may already have been updated.",
                "OK");
        }
    }

    private static void BackupGeneratedAssets(string backupPath)
    {
        string[] categories = { "Prefabs", "Materials", "Assemblies" };
        foreach (string category in categories)
        {
            string source = Root + "/" + category;
            if (!AssetDatabase.IsValidFolder(source))
                continue;

            string destination = backupPath + "/" + category;
            EnsureFolder(backupPath, category);

            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { source });
            foreach (string guid in prefabGuids)
                CopyAsset(AssetDatabase.GUIDToAssetPath(guid), source, destination);

            string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { source });
            foreach (string guid in materialGuids)
                CopyAsset(AssetDatabase.GUIDToAssetPath(guid), source, destination);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CopyAsset(string sourcePath, string sourceRoot, string destinationRoot)
    {
        string relative = sourcePath.Substring(sourceRoot.Length + 1);
        int slash = relative.LastIndexOf('/');
        if (slash >= 0)
            EnsurePath(destinationRoot, relative.Substring(0, slash));

        string destination = destinationRoot + "/" + relative;
        if (!AssetDatabase.CopyAsset(sourcePath, destination))
            throw new InvalidOperationException("Could not back up generated asset: " + sourcePath);
    }

    private static void EnsurePath(string root, string relativeFolder)
    {
        string current = root;
        string[] parts = relativeFolder.Split('/');
        foreach (string part in parts)
        {
            string next = current + "/" + part;
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, part);
            current = next;
        }
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, child);
    }
}
