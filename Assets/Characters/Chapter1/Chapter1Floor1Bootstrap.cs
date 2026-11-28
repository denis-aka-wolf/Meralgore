using UnityEngine;

public class Chapter1Floor1Bootstrap : MonoBehaviour
{
    [SerializeField] private Transform playerSpawn;

    private Vector3 _spawnPosition;
    private Quaternion _spawnRotation;
    private GameObject _player;

    private void Start()
    {
        if (playerSpawn == null)
        {
            playerSpawn = FindInChildren(transform, "PlayerSpawn");
        }

        _player = GameObject.Find("Player");
        if (_player != null && playerSpawn != null)
        {
            _spawnPosition = playerSpawn.position + Vector3.up * 1.5f;
            _spawnRotation = Quaternion.LookRotation(Vector3.forward);
            TeleportPlayerToStart();
        }
    }

    private static Transform FindInChildren(Transform root, string objectName)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == objectName)
                return child;
        }
        return null;
    }

    private void TeleportPlayerToStart()
    {
        CharacterController controller = _player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        _player.transform.SetPositionAndRotation(_spawnPosition, _spawnRotation);

        Camera mainCamera = Camera.main;
        Transform cameraRoot = _player.transform.Find("CameraRoot");
        if (mainCamera != null && cameraRoot != null)
        {
            mainCamera.transform.SetPositionAndRotation(
                cameraRoot.position + Vector3.up * 1.2f,
                cameraRoot.rotation);
        }

        if (controller != null)
            controller.enabled = true;
    }
}
