using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject caddie;
    [SerializeField] private Transform spawnPoint1;
    [SerializeField] private Transform spawnPoint2;

    private int _playerCount = 0;
    private Vector3 _caddieSpawnPosition;

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        Transform targetSpawn = (_playerCount % 2 == 0) ? spawnPoint1 : spawnPoint2;
        if (targetSpawn == null) return;

        CharacterController characterController = playerInput.GetComponent<CharacterController>();
        if (characterController != null) characterController.enabled = false;

        playerInput.transform.SetPositionAndRotation(targetSpawn.position, targetSpawn.rotation);

        _caddieSpawnPosition = new Vector3(targetSpawn.position.x, targetSpawn.position.y, targetSpawn.position.z + 5);

        GameObject playerCaddie = Instantiate(caddie, _caddieSpawnPosition, targetSpawn.rotation);

        int assignedLayer = (_playerCount % 2 == 0) ? 6 : 7;
        playerInput.gameObject.layer = assignedLayer;

        if (playerCaddie.TryGetComponent(out CaddieOwner owner)) owner.Initialize(assignedLayer);

        if (characterController != null) characterController.enabled = true;

        _playerCount++;
    }
}