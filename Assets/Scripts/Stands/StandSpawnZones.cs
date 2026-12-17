using UnityEngine;

public class StandSpawnZones : MonoBehaviour
{
    [SerializeField] private Transform[] spawnZones;

    public Transform[] SpawnZones => spawnZones;
}