using UnityEngine;
using UnityEngine.Pool;

public class PooledBullets : MonoBehaviour
{
    public float speed;
    public float lifetime;

    private float timer;

    private IObjectPool<PooledBullets> pool;

    public void SetPool(IObjectPool<PooledBullets> owningpool)
    {
        pool = owningpool;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Fire(Vector3 direction)
    {
        timer = 0f;
        transform.forward = direction;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            pool.Release(this);
        }
    }

    private void OnDisable()
    {
        timer = 0;
    }
}
