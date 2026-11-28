using UnityEngine;

/// <summary>Authoring metadata and connector contract for a reusable Construction Kit prefab.</summary>
[DisallowMultipleComponent]
public sealed class ConstructionKitModule : MonoBehaviour
{
    [SerializeField] private string moduleId;
    [SerializeField] private string family;
    [SerializeField, TextArea] private string description;
    [SerializeField] private Vector3 nominalDimensions = Vector3.one;
    [SerializeField] private string[] connectorIds;

    public string ModuleId => moduleId;
    public string Family => family;
    public string Description => description;
    public Vector3 NominalDimensions => nominalDimensions;
    public string[] ConnectorIds => connectorIds;

    public void Configure(string id, string moduleFamily, string moduleDescription, Vector3 dimensions, string[] connectors)
    {
        moduleId = id;
        family = moduleFamily;
        description = moduleDescription;
        nominalDimensions = dimensions;
        connectorIds = connectors;
    }
}
