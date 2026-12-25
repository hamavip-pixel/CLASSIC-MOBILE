
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;

public class ClassicAccountManager : MonoBehaviour
{
    public static ClassicAccountManager Instance;

    public string LastError { get; private set; }

    private FirebaseAuth auth;
    private FirebaseFirestore db;

    private const string ActiveProfileKey = "CLASSIC_ACTIVE_PROFILE";

    [Serializable]
    public class PlayerProfile
    {
        public string id;
        public string playerName;
        public int level;
        public int coins;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public async Task<bool> InitializeAsync()
    {
        try
        {
            var dependencyStatus =
                await FirebaseApp.CheckAndFixDependenciesAsync();

            if (dependencyStatus != DependencyStatus.Available)
            {
                LastError = "Firebase dependencies are not available.";
                return false;
            }

            auth = FirebaseAuth.DefaultInstance;
            db = FirebaseFirestore.DefaultInstance;

            return true;
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError(e);
            return false;
        }
    }

    // Register a new email account
    public async Task<bool> RegisterAsync(
        string email, string password)
    {
        try
        {
            await auth.CreateUserWithEmailAndPasswordAsync(
                email.Trim(), password);

            return true;
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError(e);
            return false;
        }
    }

    // Login with email and password
    public async Task<bool> LoginAsync(
        string email, string password)
    {
        try
        {
            await auth.SignInWithEmailAndPasswordAsync(
                email.Trim(), password);

            return true;
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError(e);
            return false;
        }
    }

    // Create another game profile under the same email account
    public async Task<PlayerProfile> CreateProfileAsync(
        string playerName)
    {
        try
        {
            if (auth.CurrentUser == null)
                throw new Exception("Please login first.");

            playerName = playerName.Trim();

            if (string.IsNullOrWhiteSpace(playerName))
                throw new Exception("Player name is required.");

            if (playerName.Length < 3 || playerName.Length > 20)
                throw new Exception("Name must be 3-20 characters.");

            string uid = auth.CurrentUser.UserId;

            CollectionReference profiles = db
                .Collection("users")
                .Document(uid)
                .Collection("profiles");

            QuerySnapshot existing = await profiles
                .WhereEqualTo("playerName", playerName)
                .GetSnapshotAsync();

            if (existing.Count > 0)
                throw new Exception("This player name already exists.");

            string profileId = Guid.NewGuid().ToString("N");

            PlayerProfile profile = new PlayerProfile
            {
                id = profileId,
                playerName = playerName,
                level = 1,
                coins = 0
            };

            Dictionary<string, object> data =
                new Dictionary<string, object>
                {
                    { "playerName", profile.playerName },
                    { "level", profile.level },
                    { "coins", profile.coins },
                    { "createdAt", FieldValue.ServerTimestamp }
                };

            await profiles.Document(profileId).SetAsync(data);

            return profile;
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError(e);
            return null;
        }
    }

    // Get all profiles belonging to the logged-in user
    public async Task<List<PlayerProfile>> GetProfilesAsync()
    {
        List<PlayerProfile> result = new List<PlayerProfile>();

        try
        {
            if (auth.CurrentUser == null)
                throw new Exception("Please login first.");

            string uid = auth.CurrentUser.UserId;

            QuerySnapshot snapshot = await db
                .Collection("users")
                .Document(uid)
                .Collection("profiles")
                .GetSnapshotAsync();

            foreach (DocumentSnapshot doc in snapshot.Documents)
            {
                PlayerProfile profile = new PlayerProfile();

                profile.id = doc.Id;
                profile.playerName =
                    doc.ContainsField("playerName")
                    ? doc.GetValue<string>("playerName")
                    : "Player";

                profile.level =
                    doc.ContainsField("level")
                    ? Convert.ToInt32(doc.GetValue<long>("level"))
                    : 1;

                profile.coins =
                    doc.ContainsField("coins")
                    ? Convert.ToInt32(doc.GetValue<long>("coins"))
                    : 0;

                result.Add(profile);
            }
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError(e);
        }

        return result;
    }

    // Switch between game profiles
    public async Task<bool> SwitchProfileAsync(string profileId)
    {
        try
        {
            if (auth.CurrentUser == null)
                throw new Exception("Please login first.");

            string uid = auth.CurrentUser.UserId;

            DocumentSnapshot profile = await db
                .Collection("users")
                .Document(uid)
                .Collection("profiles")
                .Document(profileId)
                .GetSnapshotAsync();

            if (!profile.Exists)
                throw new Exception("Profile not found.");

            PlayerPrefs.SetString(ActiveProfileKey, profileId);
            PlayerPrefs.Save();

            return true;
        }
        catch (Exception e)
        {
            LastError = e.Message;
            Debug.LogError(e);
            return false;
        }
    }

    public string GetActiveProfileId()
    {
        return PlayerPrefs.GetString(ActiveProfileKey, "");
    }

    // Logout from the email account
    public void Logout()
    {
        if (auth != null)
            auth.SignOut();

        PlayerPrefs.DeleteKey(ActiveProfileKey);
    }
}
