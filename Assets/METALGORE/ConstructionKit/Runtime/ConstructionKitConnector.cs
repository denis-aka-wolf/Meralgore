using UnityEngine;

/// <summary>Typed connection point used by Construction Kit modules and editor assembly tools.</summary>
[DisallowMultipleComponent]
public sealed class ConstructionKitConnector : MonoBehaviour
{
    private const float DefaultDimensionTolerance = 0.02f;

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
        connectorType = Normalize(type);
        profile = Normalize(connectorProfile);
        dimensions = size;
    }

    public bool IsCompatibleWith(ConstructionKitConnector other, float tolerance = DefaultDimensionTolerance)
    {
        if (other == null)
            return false;

        return AreCompatible(
            connectorType, profile, dimensions,
            other.connectorType, other.profile, other.dimensions,
            tolerance);
    }

    /// <summary>Returns an empty string when the two connector interfaces can mate.</summary>
    public static string GetCompatibilityIssue(
        string typeA, string profileA, Vector2 dimensionsA,
        string typeB, string profileB, Vector2 dimensionsB,
        float tolerance = DefaultDimensionTolerance)
    {
        string normalizedTypeA = Normalize(typeA);
        string normalizedTypeB = Normalize(typeB);
        string normalizedProfileA = Normalize(profileA);
        string normalizedProfileB = Normalize(profileB);

        if (!IsKnownType(normalizedTypeA) || !IsKnownType(normalizedTypeB))
            return "Unknown connector type.";
        if (!AreTypesCompatible(normalizedTypeA, normalizedTypeB))
            return "Connector types are not compatible.";
        if (string.IsNullOrEmpty(normalizedProfileA) || normalizedProfileA != normalizedProfileB)
            return "Connector profiles do not match.";
        if (!IsValidDimension(dimensionsA.x) || !IsValidDimension(dimensionsA.y)
            || !IsValidDimension(dimensionsB.x) || !IsValidDimension(dimensionsB.y))
            return "Connector dimensions must be finite positive values.";
        if (Mathf.Abs(dimensionsA.x - dimensionsB.x) > tolerance
            || Mathf.Abs(dimensionsA.y - dimensionsB.y) > tolerance)
            return "Connector dimensions do not match.";

        return string.Empty;
    }

    public static bool AreCompatible(
        string typeA, string profileA, Vector2 dimensionsA,
        string typeB, string profileB, Vector2 dimensionsB,
        float tolerance = DefaultDimensionTolerance)
    {
        return string.IsNullOrEmpty(GetCompatibilityIssue(
            typeA, profileA, dimensionsA, typeB, profileB, dimensionsB, tolerance));
    }

    public static bool IsKnownType(string type)
    {
        switch (Normalize(type))
        {
            case "WALKWAY":
            case "STRUCTURAL":
            case "SERVICE":
            case "PIPE":
            case "DUCT":
                return true;
            default:
                return false;
        }
    }

    public static bool AreTypesCompatible(string typeA, string typeB)
    {
        string a = Normalize(typeA);
        string b = Normalize(typeB);

        if (!IsKnownType(a) || !IsKnownType(b))
            return false;

        if (a == b)
            return true;

        // Structural supports can carry walkways; service modules may mount to either.
        if ((a == "WALKWAY" && b == "STRUCTURAL")
            || (a == "STRUCTURAL" && b == "WALKWAY"))
            return true;

        if ((a == "SERVICE" && (b == "STRUCTURAL" || b == "WALKWAY"))
            || (b == "SERVICE" && (a == "STRUCTURAL" || a == "WALKWAY")))
            return true;

        return false;
    }

    /// <summary>Calculates a root pose that mates this connector to the target connector.</summary>
    public bool TryGetSnapPose(
        Transform moduleRoot,
        ConstructionKitConnector target,
        out Vector3 rootPosition,
        out Quaternion rootRotation)
    {
        rootPosition = moduleRoot != null ? moduleRoot.position : Vector3.zero;
        rootRotation = moduleRoot != null ? moduleRoot.rotation : Quaternion.identity;

        if (moduleRoot == null || target == null || !IsCompatibleWith(target))
            return false;

        if (transform != moduleRoot && !transform.IsChildOf(moduleRoot))
            return false;

        // Flip the incoming connector around its local up axis: forward opposes the target,
        // while the interface up axes remain aligned and the mating frame has no roll ambiguity.
        Quaternion targetConnectorRotation = target.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
        Quaternion delta = targetConnectorRotation * Quaternion.Inverse(transform.rotation);

        rootRotation = delta * moduleRoot.rotation;
        Vector3 connectorLocalPosition = moduleRoot.InverseTransformPoint(transform.position);
        rootPosition = target.transform.position - rootRotation * connectorLocalPosition;
        return true;
    }

    private static string Normalize(string value)
    {
        return string.IsNullOrEmpty(value) ? string.Empty : value.Trim().ToUpperInvariant();
    }

    private static bool IsValidDimension(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value) && value > 0f;
    }
}
