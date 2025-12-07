using UnityEngine;

public class TurretStats : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] float turretHeadMaxRotationSpeed;
    [SerializeField] GameObject turretHead;

    [Header("Shooting")]
    [SerializeField] GameObject turretBulletPrefab;
    [SerializeField] Transform firePoint;
    private float rotZ;
    private float angleRef;
    private float timer;
    

    void Update()
    {
        FindClosestEnemy();

        Destroy(gameObject, 30);

        Physics2D.IgnoreLayerCollision(15, 11); // turret and enemy bullet
        Physics2D.IgnoreLayerCollision(15, 10); // turret and enemy
        Physics2D.IgnoreLayerCollision(16, 11); // turret bullet and enemy bullet
        Physics2D.IgnoreLayerCollision(8, 16);  // bullet and turret bullet
        Physics2D.IgnoreLayerCollision(16, 16); // turret bullet
        Physics2D.IgnoreLayerCollision(15, 16); // turret bullet and turret
        Physics2D.IgnoreLayerCollision(15, 8);  // turret and bullet
    }

    void FindClosestEnemy()
    {
        float distanceToClosestEnemy = Mathf.Infinity;
        EnemyStats[] allEnemies = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);
        EnemyStats closestEnemy = null; 

        foreach(EnemyStats currentEnemy in allEnemies)
        {
            float distanceToEnemy = (currentEnemy.transform.position - this.transform.position).sqrMagnitude;

            if(distanceToEnemy < distanceToClosestEnemy)
            {
                distanceToClosestEnemy = distanceToEnemy;
                closestEnemy = currentEnemy;
            }
        }
        
        LookToClosestEnemy(closestEnemy, distanceToClosestEnemy);
        Debug.DrawLine(this.transform.position, closestEnemy.transform.position);
    }

    private void LookToClosestEnemy(EnemyStats closestEnemyToLook, float distanceToEnemy)
    {
        Vector3 difference = closestEnemyToLook.transform.position - turretHead.transform.position;
        rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;

        if(distanceToEnemy < 375)
        {
            float angle = Mathf.SmoothDampAngle(turretHead.transform.eulerAngles.z, rotZ, ref angleRef, 0.05f, turretHeadMaxRotationSpeed);
            turretHead.transform.eulerAngles = new Vector3(0, 0, angle);
            TurretShoot();
        }
        else 
        {
            float defaultAngle = Mathf.SmoothDampAngle(turretHead.transform.eulerAngles.z, 0, ref angleRef, 1f, turretHeadMaxRotationSpeed);
            turretHead.transform.eulerAngles = new Vector3(0, 0, defaultAngle);
        }
    }

    void TurretShoot()
    {
        timer += Time.deltaTime;

        if(timer > 0.5f)
        {
            timer = 0f;

            Instantiate(turretBulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}
