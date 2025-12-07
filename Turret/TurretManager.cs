using UnityEngine;

public class TurretManager : MonoBehaviour
{
    public bool isTurretItemActivated;
    [SerializeField] private GameObject turretPrefab;
    [SerializeField] private float turretCooldown;
    private GameObject player;
    private float timer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        timer = turretCooldown;
    }

    void Update()
    {
        if(isTurretItemActivated)
        {
            if(timer <= turretCooldown)
                timer += Time.deltaTime;

            if(timer >= turretCooldown && Input.GetKeyDown(KeyCode.E))
            {
                Instantiate(turretPrefab, player.transform.position, Quaternion.identity);
                timer = 0f;
            }
        }
    }
}
