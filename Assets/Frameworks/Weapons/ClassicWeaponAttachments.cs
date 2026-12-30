
using System;
using System.Collections.Generic;
using UnityEngine;

public class ClassicWeaponAttachments : MonoBehaviour
{
    public static ClassicWeaponAttachments Instance;

    public enum AttachmentType
    {
        Scope,
        Muzzle,
        Grip,
        Magazine,
        Stock,
        Laser
    }

    [Serializable]
    public class Attachment
    {
        public string id;
        public string attachmentName;
        public AttachmentType type;
        public Sprite image;

        [Header("Weapon Bonuses")]
        public float recoilMultiplier = 1f;
        public float aimSpeedMultiplier = 1f;
        public float reloadSpeedMultiplier = 1f;
        public float stabilityBonus = 0f;
        public int extraAmmo = 0;
    }

    [Header("Available Attachments")]
    public List<Attachment> availableAttachments =
        new List<Attachment>();

    [Header("Equipped Attachments")]
    public List<Attachment> equippedAttachments =
        new List<Attachment>();

    public event Action OnAttachmentsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CreateDefaultAttachments();
        LoadAttachments();
    }

    private void CreateDefaultAttachments()
    {
        availableAttachments.Clear();

        Add("scope_red", "Red Dot", AttachmentType.Scope,
            1f, 1.05f, 1f, 0f, 0);

        Add("scope_holo", "Holographic", AttachmentType.Scope,
            1f, 1f, 1f, 0f, 0);

        Add("scope_2x", "2x Scope", AttachmentType.Scope,
            1f, 0.95f, 1f, 0f, 0);

        Add("scope_3x", "3x Scope", AttachmentType.Scope,
            1f, 0.90f, 1f, 0f, 0);

        Add("scope_4x", "4x Scope", AttachmentType.Scope,
            1f, 0.85f, 1f, 0f, 0);

        Add("scope_6x", "6x Scope", AttachmentType.Scope,
            1f, 0.75f, 1f, 0f, 0);

        Add("scope_8x", "8x Scope", AttachmentType.Scope,
            1f, 0.65f, 1f, 0f, 0);

        Add("muzzle_suppressor", "Suppressor",
            AttachmentType.Muzzle, 0.98f, 1f, 1f, 0f, 0);

        Add("muzzle_compensator", "Compensator",
            AttachmentType.Muzzle, 0.75f, 1f, 1f, 0.1f, 0);

        Add("muzzle_flash", "Flash Hider",
            AttachmentType.Muzzle, 0.90f, 1f, 1f, 0.05f, 0);

        Add("grip_vertical", "Vertical Grip",
            AttachmentType.Grip, 0.75f, 1f, 1f, 0.2f, 0);

        Add("grip_angled", "Angled Grip",
            AttachmentType.Grip, 0.85f, 1.08f, 1f, 0.1f, 0);

        Add("grip_half", "Half Grip",
            AttachmentType.Grip, 0.85f, 1f, 1f, 0.15f, 0);

        Add("grip_thumb", "Thumb Grip",
            AttachmentType.Grip, 0.95f, 1.15f, 1f, 0.05f, 0);

        Add("mag_extended", "Extended Magazine",
            AttachmentType.Magazine, 1f, 1f, 1f, 0f, 10);

        Add("mag_quick", "Quickdraw Magazine",
            AttachmentType.Magazine, 1f, 1f, 0.80f, 0f, 0);

        Add("mag_extended_quick", "Extended Quickdraw",
            AttachmentType.Magazine, 1f, 1f, 0.85f, 0f, 10);

        Add("stock_tactical", "Tactical Stock",
            AttachmentType.Stock, 0.85f, 1.05f, 1f, 0.15f, 0);

        Add("laser", "Laser Sight",
            AttachmentType.Laser, 1f, 1.05f, 1f, 0.1f, 0);
    }

    private void Add(
        string id,
        string name,
        AttachmentType type,
        float recoil,
        float aimSpeed,
        float reloadSpeed,
        float stability,
        int ammo)
    {
        availableAttachments.Add(new Attachment
        {
            id = id,
            attachmentName = name,
            type = type,
            recoilMultiplier = recoil,
            aimSpeedMultiplier = aimSpeed,
            reloadSpeedMultiplier = reloadSpeed,
            stabilityBonus = stability,
            extraAmmo = ammo
        });
    }

    public bool EquipAttachment(string attachmentID)
    {
        Attachment attachment =
            availableAttachments.Find(x => x.id == attachmentID);

        if (attachment == null)
            return false;

        equippedAttachments.RemoveAll(
            x => x.type == attachment.type
        );

        equippedAttachments.Add(attachment);

        SaveAttachments();
        OnAttachmentsChanged?.Invoke();

        return true;
    }

    public void RemoveAttachment(AttachmentType type)
    {
        equippedAttachments.RemoveAll(x => x.type == type);

        SaveAttachments();
        OnAttachmentsChanged?.Invoke();
    }

    public Attachment GetEquippedAttachment(AttachmentType type)
    {
        return equippedAttachments.Find(x => x.type == type);
    }

    public List<Attachment> GetAttachmentsByType(AttachmentType type)
    {
        return availableAttachments.FindAll(x => x.type == type);
    }

    public float GetRecoilMultiplier()
    {
        float result = 1f;

        foreach (Attachment item in equippedAttachments)
            result *= item.recoilMultiplier;

        return result;
    }

    public float GetAimSpeedMultiplier()
    {
        float result = 1f;

        foreach (Attachment item in equippedAttachments)
            result *= item.aimSpeedMultiplier;

        return result;
    }

    public float GetReloadSpeedMultiplier()
    {
        float result = 1f;

        foreach (Attachment item in equippedAttachments)
            result *= item.reloadSpeedMultiplier;

        return result;
    }

    public float GetStabilityBonus()
    {
        float result = 0f;

        foreach (Attachment item in equippedAttachments)
            result += item.stabilityBonus;

        return result;
    }

    public int GetExtraAmmo()
    {
        int result = 0;

        foreach (Attachment item in equippedAttachments)
            result += item.extraAmmo;

        return result;
    }

    public void ClearAllAttachments()
    {
        equippedAttachments.Clear();

        SaveAttachments();
        OnAttachmentsChanged?.Invoke();
    }

    private void SaveAttachments()
    {
        string data = "";

        foreach (Attachment item in equippedAttachments)
        {
            data += item.id + ",";
        }

        PlayerPrefs.SetString("CM_WeaponAttachments", data);
        PlayerPrefs.Save();
    }

    private void LoadAttachments()
    {
        equippedAttachments.Clear();

        string data = PlayerPrefs.GetString(
            "CM_WeaponAttachments", ""
        );

        string[] ids = data.Split(',');

        foreach (string id in ids)
        {
            if (string.IsNullOrEmpty(id))
                continue;

            Attachment item =
                availableAttachments.Find(x => x.id == id);

            if (item != null &&
                !equippedAttachments.Exists(x => x.type == item.type))
            {
                equippedAttachments.Add(item);
            }
        }
    }
}
