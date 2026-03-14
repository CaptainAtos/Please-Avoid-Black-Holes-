using UnityEngine;

public class PlayerGun : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform firePointLeft;
    [SerializeField] private Transform firePointRight;

    [SerializeField] private float shootCooldown = 0.25f;

    private float shootTimer;

    void Update()
    {
        shootTimer -= Time.deltaTime;

        if (Input.GetKey(KeyCode.Space) && shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootCooldown;
        }
    }

    private void Shoot()
    {
        Instantiate(bulletPrefab, firePointLeft.position, firePointLeft.rotation);
        Instantiate(bulletPrefab, firePointRight.position, firePointRight.rotation);
    }
}