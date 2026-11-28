using System.Collections.Generic;
using UnityEngine;

/// <summary>Creates connector markers from the actual generated mesh bounds of a module.</summary>
public static class ConstructionKitConnectorAuthoring
{
    private static readonly string[] AllFaces = { "NORTH", "SOUTH", "EAST", "WEST", "UP", "DOWN" };

    public static string[] CreateFaceConnectors(
        Transform moduleRoot,
        string connectorType,
        string profile = "RECTANGULAR",
        string[] requestedFaces = null)
    {
        if (moduleRoot == null)
            throw new System.ArgumentNullException(nameof(moduleRoot));

        Bounds bounds;
        if (!TryGetLocalRenderBounds(moduleRoot, out bounds))
            throw new System.InvalidOperationException(
                "Cannot author connectors for " + moduleRoot.name + ": no MeshFilter geometry was found.");

        string[] faces = requestedFaces == null ? AllFaces : requestedFaces;
        List<string> createdIds = new List<string>(faces.Length);

        foreach (string face in faces)
        {
            Vector3 position;
            Vector3 direction;
            Vector2 size;

            switch (face)
            {
                case "NORTH":
                    position = new Vector3(bounds.center.x, bounds.center.y, bounds.max.z);
                    direction = Vector3.forward;
                    size = new Vector2(bounds.size.x, bounds.size.y);
                    break;
                case "SOUTH":
                    position = new Vector3(bounds.center.x, bounds.center.y, bounds.min.z);
                    direction = Vector3.back;
                    size = new Vector2(bounds.size.x, bounds.size.y);
                    break;
                case "EAST":
                    position = new Vector3(bounds.max.x, bounds.center.y, bounds.center.z);
                    direction = Vector3.right;
                    size = new Vector2(bounds.size.z, bounds.size.y);
                    break;
                case "WEST":
                    position = new Vector3(bounds.min.x, bounds.center.y, bounds.center.z);
                    direction = Vector3.left;
                    size = new Vector2(bounds.size.z, bounds.size.y);
                    break;
                case "UP":
                    position = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
                    direction = Vector3.up;
                    size = new Vector2(bounds.size.x, bounds.size.z);
                    break;
                case "DOWN":
                    position = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    direction = Vector3.down;
                    size = new Vector2(bounds.size.x, bounds.size.z);
                    break;
                default:
                    throw new System.ArgumentException("Unknown connector face: " + face, nameof(requestedFaces));
            }

            GameObject marker = new GameObject("CONNECTOR_" + face);
            marker.transform.SetParent(moduleRoot, false);
            marker.transform.localPosition = position;
            marker.transform.localRotation = Quaternion.LookRotation(
                direction,
                direction == Vector3.up || direction == Vector3.down ? Vector3.forward : Vector3.up);
            marker.AddComponent<ConstructionKitConnector>().Configure(face, connectorType, profile, size);
            createdIds.Add(face);
        }

        return createdIds.ToArray();
    }

    /// <summary>Calculates a root-local AABB from transformed mesh bounds, including rotated child meshes.</summary>
    public static bool TryGetLocalRenderBounds(Transform moduleRoot, out Bounds bounds)
    {
        bounds = new Bounds();
        if (moduleRoot == null)
            return false;

        MeshFilter[] filters = moduleRoot.GetComponentsInChildren<MeshFilter>(true);
        bool hasBounds = false;

        foreach (MeshFilter filter in filters)
        {
            if (filter.sharedMesh == null)
                continue;

            Bounds meshBounds = filter.sharedMesh.bounds;
            Vector3 min = meshBounds.min;
            Vector3 max = meshBounds.max;

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 localMeshPoint = new Vector3(
                    (corner & 1) == 0 ? min.x : max.x,
                    (corner & 2) == 0 ? min.y : max.y,
                    (corner & 4) == 0 ? min.z : max.z);

                Vector3 rootLocalPoint = moduleRoot.InverseTransformPoint(
                    filter.transform.TransformPoint(localMeshPoint));

                if (!hasBounds)
                {
                    bounds = new Bounds(rootLocalPoint, Vector3.zero);
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(rootLocalPoint);
                }
            }
        }

        return hasBounds;
    }
}
