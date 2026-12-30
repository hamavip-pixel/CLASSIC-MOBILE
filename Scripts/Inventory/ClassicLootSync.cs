using UnityEngine;
using System;
using System.Collections.Generic;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;

public class ClassicLootSync : MonoBehaviour
{
    private FirebaseFirestore db;
    private FirebaseAuth auth;

    private ListenerRegistration lootListener;

    public ClassicLootSystem lootSystem;

    public event Action<string> OnLootUpdated;

    private string UserId
    {
        get
        {
            return auth?.CurrentUser?.UserId;
        }
    }

    private void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;

        StartLootListener();
    }

    public void StartLootListener()
    {
        if (string.IsNullOrEmpty(UserId))
        {
            Debug.LogWarning("HAMA: User not logged in.");
            return;
        }

        DocumentReference userRef =
            db.Collection("users").Document(UserId);

        lootListener = userRef.Listen(snapshot =>
        {
            if (!snapshot.Exists)
                return;

            if (snapshot.ContainsField("inventory"))
            {
                string inventoryJson =
                    snapshot.GetValue<string>("inventory");

                OnLootUpdated?.Invoke(inventoryJson);

                Debug.Log("HAMA: Inventory updated instantly!");
            }
        });
    }

    public void SaveLoot(string itemId)
    {
        if (string.IsNullOrEmpty(UserId))
            return;

        DocumentReference userRef =
            db.Collection("users").Document(UserId);

        Dictionary<string, object> data =
            new Dictionary<string, object>
            {
                {
                    "inventory",
                    FieldValue.ArrayUnion(itemId)
                }
            };

        userRef.UpdateAsync(data).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompletedSuccessfully)
            {
                Debug.Log("HAMA: Loot saved successfully!");
            }
            else
            {
                Debug.LogError("HAMA: Loot save failed!");
            }
        });
    }

    private void OnDestroy()
    {
        lootListener?.Stop();
    }
}
