
using System;
using System.Collections.Generic;
using UnityEngine;

public class ClassicDeathCrateSystem : MonoBehaviour
{
    public static ClassicDeathCrateSystem Instance;

    [Serializable]
    public class CrateItem
    {
        public string itemID;
        public string itemName;
        public int quantity;
        public Sprite icon;
    }

    [Serializable]
    public class DeathCrate
    {
        public string crateID;
        public string ownerID;
        public string ownerName;
        public Vector3 position;
        public List<CrateItem> items = new List<CrateItem>();
        public float createdTime;
        public bool isLooted;
    }

    [Header("Crate Settings")]
    public GameObject cratePrefab;
    public float crateLifetime = 300f;
    public float pickupDistance = 3f;
    public int maximumCrates = 100;

    [Header("Active Crates")]
    public List<DeathCrate> activeCrates =
        new List<DeathCrate>();

    private readonly Dictionary<string, GameObject> crateObjects =
        new Dictionary<string, GameObject>();

    public event Action<DeathCrate> OnCrateCreated;
    public event Action<DeathCrate> OnCrateLooted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        CleanupExpiredCrates();
    }

    public DeathCrate CreateDeathCrate(
        string ownerID,
        string ownerName,
        Vector3 deathPosition,
        List<CrateItem> droppedItems)
    {
        if (activeCrates.Count >= maximumCrates)
            RemoveOldestCrate();

        DeathCrate crate = new DeathCrate
        {
            crateID = Guid.NewGuid().ToString("N"),
            ownerID = ownerID,
            ownerName = ownerName,
            position = deathPosition,
            createdTime = Time.time,
            items = CloneItems(droppedItems),
            isLooted = false
        };

        activeCrates.Add(crate);

        if (cratePrefab != null)
        {
            GameObject obj = Instantiate(
                cratePrefab,
                deathPosition,
                Quaternion.identity
            );

            crateObjects[crate.crateID] = obj;
        }

        OnCrateCreated?.Invoke(crate);

        return crate;
    }

    public DeathCrate FindCrate(string crateID)
    {
        return activeCrates.Find(
            x => x.crateID == crateID
        );
    }

    public bool CanLoot(
        string crateID,
        Vector3 playerPosition)
    {
        DeathCrate crate = FindCrate(crateID);

        if (crate == null || crate.isLooted)
            return false;

        return Vector3.Distance(
            playerPosition,
            crate.position
        ) <= pickupDistance;
    }

    public List<CrateItem> OpenCrate(
        string crateID,
        Vector3 playerPosition)
    {
        if (!CanLoot(crateID, playerPosition))
            return new List<CrateItem>();

        DeathCrate crate = FindCrate(crateID);

        return CloneItems(crate.items);
    }

    public bool LootItem(
        string crateID,
        string itemID,
        int quantity,
        Vector3 playerPosition)
    {
        if (quantity <= 0 ||
            !CanLoot(crateID, playerPosition))
            return false;

        DeathCrate crate = FindCrate(crateID);

        CrateItem item = crate.items.Find(
            x => x.itemID == itemID
        );

        if (item == null || item.quantity < quantity)
            return false;

        item.quantity -= quantity;

        if (item.quantity <= 0)
            crate.items.Remove(item);

        if (crate.items.Count == 0)
            RemoveCrate(crateID);

        OnCrateLooted?.Invoke(crate);

        return true;
    }

    public void RemoveCrate(string crateID)
    {
        DeathCrate crate = FindCrate(crateID);

        if (crate == null)
            return;

        activeCrates.Remove(crate);

        if (crateObjects.TryGetValue(
            crateID, out GameObject obj))
        {
            if (obj != null)
                Destroy(obj);

            crateObjects.Remove(crateID);
        }
    }

    private void CleanupExpiredCrates()
    {
        for (int i = activeCrates.Count - 1; i >= 0; i--)
        {
            DeathCrate crate = activeCrates[i];

            if (Time.time - crate.createdTime >= crateLifetime)
                RemoveCrate(crate.crateID);
        }
    }

    private void RemoveOldestCrate()
    {
        if (activeCrates.Count == 0)
            return;

        DeathCrate oldest = activeCrates[0];

        foreach (DeathCrate crate in activeCrates)
        {
            if (crate.createdTime < oldest.createdTime)
                oldest = crate;
        }

        RemoveCrate(oldest.crateID);
    }

    private List<CrateItem> CloneItems(
        List<CrateItem> source)
    {
        List<CrateItem> result = new List<CrateItem>();

        if (source == null)
            return result;

        foreach (CrateItem item in source)
        {
            if (item == null || item.quantity <= 0)
                continue;

            result.Add(new CrateItem
            {
                itemID = item.itemID,
                itemName = item.itemName,
                quantity = item.quantity,
                icon = item.icon
            });
        }

        return result;
    }

    public void ClearAllCrates()
    {
        List<string> ids = new List<string>();

        foreach (DeathCrate crate in activeCrates)
            ids.Add(crate.crateID);

        foreach (string id in ids)
            RemoveCrate(id);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
