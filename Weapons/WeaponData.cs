using UnityEngine;

[CreateAssetMenu(fileName = "newWeapon", menuName = "Weapon/New Weapon")]
public class WeaponData : ScriptableObject
{
    [Header("Info")]
    public string weaponName;
    public Sprite sprite;
    public GameObject bulletPrefab;
    public GameObject critBulletPrefab;
    public GameObject miniBulletPrefab;
    [Tooltip("A particle system game object for when the bullet hits an enemy")] public GameObject ImpactEffect;

    [Header("Shooting")]
    public bool isAuto;
    [Tooltip("Raw bullet damage")] public float damage;
    [Tooltip("Bullet damage with regular damage bonuses")] public float damageValue; // can be hidden
    [Tooltip("Bullet damage with bonuses and artifact multiplier based on health")] public float damageWithMultiplier; // can be hidden
    public float fireRate;
    public float fireRateValue;

    [Space]

    [Tooltip("Bullet damage with bonuses multiplier and after crit is calculated")] public float damageWithCritValue; // can be hidden
    [Tooltip("If the Crit Value is lower or equals to crit chance, it crits")] [Range(0, 100)] public float critChance;
    [Range(0, 100)] public float critChanceValue;
    [Tooltip("The Crit value that was randomly selected from 1 to 100")] [Range(0, 100)] public float critValue; // can be hidden
    public float critDamage;
    public float critDamageValue;

    [Space]
    [Tooltip("The amount of projectiles this gun's bullets can penetrate")] public int projectilePenAmount;
    [Tooltip("Pojectile penetration with upgrades")] public int projectilePenAmountValue;

    [Space]
    [Tooltip("Seconds before destroying the bullet")] public float maxDistance;
    public float maxDistanceValue;

    [Space]
    public float bulletSpeed = 40f;
    public float bulletSpeedValue;

    [Header("Reloading")]
    public float currentAmmo;
    [HideInInspector] public bool reloading;
    [Tooltip("Max ammo in a magazine")] public float maxAmmo;
    public float maxAmmoValue;
    [HideInInspector] public float chanceToGetBulletBackValue;
    public float reloadTime;
    public float reloadTimeValue; // can be hidden

    [Header("Spread")]
    [Tooltip("This works almost as recoil but not so much like it either")] public float maxSpread;
    public float maxSpreadValue;

    [Header("Upgrades")]
    [Tooltip("Activates a damage multiplier based on how much health you don't have")] public bool isDamageMultiplying;
    public bool isLastBulletMissile;
    [Range(0, 100)] public float chanceToGetBulletBack;
    [Tooltip("Chooses how many bullet you want in the multi bullet")] [Range(1, 3)] public float isMultiBullet;
    [HideInInspector] public float isMultiBulletValue;
    [Tooltip("Splits bullets upon impact into smaller ones with less damage")] public bool isBulletSplitting;
    [Range(0, 100)][Tooltip("CRIT life steal is always 2x normal one")] public float lifeStealPercentage;
    [Range(0, 100)] public float lifeStealPercentageValue;
    public bool isFireRateHalfLifeOn;
}
