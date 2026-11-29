
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int attackDamage = 1;
    private Collider2D hitboxCollider;

    void Awake()
    {
        hitboxCollider = GetComponent<Collider2D>();
        hitboxCollider.enabled = false;
    }

    public void EnableHitbox()
    {
        hitboxCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        hitboxCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Boar enemy = other.GetComponentInParent<Boar>();

        if (enemy != null)
        {
            enemy.TakeDamage(attackDamage);
        }
    }
}
