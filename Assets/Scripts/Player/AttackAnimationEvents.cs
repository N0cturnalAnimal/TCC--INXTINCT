using UnityEngine;

public class AttackAnimationEvents : MonoBehaviour
{
    private AttackHitbox hitbox;

    void Awake()
    {
        hitbox = GetComponentInParent<PlayerController>()
            .GetComponentInChildren<AttackHitbox>();
    }

    public void EnableAttackHitbox()
    {
        if (hitbox != null)
            hitbox.EnableHitbox();
    }

    public void DisableAttackHitbox()
    {
        if (hitbox != null)
            hitbox.DisableHitbox();
    }
}
