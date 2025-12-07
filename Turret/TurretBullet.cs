using UnityEngine;

public class TurretBullet : MonoBehaviour
{
    public TurretStats turretStats;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject impactEffect;
    private EnemyStats enemy;
    
    void Start()
    {
        rb.linearVelocity = transform.right * 50;
    }

    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        enemy = hitInfo.GetComponent<EnemyStats>();

        if(enemy != null)
        {
            enemy.TakeDamage(15);
            Instantiate(impactEffect, transform.position, transform.rotation);
        }

        Destroy(gameObject);
    }
}
