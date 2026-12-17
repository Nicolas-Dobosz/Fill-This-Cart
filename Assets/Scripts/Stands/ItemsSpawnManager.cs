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
                PopulateZone(zone, stand);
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

    private void PopulateZone(Transform zone, StandSpawnZones stand)
    {
        int minCount = Mathf.Max(0, minItemsPerLine);
        int maxCount = Mathf.Max(minCount, maxItemsPerLine);
        int count = Random.Range(minCount, maxCount + 1);

        if (count == 0) return;

        Vector3 worldScale = zone.lossyScale;
        float zoneWidth = Mathf.Abs(worldScale.x);
        float zoneDepth = Mathf.Abs(worldScale.z);

        float halfWidth = Mathf.Max(0.02f, zoneWidth * 0.5f - stand.EdgePadding);
        float halfDepth = Mathf.Max(0.02f, zoneDepth * 0.5f - stand.EdgePadding);

        for (int i = 0; i < count; i++)
        {
            SpawnableItem chosen = PickWeightedItem();
            if (chosen == null || chosen.prefab == null) continue;

            float t = (count == 1) ? 0.5f : (float)i / (count - 1);
            float x = Mathf.Lerp(-halfWidth, halfWidth, t);
            float z = Random.Range(-halfDepth, halfDepth);

            float localX = (zoneWidth > 0.0001f) ? x / zoneWidth : 0f;
            float localZ = (zoneDepth > 0.0001f) ? z / zoneDepth : 0f;

            Vector3 worldPos = zone.TransformPoint(new Vector3(localX, 0f, localZ));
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