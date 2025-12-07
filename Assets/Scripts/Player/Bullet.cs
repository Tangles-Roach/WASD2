using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 2f;
    private Vector3 direction;

    public void Init(Vector3 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        DummyEnemy DummyEnemy = other.GetComponent<DummyEnemy>();
        if (DummyEnemy != null)
        {
            DummyEnemy.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}