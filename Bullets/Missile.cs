using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    private EnemyStats enemy;   

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject ExplosionEffect;
    [SerializeField] private LayerMask enemyLayer;
    
    [Header("Stats")]
    [SerializeField] private float missileSpeed;
    private ParticleSystem particleSys;
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D capsuleCollider2D;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        particleSys = GetComponentInChildren<ParticleSystem>();
        
        rb.linearVelocity = transform.right * missileSpeed;
    }

    private void Update()
    {
        Destroy(gameObject, 10);

        // smokeParticleSystem.transform = gameObject.transform;

        // Destroy(smokeParticleSystem, 8);

        Physics2D.IgnoreLayerCollision(8, 9);
        Physics2D.IgnoreLayerCollision(8, 8);
        Physics2D.IgnoreLayerCollision(8, 11);
        Physics2D.IgnoreLayerCollision(8, 14);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        enemy = hitInfo.GetComponent<EnemyStats>();

        // this is solely to make the missile stop and have no collision so the particles don't get messy 
        rb.linearVelocity = transform.right * 0f;
        rb.gravityScale = 0;
        spriteRenderer.enabled = false;
        capsuleCollider2D.enabled = false;

        Instantiate(ExplosionEffect, transform.position, transform.rotation);
        
        // stops the lauch smoke from continuing 
        var mainModule = particleSys.main;
        mainModule.loop = false;

        // sets the aoe damage area
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1.5f, enemyLayer);

        foreach(Collider2D c in colliders)
        {   
            if(c.GetComponent<EnemyStats>())
            {
                c.GetComponent<EnemyStats>().TakeDamage(100);
            }
        }

        if(enemy != null)
        {
            int shotsHit = PlayerPrefs.GetInt("ShotsHit", 0);
            shotsHit++;
            PlayerPrefs.SetInt("ShotsHit", shotsHit);
            PlayerPrefs.Save();
        }

        Destroy(gameObject, 9);
    }
}
