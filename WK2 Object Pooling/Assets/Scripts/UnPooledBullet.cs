using UnityEngine;

public class UnPooledBullet : MonoBehaviour
{
    public float speed;
    public float lifetime;
    private float timer;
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
            Destroy(gameObject);
        }
    }
}
