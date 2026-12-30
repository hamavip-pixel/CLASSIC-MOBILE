using UnityEngine;
using System;
using System.Collections.Generic;

public enum ClassicItemType
{
    Helmet,
    Backpack,
    Vest,
    Outfit,
    Hair,
    Face,
    Weapon,
    Skin
}

[Serializable]
public class ClassicLootItem
{
    public string itemId;
    public string itemName;
    public ClassicItemType type;
    public int rarity;
    public Sprite icon;
    public GameObject prefab;
}

[Serializable]
public class ClassicCrate
{
    public string crateId;
    public string crateName;
    public List<ClassicLootItem> rewards;
}

public class ClassicLootSystem : MonoBehaviour
{
    public List<ClassicItemType> inventory =
        new List<ClassicItemType>();

    public ClassicCrate[] crates;

    public event Action<ClassicLootItem> OnItemReceived;

    public ClassicLootItem OpenCrate(string crateId)
    {
        ClassicCrate crate =
            Array.Find(crates, x => x.crateId == crateId);

        if (crate == null || crate.rewards.Count == 0)
            return null;

        ClassicLootItem item =
            crate.rewards[UnityEngine.Random.Range(
                0, crate.rewards.Count)];

        OnItemReceived?.Invoke(item);

        return item;
    }
}
