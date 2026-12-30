using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class ClassicFrameworkItem
{
    public string id;
    public string itemName;
    public string category;
    public Sprite icon;
    public GameObject prefab;
}

public class ClassicInventoryFramework : MonoBehaviour
{
    public List<ClassicFrameworkItem> items =
        new List<ClassicFrameworkItem>();

    public event Action OnInventoryChanged;

    public bool AddItem(ClassicFrameworkItem item)
    {
        if (item == null || string.IsNullOrEmpty(item.id))
            return false;

        if (items.Exists(x => x.id == item.id))
            return false;

        items.Add(item);
        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool RemoveItem(string itemId)
    {
        int index = items.FindIndex(x => x.id == itemId);

        if (index < 0)
            return false;

        items.RemoveAt(index);
        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool HasItem(string itemId)
    {
        return items.Exists(x => x.id == itemId);
    }
}
