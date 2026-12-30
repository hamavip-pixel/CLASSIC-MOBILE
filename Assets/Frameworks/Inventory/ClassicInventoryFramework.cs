
// File: Assets/Frameworks/Inventory/ClassicInventoryFramework.cs

using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class ClassicInventoryItem
{
    public string itemId;
    public string itemName;
    public string itemType;
    public int quantity;
    public int maxStack = 99;

    public ClassicInventoryItem(string id, string name, string type, int amount)
    {
        itemId = id;
        itemName = name;
        itemType = type;
        quantity = amount;
    }
}

public class ClassicInventoryFramework : MonoBehaviour
{
    public static ClassicInventoryFramework Instance { get; private set; }

    [Header("Inventory Settings")]
    public int maximumItems = 500;

    public List<ClassicInventoryItem> items =
        new List<ClassicInventoryItem>();

    public event Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool AddItem(string id, string name, string type, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(id) || amount <= 0)
            return false;

        ClassicInventoryItem existingItem =
            items.Find(item => item.itemId == id);

        if (existingItem != null)
        {
            existingItem.quantity += amount;
        }
        else
        {
            if (items.Count >= maximumItems)
                return false;

            items.Add(new ClassicInventoryItem(id, name, type, amount));
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(string id, int amount = 1)
    {
        if (amount <= 0)
            return false;

        ClassicInventoryItem item =
            items.Find(entry => entry.itemId == id);

        if (item == null || item.quantity < amount)
            return false;

        item.quantity -= amount;

        if (item.quantity <= 0)
            items.Remove(item);

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool HasItem(string id)
    {
        return items.Exists(item => item.itemId == id);
    }

    public int GetItemCount(string id)
    {
        ClassicInventoryItem item =
            items.Find(entry => entry.itemId == id);

        return item != null ? item.quantity : 0;
    }

    public void ClearInventory()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
    }
}
