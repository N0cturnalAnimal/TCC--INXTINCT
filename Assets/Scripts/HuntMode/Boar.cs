
using System.Collections;
using UnityEngine;

public class Boar : MonoBehaviour
{
    public Transform player;
    public float distanceToMove;
    public float distanceToReturn;
    public bool following;
    public float speed = 2;
    private Vector3 OriginalPos;

    [Header("Vida")]
    public int maxHealth = 3;
    private int currentHealth;

    public int damage;

    private Animator animator;
    private Vector3 originalScale;

    public AudioSource idleAudio;
    public AudioSource runningAudio;
    public bool isTemplate = false;

    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;
    private Coroutine flashCoroutine;
    [Header("Som de Dano")]
    public AudioSource damageAudio;

    void Start()
    {
        originalScale = transform.localScale;
        OriginalPos = transform.position;
        following = false;

        animator = GetComponentInChildren<Animator>();

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        originalColors = new Color[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }

        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isTemplate)
            return;

        if (Vector3.Distance(transform.position, player.position) >= distanceToReturn)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, OriginalPos, speed * Time.deltaTime
            );
            following = false;
        }

        if (Vector3.Distance(transform.position, player.position) < distanceToMove)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, player.position, speed * Time.deltaTime
            );
            following = true;
        }

        Flip();

        animator.SetBool("isRunning", following);

        if (following)
        {
            if (idleAudio != null && idleAudio.isPlaying)
                idleAudio.Stop();

            if (runningAudio != null && !runningAudio.isPlaying)
                runningAudio.Play();
        }
        else
        {
            if (runningAudio != null && runningAudio.isPlaying)
                runningAudio.Stop();

            if (idleAudio != null && !idleAudio.isPlaying)
                idleAudio.Play();
        }
    }

    void Flip()
    {
        if (player == null)
            return;

        float direction = player.position.x - transform.position.x;

        if (direction > 0.01f)
            transform.localScale = new Vector3(
                Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );

        else if (direction < -0.01f)
            transform.localScale = new Vector3(
                -Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= amount;
        if (damageAudio != null)
            damageAudio.Play();

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            return;
        }

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashWhite());

        Debug.Log("Inimigo recebeu dano!");

        if (damageAudio != null)
        {
            damageAudio.Play();
        }
        
        for (int i = 0; i < originalColors.Length; i++)
{
    Debug.Log("Cor original do sprite " + i + ": " + originalColors[i]);
}
    }

    IEnumerator FlashWhite()
    {
        foreach (SpriteRenderer sprite in spriteRenderers)
        {
            sprite.color = Color.red;
        }

        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteRenderers[i].color = originalColors[i];
        }

        flashCoroutine = null;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerRespawn p = other.GetComponentInParent<PlayerRespawn>();

        if (p != null)
        {
            p.Damage(damage);
        }
    }
}
