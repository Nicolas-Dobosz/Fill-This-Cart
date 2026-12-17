using System.Collections.Generic;
using UnityEngine;

public class ItemsSpawnManager : MonoBehaviour
{
    [System.Serializable]
    public class SpawnableItem
    {
        public GameObject prefab;
        [Min(0.01f)] public float weight = 1f;
    }

    [SerializeField] private List<SpawnableItem> items = new List<SpawnableItem>();

    [Min(0)] [SerializeField] private int minItemsPerLine = 2;
    [Min(0)] [SerializeField] private int maxItemsPerLine = 4;

    [SerializeField] private Transform spawnedParent;

    private readonly List<GameObject> _spawnedItems = new List<GameObject>();

    private void Start()
    {
        SpawnAllItems();
    }

    public void SpawnAllItems()
    {
        ClearSpawnedItems();

        if (items == null || items.Count == 0) return;

        if (spawnedParent == null)
        {
            spawnedParent = new GameObject("Spawned_Stand_Items").transform;
        }

        StandSpawnZones[] stands = FindObjectsByType<StandSpawnZones>(FindObjectsSortMode.None);

        foreach (StandSpawnZones stand in stands)
        {
            if (stand == null || stand.SpawnZones == null) continue;

            foreach (Transform zone in stand.SpawnZones)
            {
                if (zone == null) continue;
                PopulateZone(zone);
            }
        }
    }

    public void ClearSpawnedItems()
    {
        for (int i = _spawnedItems.Count - 1; i >= 0; i--)
        {
            if (_spawnedItems[i] != null)
            {
                if (Application.isPlaying)
                    Destroy(_spawnedItems[i]);
                else
                    DestroyImmediate(_spawnedItems[i]);
            }
        }
        _spawnedItems.Clear();
    }

    private void PopulateZone(Transform zone)
    {
        int count = Random.Range(minItemsPerLine, maxItemsPerLine + 1);

        float halfLength = (zone.lossyScale.z * 0.5f) - 0.75f;

        List<Vector3> placedPositions = new List<Vector3>();

        for (int i = 0; i < count; i++)
        {
            SpawnableItem chosen = PickWeightedItem();

            Vector3 worldPos = Vector3.zero;
            bool validPos = false;

            for (int attempt = 0; attempt < 10; attempt++)
            {
                float z = Random.Range(-halfLength, halfLength);

                Vector3 localPos = new Vector3(0f, 0f, z / zone.lossyScale.z);
                worldPos = zone.TransformPoint(localPos);

                bool overlaps = false;
                for (int j = 0; j < placedPositions.Count; j++)
                {
                    if (Vector3.Distance(worldPos, placedPositions[j]) < 0.5f)
                    {
                        overlaps = true;
                        break;
                    }
                }

                if (!overlaps)
                {
                    validPos = true;
                    break;
                }
            }

            if (!validPos) continue;

            placedPositions.Add(worldPos);

            GameObject instance = Instantiate(chosen.prefab, worldPos, zone.rotation, spawnedParent);
            SnapBottomToHeight(instance, zone.position.y);
            _spawnedItems.Add(instance);
        }
    }

    private SpawnableItem PickWeightedItem()
    {
        float totalWeight = 0f;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null && items[i].prefab != null)
                totalWeight += items[i].weight;
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < items.Count; i++)
        {
            SpawnableItem item = items[i];
            if (item == null || item.prefab == null) continue;

            cumulative += item.weight;
            if (roll <= cumulative)
                return item;
        }

        return null;
    }

    private void SnapBottomToHeight(GameObject instance, float targetY)
    {
        Physics.SyncTransforms();

        Collider col = instance.GetComponentInChildren<Collider>();
        if (col != null)
        {
            instance.transform.position += new Vector3(0f, targetY - col.bounds.min.y, 0f);
            return;
        }

        Renderer rend = instance.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            instance.transform.position += new Vector3(0f, targetY - rend.bounds.min.y, 0f);
        }
    }
}