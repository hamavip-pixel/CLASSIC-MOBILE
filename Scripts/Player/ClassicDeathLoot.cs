using UnityEngine;
using System.Collections.Generic;

public class ClassicDeathLoot : MonoBehaviour
{
    public List<string> inventory = new List<string>();

    public GameObject lootBoxPrefab;

    public bool isDead = false;

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        if (lootBoxPrefab != null)
        {
            GameObject box = Instantiate(
                lootBoxPrefab,
                transform.position,
                Quaternion.identity
            );

            ClassicLootContainer container =
                box.GetComponent<ClassicLootContainer>();

            if (container != null)
                container.SetItems(inventory);
        }

        inventory.Clear();
    }
}

public class ClassicLootContainer : MonoBehaviour
{
    private List<string> items = new List<string>();

    public void SetItems(List<string> playerItems)
    {
        items = new List<string>(playerItems);
    }

    public List<string> GetItems()
    {
        return items;
    }

    public void TakeItem(string item)
    {
        if (items.Contains(item))
            items.Remove(item);
    }
}
