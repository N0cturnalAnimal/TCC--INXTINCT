using UnityEngine;

public class Tractor : MonoBehaviour
{
    public Transform tractorSpawnPoint;
    private Vector3 originalPosition;

    public float movementLimit;
    public float maxSpeed = 10f;
    private Rigidbody2D rb;
    public float chaseSpeed = 10f;
    public CameraShake cameraShake;

    public AudioSource deathAudio;

        void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (tractorSpawnPoint != null)
            originalPosition = tractorSpawnPoint.position;
        else
            originalPosition = transform.position;
    }

    void OnEnable()
{
    if (cameraShake != null)
    {
        cameraShake.StartContinuousShake(1f);
    }
}

void OnDisable()
{
    if (cameraShake != null)
    {
        cameraShake.StopShake();
    }
}

    void FixedUpdate()
{
    if (rb == null)
        return;

    rb.linearVelocity = new Vector2(-chaseSpeed, rb.linearVelocity.y);

    if (rb.linearVelocity.magnitude > maxSpeed)
    {
        rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }
}

    void Update()
    {
        if (transform.position.x > movementLimit)
        {
            transform.position = new Vector3(movementLimit, transform.position.y, transform.position.z);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        PlayerRespawn playerRespawn =
            other.GetComponentInParent<PlayerRespawn>();

        if (playerRespawn != null)
        {
            playerRespawn.Respawn(false);
        }
        else
        {
            Debug.LogError("PlayerRespawn não encontrado no jogador!");
        }

        transform.position = originalPosition;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        gameObject.SetActive(false);

        if (deathAudio != null)
            deathAudio.Play();
    }
}

    
public void ResetForPlayerRespawn()
{
    // Restaura a posição inicial do trator
    transform.position = originalPosition;

    // Para o movimento físico
    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    // Desativa o trator até o trigger ativá-lo novamente
    gameObject.SetActive(false);
}

}
