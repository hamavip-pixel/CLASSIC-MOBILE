using UnityEngine;

public enum ItemType
{
    Helmet,
    Backpack,
    Vest,
    Medkit,
    Ammo,
    Weapon
}

[System.Serializable]
public class ClassicItem
{
    public string itemName;
    public ItemType itemType;
    public int level;
    public int capacity;
    public Sprite icon;
}

public class ClassicItems : MonoBehaviour
{
    public ClassicItem[] items =
    {
        new ClassicItem
        {
            itemName = "Helmet Lv.1",
            itemType = ItemType.Helmet,
            level = 1
        },
        new ClassicItem
        {
            itemName = "Helmet Lv.2",
            itemType = ItemType.Helmet,
            level = 2
        },
        new ClassicItem
        {
            itemName = "Helmet Lv.3",
            itemType = ItemType.Helmet,
            level = 3
        },
        new ClassicItem
        {
            itemName = "Backpack Lv.1",
            itemType = ItemType.Backpack,
            level = 1,
            capacity = 150
        },
        new ClassicItem
        {
            itemName = "Backpack Lv.2",
            itemType = ItemType.Backpack,
            level = 2,
            capacity = 200
        },
        new ClassicItem
        {
            itemName = "Backpack Lv.3",
            itemType = ItemType.Backpack,
            level = 3,
            capacity = 250
        },
        new ClassicItem
        {
            itemName = "Vest Lv.1",
            itemType = ItemType.Vest,
            level = 1
        },
        new ClassicItem
        {
            itemName = "Vest Lv.2",
            itemType = ItemType.Vest,
            level = 2
        },
        new ClassicItem
        {
            itemName = "Vest Lv.3",
            itemType = ItemType.Vest,
            level = 3
        }
    };
}
