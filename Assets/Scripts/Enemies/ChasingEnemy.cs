using UnityEngine;

public class ChasingEnemy : MonoBehaviour
{
    public Transform target;      // player
    public float moveSpeed = 3f;
    public float stopDistance = 2f;
    public float attackRange = 2f;
    public float attackCooldown = 1f;
    public int damage = 1;

    public float lungeDistance = 0.5f;
    public float lungeTime = 0.1f;

    private float lastAttackTime;
    private PlayerHealth playerHealth;
    private bool isLunging = false;

    void Start()
    {
        if (target != null)
        {
            playerHealth = target.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (target == null) return;

        // Don't move while in the middle of a lunge
        if (!isLunging)
        {
            Vector3 targetPos = target.position;
            targetPos.y = transform.position.y;

            Vector3 toTarget = targetPos - transform.position;
            float distance = toTarget.magnitude;

            // Move toward player if outside stop distance
            if (distance > stopDistance)
            {
                Vector3 dir = toTarget.normalized;
                transform.position += dir * moveSpeed * Time.deltaTime;
                transform.forward = dir;
            }

            // Try to attack if within attack range
            if (distance <= attackRange && playerHealth != null)
            {
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    lastAttackTime = Time.time;
                    playerHealth.TakeDamage(damage);
                    StartCoroutine(Lunge());
                }
            }
        }
    }

    private System.Collections.IEnumerator Lunge()
    {
        isLunging = true;

        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * lungeDistance;

        float t = 0f;

        // Forward
        while (t < lungeTime)
        {
            t += Time.deltaTime;
            float lerp = t / lungeTime;
            transform.position = Vector3.Lerp(start, end, lerp);
            yield return null;
        }

        // Back
        t = 0f;
        while (t < lungeTime)
        {
            t += Time.deltaTime;
            float lerp = t / lungeTime;
            transform.position = Vector3.Lerp(end, start, lerp);
            yield return null;
        }

        transform.position = start;
        isLunging = false;
    }
}