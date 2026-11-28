using UnityEngine;

/// <summary>Typed connection point used by Construction Kit modules and editor assembly tools.</summary>
[DisallowMultipleComponent]
public sealed class ConstructionKitConnector : MonoBehaviour
{
    [SerializeField] private string connectorId;
    [SerializeField] private string connectorType = "STRUCTURAL";
    [SerializeField] private string profile = "RECTANGULAR";
    [SerializeField] private Vector2 dimensions = Vector2.one;

    public string ConnectorId => connectorId;
    public string ConnectorType => connectorType;
    public string Profile => profile;
    public Vector2 Dimensions => dimensions;

    public void Configure(string id, string type, string connectorProfile, Vector2 size)
    {
        connectorId = id;
        connectorType = type;
        profile = connectorProfile;
        dimensions = size;
    }

    public bool IsCompatibleWith(ConstructionKitConnector other, float tolerance = 0.02f)
    {
        if (other == null || connectorType != other.connectorType || profile != other.profile)
            return false;

        return Mathf.Abs(dimensions.x - other.dimensions.x) <= tolerance
            && Mathf.Abs(dimensions.y - other.dimensions.y) <= tolerance;
    }

    /// <summary>Calculates a root pose that aligns this connector with the target connector.</summary>
    public bool TryGetSnapPose(
        Transform moduleRoot,
        ConstructionKitConnector target,
        out Vector3 rootPosition,
        out Quaternion rootRotation)
    {
        rootPosition = moduleRoot != null ? moduleRoot.position : Vector3.zero;
        rootRotation = moduleRoot != null ? moduleRoot.rotation : Quaternion.identity;

        if (moduleRoot == null || !IsCompatibleWith(target))
            return false;

        Quaternion delta = target.transform.rotation
            * Quaternion.FromToRotation(transform.forward, -target.transform.forward)
            * Quaternion.Inverse(transform.rotation);

        rootRotation = delta * moduleRoot.rotation;
        Vector3 connectorLocalPosition = moduleRoot.InverseTransformPoint(transform.position);
        rootPosition = target.transform.position - rootRotation * connectorLocalPosition;
        return true;
    }
}
