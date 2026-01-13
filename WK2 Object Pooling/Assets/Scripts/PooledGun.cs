using UnityEngine;
using UnityEngine.Pool;


public class PooledGun : MonoBehaviour
{
    public PooledBullets bulletPrefabs;
    public Transform bulletSpawner;
    public float fireRate;
    private float nextFireTime;

    // Pooled Settings
    private bool collectionCheck = true;
    private int defaultCapacity = 32;
    private int maxCapacity = 200;
        
    private IObjectPool<PooledBullets> pool;

    private void Awake()
    {
        pool = new ObjectPool<PooledBullets>(
            createFunc: CreateBullet, 
            actionOnGet: OnGetBullet,
            actionOnRelease: OnReleaseBullet,
            actionOnDestroy: OnDestroyBullet,
            collectionCheck: collectionCheck,
            defaultCapacity: defaultCapacity,
            maxSize: maxCapacity);
    }

    private PooledBullets CreateBullet()
    {
        PooledBullets bullet = Instantiate(bulletPrefabs);
        bullet.SetPool( pool );
        return bullet;
    }

    private void OnGetBullet(PooledBullets bullet)
    {
        //called whenever pool hands an object out
        bullet.gameObject.SetActive(true);
    }  

    private void OnDestroyBullet(PooledBullets bullet)
    {
        Destroy(bullet.gameObject);
    }
    private void OnReleaseBullet(PooledBullets bullet)
    {
        bullet.gameObject.SetActive(false);
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / fireRate;
           PooledBullets _bullet = pool.Get();
            _bullet.transform.SetPositionAndRotation(bulletSpawner.position, bulletSpawner.rotation);
            _bullet.Fire(bulletSpawner.forward);
        }
    }
}
