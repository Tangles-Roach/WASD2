using UnityEngine;

public class DummyEnemy : MonoBehaviour
{
    public int health = 3;
    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        // Flash red
        StopAllCoroutines();
        StartCoroutine(HitFlash());

        if (health <= 0)
            Die();
    }

    private System.Collections.IEnumerator HitFlash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        rend.material.color = originalColor;
    }

    void Die()
    {
        Destroy(gameObject);
    }
}