using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public Transform bulletSpawner;
    public UnPooledBullet bulletPrefab;
    public float fireRate;
    private float nextFireTime;
    


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f /fireRate;
            UnPooledBullet bullet = Instantiate(bulletPrefab, bulletSpawner.position, bulletSpawner.rotation);
            bullet.Fire(bulletSpawner.forward);
        }
    }
}
