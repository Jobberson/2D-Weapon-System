using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<WeaponData> weaponData = new();
    private EnemyStats enemy; 
    
    [Header("Bullet Rigidbody")]
    private Rigidbody2D rb;
    private int index;

    // mini bullets
    [SerializeField] private int numberOfMiniProjectiles;
    private const float radius = 1f;
    [SerializeField] private int maxPenetrations; // Maximum number of enemy bullets the player bullet can penetrate
    private int penetrationsRemaining; // Number of penetrations remaining

    void Awake()
    {
        index = System.Convert.ToInt32(ItemsEquippedManager.weapon1);
    }

    void Start()
    {
        penetrationsRemaining = maxPenetrations;

        if(gameObject.name != "BetterPlayerBullet(mini)")
        {
            rb = GetComponent<Rigidbody2D>();
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            if(weaponData[index].critChanceValue != 0 && weaponData[index].critValue <= weaponData[index].critChanceValue)
            {
                weaponData[index].damageWithCritValue = weaponData[index].damageWithMultiplier + ((weaponData[index].critDamageValue / 100) * weaponData[index].damageWithMultiplier);
            }
            else
            {
                weaponData[index].damageWithCritValue = weaponData[index].damageWithMultiplier;
            }
        }
    }

    private void Update()
    {
        rb.linearVelocity = transform.right * weaponData[index].bulletSpeedValue;
        Destroy(gameObject, weaponData[index].maxDistanceValue);
        Physics2D.IgnoreLayerCollision(8, 9);
        Physics2D.IgnoreLayerCollision(8, 8);
        Physics2D.IgnoreLayerCollision(8, 14);
    }

    // it doesn't work
    private void SpawnProjectile(int numberOfBullets)
    {
        float angleStep = 360f / numberOfBullets;
        float angle = 0f;

        for (int i = 0; i <= numberOfBullets - 1; i++)
        {
            // direction calculations
            float projectileDirXPosition = transform.position.x + Mathf.Sin((angle * Mathf.PI) / 180) * radius;
            float projectileDirYPosition = transform.position.y + Mathf.Cos((angle * Mathf.PI) / 180) * radius;

            Vector3 projectileVector = new(projectileDirXPosition, projectileDirYPosition, 0);
            Vector3 projectileMoveDirection = (projectileVector - transform.position).normalized * (weaponData[index].bulletSpeedValue + 5);

            GameObject tempObj = Instantiate(weaponData[index].miniBulletPrefab, transform.position, Quaternion.identity);
            tempObj.GetComponent<Rigidbody2D>().linearVelocity = (Vector2)projectileMoveDirection;

            //Destroy(tempObj, 5);

            angle += angleStep;
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {   
        if(gameObject.name != "BetterPlayerBullet(mini)(Clone)" && weaponData[index].isBulletSplitting)
        {
            SpawnProjectile(numberOfMiniProjectiles);
        } 
        
        if(hitInfo.TryGetComponent<EnemyStats>(out enemy))
        {
            enemy.TakeDamage(weaponData[index].damageWithCritValue);
            Instantiate(weaponData[index].ImpactEffect, transform.position, transform.rotation);
            
            int shotsHit = PlayerPrefs.GetInt("ShotsHit", 0);
            shotsHit++;
            PlayerPrefs.SetInt("ShotsHit", shotsHit);
            PlayerPrefs.Save();

            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D hitInfo) 
    {
        if(hitInfo.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
            return;
        }

        // it doesn't work still but almost
        // when there's 2 max penetrations
        // sometimes it bugs a 4 bullet that randomly gets bumped
        // gotta try to fix that too
        
        // Check if the collided object is an enemy bullet and there are remaining penetrations
        if (hitInfo.collider.CompareTag("EnemyBullet") && penetrationsRemaining > 0)
        {
            // Destroy the enemy bullet
            Destroy(hitInfo.gameObject);

            // Decrement the remaining penetrations
            penetrationsRemaining--;
        }
        else if (penetrationsRemaining <= 0 )
        {
            // Destroy the enemy bullet
            Destroy(hitInfo.gameObject);

            // Destroy the player bullet if it collides with something other than an enemy bullet
            Destroy(gameObject);
        }

        if(!hitInfo.collider.CompareTag("EnemyBullet")) 
            Destroy(gameObject);

        // // Ensure that the velocity of the bullet remains unchanged after collision
        // Rigidbody2D rb = GetComponent<Rigidbody2D>();
        // rb.velocity = rb.velocity.normalized * weaponData[index].bulletSpeedValue; // Normalize and scale the velocity
    }
}
