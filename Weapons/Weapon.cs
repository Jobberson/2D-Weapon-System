using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{   
    [Header("References")]
    public UImanager uiManager;
    public PauseManager pauseManager;
    public PlayerStats playerStats;
    public Statistics statistics;
    public ItemsActivator itemsActivator;

    [Space]

    [SerializeField] private List<WeaponData> weaponData = new();
    [SerializeField] private GameObject missilePrefab;

    [Header("Fire Point")]
    [SerializeField] private Transform firePoint; 
    private float rotZ;
    
    [Header("Ammo")]
    [HideInInspector] public float lastTimeReloaded = 0f;
    private float multiBullet;
    private float lastTimeFired;

    [Header("Spread")]
    private float Spread;

    [Header("Sprite")]
    [SerializeField] SpriteRenderer spriteRenderer;

    private bool critChance;
    private int index;
    private float damageMultiplier;
    private bool hasRan;
    private bool hasRan2 = true;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Confined;
        index = System.Convert.ToInt32(ItemsEquippedManager.weapon1);
    }

    private void Start()
    {
        weaponData[index].currentAmmo = weaponData[index].maxAmmoValue;
        weaponData[index].projectilePenAmountValue = weaponData[index].projectilePenAmount;
        spriteRenderer.sprite = weaponData[index].sprite;
    }

    void OnEnable()
    {
        weaponData[index].reloading = false;
    }
    
    private void Update()
    { 
        if(playerStats.isInUpgrade) return;
        if(pauseManager.paused) return;

        
        // rotate weapon towards mouse
        Vector3 difference = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rotZ);

        uiManager.SetAmmoText(weaponData[index].currentAmmo, weaponData[index].maxAmmoValue);

        if(weaponData[index].reloading) return;
        
        if(Input.GetButtonDown("Reload") && weaponData[index].currentAmmo != weaponData[index].maxAmmoValue)
        {
           StartCoroutine(Reload());
           uiManager.SetReloadBar(weaponData[index].reloadTimeValue);
           return;
        }

        if(weaponData[index].currentAmmo <= 0) return;

        #region SHOOTING

        if(weaponData[index].isDamageMultiplying)
            damageMultiplier = 2 - (playerStats.currHealth / playerStats.MaxHealth);
        else
            damageMultiplier = 1;

        weaponData[index].damageWithMultiplier = weaponData[index].damageValue * damageMultiplier; 

        // Input.GetButtonDown if it's semi automatic
        // Input.GetButton if it's fully automatic

        #region FireRateCalculations
        
        if(weaponData[index].isFireRateHalfLifeOn)
        {
            if(playerStats.currHealth < (playerStats.MaxHealth / 2) && !hasRan)
            {
                weaponData[index].fireRateValue *= 1.5f;
                hasRan = true;
                hasRan2 = false;
            }
            else if(playerStats.currHealth >= (playerStats.MaxHealth / 2) && !hasRan2)
            {
                weaponData[index].fireRateValue /= 1.5f;
                hasRan = false;
                hasRan2 = true;
            }
        }

        #endregion
        
        if(weaponData[index].isAuto)
        {
            if(Input.GetButton("Fire1") && Time.time >= lastTimeFired + (1 / weaponData[index].fireRateValue) && !pauseManager.paused) // AUTOMATIC GUNS
            {   
                    Shoot();
                    lastTimeFired = Time.time;

                    if(weaponData[index].isAuto)
                    {
                        Spread = Random.Range(rotZ + weaponData[index].maxSpreadValue, rotZ - weaponData[index].maxSpreadValue);
                        firePoint.rotation = Quaternion.Euler(0f, 0f, Spread); 
                    }
            }
            else if(Input.GetButtonUp("Fire1"))
                {   
                    // reset the spread if not shooting continuously
                    firePoint.rotation = Quaternion.Euler(0f, 0f, rotZ);
                }   
        } else if(Input.GetButtonDown("Fire1") && Time.time >= lastTimeFired + (1 / weaponData[index].fireRateValue) && !pauseManager.paused) // SEMI AUTO GUNS
            {   
                    Shoot();
                    lastTimeFired = Time.time;
            }
            else if(Input.GetButtonUp("Fire1"))
                {   
                    // reset the spread if not shooting continuously
                    firePoint.rotation = Quaternion.Euler(0f, 0f, rotZ);
                }   
    #endregion
    }

    private void Shoot()
    {
        weaponData[index].critValue = Random.Range(1, 100);
        statistics.StatShotsFired();

        if(weaponData[index].critChanceValue != 0 && weaponData[index].critValue <= weaponData[index].critChanceValue)
        {
            critChance = true;
            statistics.StatCritShotsFired();
        }
        else 
            critChance = false;

        if(weaponData[index].isMultiBulletValue == 1)
        {
            // checks if it's gonna be a crit shot
            if(critChance)
                Instantiate(weaponData[index].critBulletPrefab, firePoint.position, firePoint.rotation);
            else
                Instantiate(weaponData[index].bulletPrefab, firePoint.position, firePoint.rotation);
        }
        else if(weaponData[index].isMultiBulletValue == 2)
            {
                multiBullet = rotZ + 3;
                firePoint.rotation = Quaternion.Euler(0f, 0f, multiBullet);

                // checks if it's gonna be a crit shot
                if(critChance)
                    Instantiate(weaponData[index].critBulletPrefab, firePoint.position, firePoint.rotation);
                else
                    Instantiate(weaponData[index].bulletPrefab, firePoint.position, firePoint.rotation);

                multiBullet = rotZ - 3;
                firePoint.rotation = Quaternion.Euler(0f, 0f, multiBullet);

                // checks if it's gonna be a crit shot
                if(critChance)
                    Instantiate(weaponData[index].critBulletPrefab, firePoint.position, firePoint.rotation);
                else
                    Instantiate(weaponData[index].bulletPrefab, firePoint.position, firePoint.rotation);
                
                firePoint.rotation = Quaternion.Euler(0f, 0f, rotZ);

            } else  if(weaponData[index].isMultiBulletValue == 3)
                {
                    // checks if it's gonna be a crit shot
                    if(critChance)
                        Instantiate(weaponData[index].critBulletPrefab, firePoint.position, firePoint.rotation);
                    else
                        Instantiate(weaponData[index].bulletPrefab, firePoint.position, firePoint.rotation);
                    
                    multiBullet = rotZ + 4;
                    firePoint.rotation = Quaternion.Euler(0f, 0f, multiBullet);

                    // checks if it's gonna be a crit shot
                    if(critChance)
                        Instantiate(weaponData[index].critBulletPrefab, firePoint.position, firePoint.rotation);
                    else
                        Instantiate(weaponData[index].bulletPrefab, firePoint.position, firePoint.rotation);

                    multiBullet = rotZ - 4;
                    firePoint.rotation = Quaternion.Euler(0f, 0f, multiBullet);

                    // checks if it's gonna be a crit shot
                    if(critChance)
                        Instantiate(weaponData[index].critBulletPrefab, firePoint.position, firePoint.rotation);
                    else
                        Instantiate(weaponData[index].bulletPrefab, firePoint.position, firePoint.rotation);    

                    firePoint.rotation = Quaternion.Euler(0f, 0f, rotZ);
                }

        weaponData[index].currentAmmo--;

        if(Random.Range(1, 100) <= weaponData[index].chanceToGetBulletBackValue)
        {
            weaponData[index].currentAmmo++;
            statistics.StatBulletsRefunded();
        }
        
        if(weaponData[index].currentAmmo == 0 && weaponData[index].isLastBulletMissile)
            MissileShooting();
    }

    public void MissileShooting()
    {
        Instantiate(missilePrefab, firePoint.position, firePoint.rotation);
    }

#region RELOADING
    private IEnumerator Reload()
    {
        weaponData[index].reloading = true;

        // wait coroutine
        yield return new WaitForSeconds(weaponData[index].reloadTimeValue);

        weaponData[index].currentAmmo = weaponData[index].maxAmmoValue;
        weaponData[index].reloading = false;
    }
    
#endregion
}
