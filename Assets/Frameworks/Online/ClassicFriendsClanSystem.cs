
using System;
using System.Collections.Generic;
using UnityEngine;

public class ClassicFriendsClanSystem : MonoBehaviour
{
    public static ClassicFriendsClanSystem Instance;

    [Serializable]
    public class Friend
    {
        public string playerID;
        public string playerName;
        public int level;
        public bool isOnline;
        public bool isFavorite;
    }

    [Serializable]
    public class Clan
    {
        public string clanID;
        public string clanName;
        public string clanTag;
        public string leaderID;
        public int level = 1;
        public int clanPoints;
        public List<string> memberIDs = new List<string>();
    }

    [Header("Player")]
    public string localPlayerID = "PLAYER_001";
    public string localPlayerName = "HAMA";

    [Header("Friends")]
    public List<Friend> friends = new List<Friend>();

    [Header("Clan")]
    public Clan currentClan;

    public event Action OnFriendsChanged;
    public event Action OnClanChanged;

    private const string SaveKey = "CM_FRIENDS_CLAN";

    [Serializable]
    private class SaveData
    {
        public List<Friend> friends = new List<Friend>();
        public Clan clan;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadData();
    }

    public bool AddFriend(string id, string name, int level = 1)
    {
        if (string.IsNullOrWhiteSpace(id) ||
            string.IsNullOrWhiteSpace(name))
            return false;

        if (id == localPlayerID || FindFriend(id) != null)
            return false;

        friends.Add(new Friend
        {
            playerID = id,
            playerName = name,
            level = Mathf.Max(1, level),
            isOnline = false
        });

        SaveDataToDevice();
        OnFriendsChanged?.Invoke();

        return true;
    }

    public bool RemoveFriend(string id)
    {
        int removed = friends.RemoveAll(x => x.playerID == id);

        if (removed == 0)
            return false;

        SaveDataToDevice();
        OnFriendsChanged?.Invoke();

        return true;
    }

    public Friend FindFriend(string id)
    {
        return friends.Find(x => x.playerID == id);
    }

    public void SetFriendOnline(string id, bool online)
    {
        Friend friend = FindFriend(id);

        if (friend == null)
            return;

        friend.isOnline = online;

        SaveDataToDevice();
        OnFriendsChanged?.Invoke();
    }

    public void SetFavorite(string id, bool favorite)
    {
        Friend friend = FindFriend(id);

        if (friend == null)
            return;

        friend.isFavorite = favorite;

        SaveDataToDevice();
        OnFriendsChanged?.Invoke();
    }

    public List<Friend> GetOnlineFriends()
    {
        return friends.FindAll(x => x.isOnline);
    }

    public List<Friend> GetFavoriteFriends()
    {
        return friends.FindAll(x => x.isFavorite);
    }

    public bool CreateClan(string name, string tag)
    {
        if (currentClan != null)
            return false;

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(tag))
            return false;

        currentClan = new Clan
        {
            clanID = Guid.NewGuid().ToString("N"),
            clanName = name.Trim(),
            clanTag = tag.Trim().ToUpper(),
            leaderID = localPlayerID,
            level = 1,
            clanPoints = 0
        };

        currentClan.memberIDs.Add(localPlayerID);

        SaveDataToDevice();
        OnClanChanged?.Invoke();

        return true;
    }

    public bool AddClanMember(string playerID)
    {
        if (currentClan == null ||
            string.IsNullOrWhiteSpace(playerID))
            return false;

        if (currentClan.memberIDs.Contains(playerID))
            return false;

        currentClan.memberIDs.Add(playerID);

        SaveDataToDevice();
        OnClanChanged?.Invoke();

        return true;
    }

    public bool RemoveClanMember(string playerID)
    {
        if (currentClan == null)
            return false;

        if (playerID == currentClan.leaderID)
            return false;

        bool removed = currentClan.memberIDs.Remove(playerID);

        if (removed)
        {
            SaveDataToDevice();
            OnClanChanged?.Invoke();
        }

        return removed;
    }

    public bool LeaveClan()
    {
        if (currentClan == null)
            return false;

        if (currentClan.leaderID == localPlayerID &&
            currentClan.memberIDs.Count > 1)
            return false;

        currentClan = null;

        SaveDataToDevice();
        OnClanChanged?.Invoke();

        return true;
    }

    public void AddClanPoints(int points)
    {
        if (currentClan == null)
            return;

        currentClan.clanPoints =
            Mathf.Max(0, currentClan.clanPoints + points);

        currentClan.level =
            Mathf.Clamp(1 + currentClan.clanPoints / 1000, 1, 100);

        SaveDataToDevice();
        OnClanChanged?.Invoke();
    }

    public void SaveDataToDevice()
    {
        SaveData data = new SaveData
        {
            friends = friends,
            clan = currentClan
        };

        PlayerPrefs.SetString(
            SaveKey,
            JsonUtility.ToJson(data)
        );

        PlayerPrefs.Save();
    }

    public void LoadData()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return;

        string json = PlayerPrefs.GetString(SaveKey);

        if (string.IsNullOrEmpty(json))
            return;

        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
            return;

        friends = data.friends ?? new List<Friend>();
        currentClan = data.clan;

        OnFriendsChanged?.Invoke();
        OnClanChanged?.Invoke();
    }

    public void ClearLocalSocialData()
    {
        friends.Clear();
        currentClan = null;

        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();

        OnFriendsChanged?.Invoke();
        OnClanChanged?.Invoke();
    }
}
