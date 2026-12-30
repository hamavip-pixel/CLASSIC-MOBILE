
// File: Assets/Frameworks/Weapons/ClassicWeaponFramework.cs

using UnityEngine;
using System;
using System.Collections.Generic;

public enum ClassicWeaponType
{
    AssaultRifle,
    SMG,
    Sniper,
    DMR,
    LMG,
    Shotgun,
    Pistol,
    Melee,
    Bow,
    Throwable
}

[Serializable]
public class ClassicWeapon
{
    public string weaponName;
    public ClassicWeaponType weaponType;
    public int damage;
    public int magazineSize;
    public int currentAmmo;
    public float fireRate;
    public float reloadTime;
    public Sprite weaponImage;
    public GameObject weaponPrefab;

    public ClassicWeapon(
        string name,
        ClassicWeaponType type,
        int damage,
        int ammo,
        float rate,
        float reload)
    {
        weaponName = name;
        weaponType = type;
        this.damage = damage;
        magazineSize = ammo;
        currentAmmo = ammo;
        fireRate = rate;
        reloadTime = reload;
    }
}

public class ClassicWeaponFramework : MonoBehaviour
{
    public static ClassicWeaponFramework Instance { get; private set; }

    public List<ClassicWeapon> weapons = new List<ClassicWeapon>();

    public int selectedWeapon = -1;

    public event Action<ClassicWeapon> OnWeaponChanged;
    public event Action<int> OnAmmoChanged;

    private float nextFireTime;
    private bool isReloading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CreateAllWeapons();
    }

    private void CreateAllWeapons()
    {
        weapons.Clear();

        // Assault Rifles
        Add("M4", ClassicWeaponType.AssaultRifle, 30, 30, .10f, 2.2f);
        Add("AKM", ClassicWeaponType.AssaultRifle, 40, 30, .12f, 2.5f);
        Add("M416", ClassicWeaponType.AssaultRifle, 32, 30, .09f, 2.1f);
        Add("SCAR-L", ClassicWeaponType.AssaultRifle, 31, 30, .10f, 2.3f);
        Add("AUG", ClassicWeaponType.AssaultRifle, 34, 30, .09f, 2.2f);
        Add("Groza", ClassicWeaponType.AssaultRifle, 42, 30, .08f, 2.4f);
        Add("Beryl M762", ClassicWeaponType.AssaultRifle, 42, 30, .09f, 2.5f);

        // SMG
        Add("UMP45", ClassicWeaponType.SMG, 35, 25, .08f, 2.0f);
        Add("UZI", ClassicWeaponType.SMG, 26, 25, .05f, 2.0f);
        Add("Vector", ClassicWeaponType.SMG, 31, 19, .05f, 2.1f);
        Add("Thompson", ClassicWeaponType.SMG, 38, 30, .09f, 2.5f);
        Add("MP5K", ClassicWeaponType.SMG, 33, 30, .08f, 2.2f);

        // Sniper
        Add("AWM", ClassicWeaponType.Sniper, 100, 5, 1.5f, 3.5f);
        Add("M24", ClassicWeaponType.Sniper, 79, 5, 1.3f, 3.2f);
        Add("Kar98K", ClassicWeaponType.Sniper, 75, 5, 1.5f, 3.0f);
        Add("Mosin Nagant", ClassicWeaponType.Sniper, 78, 5, 1.5f, 3.0f);

        // DMR
        Add("Mini14", ClassicWeaponType.DMR, 46, 20, .12f, 2.3f);
        Add("SKS", ClassicWeaponType.DMR, 53, 10, .15f, 2.5f);
        Add("SLR", ClassicWeaponType.DMR, 58, 10, .15f, 3.0f);
        Add("MK14", ClassicWeaponType.DMR, 61, 10, .12f, 3.0f);

        // LMG
        Add("DP-28", ClassicWeaponType.LMG, 51, 47, .10f, 5.0f);
        Add("M249", ClassicWeaponType.LMG, 45, 75, .08f, 6.0f);
        Add("MG3", ClassicWeaponType.LMG, 42, 75, .07f, 6.0f);

        // Shotguns
        Add("S12K", ClassicWeaponType.Shotgun, 95, 5, .25f, 3.0f);
        Add("S686", ClassicWeaponType.Shotgun, 120, 2, .40f, 2.5f);
        Add("S1897", ClassicWeaponType.Shotgun, 100, 5, .70f, 4.0f);
        Add("DBS", ClassicWeaponType.Shotgun, 100, 14, .25f, 4.0f);

        // Pistols
        Add("P92", ClassicWeaponType.Pistol, 35, 15, .20f, 1.8f);
        Add("P1911", ClassicWeaponType.Pistol, 41, 7, .25f, 1.8f);
        Add("R1895", ClassicWeaponType.Pistol, 55, 7, .35f, 2.0f);
        Add("Desert Eagle", ClassicWeaponType.Pistol, 62, 7, .30f, 2.0f);

        // Melee
        Add("Pan", ClassicWeaponType.Melee, 80, 1, .8f, 0f);
        Add("Machete", ClassicWeaponType.Melee, 60, 1, .8f, 0f);
        Add("Crowbar", ClassicWeaponType.Melee, 55, 1, .8f, 0f);

        // Bow
        Add("Crossbow", ClassicWeaponType.Bow, 100, 1, 1.5f, 3.0f);

        // Throwables
        Add("Grenade", ClassicWeaponType.Throwable, 100, 1, 1f, 0f);
        Add("Smoke", ClassicWeaponType.Throwable, 0, 1, 1f, 0f);
        Add("Molotov", ClassicWeaponType.Throwable, 70, 1, 1f, 0f);

        SelectWeapon(0);
    }

    private void Add(
        string name,
        ClassicWeaponType type,
        int damage,
        int ammo,
        float rate,
        float reload)
    {
        weapons.Add(new ClassicWeapon(
            name, type, damage, ammo, rate, reload
        ));
    }

    public void SelectWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        selectedWeapon = index;
        OnWeaponChanged?.Invoke(weapons[index]);
        OnAmmoChanged?.Invoke(weapons[index].currentAmmo);
    }

    public List<ClassicWeapon> GetWeaponsByType(ClassicWeaponType type)
    {
        return weapons.FindAll(w => w.weaponType == type);
    }

    public ClassicWeapon GetSelectedWeapon()
    {
        if (selectedWeapon < 0 || selectedWeapon >= weapons.Count)
            return null;

        return weapons[selectedWeapon];
    }
}
