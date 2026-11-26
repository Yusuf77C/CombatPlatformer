
using UnityEngine;

public class OkcuEnemy : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 1.2f;
    [SerializeField] private float patrolDistance = 4f;
    [SerializeField] private float patrolWaitTime = 3f;

    [Header("Arrow")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform firePoint;

    [Header("Attack Settings")]
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private float attackCooldown = 2f;

    private Animator animator;
    private Rigidbody2D rb;

    [Header("Health")]
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private UnityEngine.UI.Image healthBarFill;


    private SpriteRenderer spriteRenderer;
    private Color normalColor;


    [Header("Damage Effect")]
    [SerializeField] private ParticleSystem bloodEffect;
    [SerializeField] private float bloodOffsetX = 0.1f;
    [SerializeField] private float bloodOffsetY = 1.9f;


    [Header("Death")]
    [SerializeField] private float destroyDelay = 6f;

    private int currentHealth;
    private bool isDead;

    private float nextAttackTime;

    private Vector2 patrolLeftPoint;
    private Vector2 patrolRightPoint;

    private bool movingRight = true;
    private bool isWaiting;
    private float waitTimer;

    private Vector3 originalScale;

    private void Awake()
    {
        currentHealth = maxHealth;

        healthBarFill.fillAmount = 1f;
        healthBarFill.transform.parent.parent.gameObject.SetActive(false);

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        normalColor = spriteRenderer.color;

        originalScale = transform.localScale;

        patrolLeftPoint = new Vector2(
            transform.position.x - patrolDistance,
            transform.position.y
        );

        patrolRightPoint = new Vector2(
            transform.position.x + patrolDistance,
            transform.position.y
        );
    }

    private void Update()
    {
        // Okçu öldüyse hiçbir hareket veya yön değiştirme işlemi yapma
        if (isDead)
            return;

        if (player == null)
        {
            DevriyeGez();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // Oyuncu algılama alanındaysa
        if (distance <= detectionRange)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animator.SetFloat("Speed", 0f);

            // Oyuncuya dön
            OyuncuyaDon();

            // Saldırı zamanı geldiyse
            if (Time.time >= nextAttackTime)
            {
                animator.SetTrigger("Attack");
                nextAttackTime = Time.time + attackCooldown;
            }

            return;
        }

        // Oyuncu menzil dışındaysa devriyeye devam et
        DevriyeGez();
    }


    private void DevriyeGez()
    {
        if (isWaiting)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animator.SetFloat("Speed", 0f);

            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                movingRight = !movingRight;
            }

            return;
        }

        float targetX = movingRight
            ? patrolRightPoint.x
            : patrolLeftPoint.x;

        float direction = movingRight ? 1f : -1f;

        float distance = Mathf.Abs(targetX - transform.position.x);

        if (distance <= 0.05f)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);

            isWaiting = true;
            waitTimer = patrolWaitTime;

            animator.SetFloat("Speed", 0f);
            return;
        }

        YonDegistir(direction);

        rb.velocity = new Vector2(
            direction * patrolSpeed,
            rb.velocity.y
        );

        animator.SetFloat(
            "Speed",
            Mathf.Abs(rb.velocity.x)
        );
    }

    private void OyuncuyaDon()
    {
        float directionX = player.position.x - transform.position.x;

        if (directionX > 0)
            YonDegistir(1f);
        else if (directionX < 0)
            YonDegistir(-1f);
    }

    private void YonDegistir(float direction)
    {
        transform.localScale = new Vector3(
            Mathf.Abs(originalScale.x) * direction,
            originalScale.y,
            originalScale.z
        );
    }



    public void HasarAl(int hasar)
    {
        if (isDead)
            return;

        currentHealth -= hasar;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (healthBarFill != null)
        {
            healthBarFill.transform.parent.parent.gameObject.SetActive(true);
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Olum();
            return;
        }

        StartCoroutine(HasarParlamasi());

        if (bloodEffect != null)
        {
            float yon = Mathf.Sign(transform.localScale.x);

            bloodEffect.transform.position = new Vector3(
                transform.position.x + bloodOffsetX * yon,
                transform.position.y + bloodOffsetY,
                bloodEffect.transform.position.z
            );

            bloodEffect.transform.rotation = Quaternion.Euler(
                0f, 0f, yon > 0 ? 0f : 180f
            );

            bloodEffect.Play();
        }
    }


    private System.Collections.IEnumerator HasarParlamasi()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        if (!isDead)
            spriteRenderer.color = normalColor;
    }


    private void Olum()
    {
        if (isDead)
            return;

        isDead = true;

        StopAllCoroutines();

        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.enabled = false;

        animator.SetTrigger("Death");

        Destroy(gameObject, destroyDelay);
    }


    // Animation Event ile çağrılacak
    public void OkFirlat()
    {
        if (arrowPrefab == null || firePoint == null || player == null)
            return;

        if (Vector2.Distance(transform.position, player.position) > detectionRange)
            return;

        GameObject arrow = Instantiate(
            arrowPrefab,
            firePoint.position,
            Quaternion.identity
        );

        float direction = Mathf.Sign(
            player.position.x - firePoint.position.x
        );

        if (direction < 0)
        {
            arrow.transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        OkProjectile projectile = arrow.GetComponent<OkProjectile>();

        if (projectile != null)
        {
            projectile.Firlat(new Vector2(direction, 0f));
        }
    }
}
