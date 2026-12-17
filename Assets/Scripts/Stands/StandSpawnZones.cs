using UnityEngine;

public class StandSpawnZones : MonoBehaviour
{
    [SerializeField] private Transform[] spawnZones;

    [SerializeField] private float edgePadding = 0.1f;

    public Transform[] SpawnZones => spawnZones;
    public float EdgePadding => edgePadding;
}