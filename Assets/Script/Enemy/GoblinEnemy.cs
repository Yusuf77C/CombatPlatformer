
using System.Collections;
using UnityEngine;

public class GoblinEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 1.5f;
    [SerializeField] private float chaseSpeed = 3f;
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 5f;

    [Header("Patrol")]
    [SerializeField] private float patrolDistance = 3f;

    private Vector2 patrolLeftPoint;
    private Vector2 patrolRightPoint;
    private bool movingRight = true;


    [Header("Attack")]
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private int attackDamage = 10;

    [Header("Health")]
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private UnityEngine.UI.Image healthBarFill;
    private int currentHealth;

    [Header("Damage Effect")]
    [SerializeField] private ParticleSystem bloodEffect;
    [SerializeField] private float bloodOffsetX = 0.3f;
    [SerializeField] private float bloodOffsetY = 0.5f;

    [Header("Death")]
    [SerializeField] private float destroyDelay = 6f;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    private CapsuleCollider2D capsuleCollider;

    private Color normalColor;
    private Vector3 originalScale;

    private bool isDead;
    private float nextAttackTime;

    private void Awake()
    {
        currentHealth = maxHealth;

        healthBarFill.transform.parent.gameObject.SetActive(false);

        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();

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
        if (isDead)
            return;

        if (player != null)
        {
            float distance = Vector2.Distance(transform.position, player.position);

            if (distance <= detectionRange)
            {
                float directionX = player.position.x - transform.position.x;

                if (directionX > 0)
                    transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
                else if (directionX < 0)
                    transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

                if (distance <= attackRange)
                {
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                    animator.SetFloat("Speed", 0f);

                    if (Time.time >= nextAttackTime)
                    {
                        animator.SetTrigger("Attack");
                        nextAttackTime = Time.time + attackCooldown;
                    }
                }
                else
                {
                    float direction = Mathf.Sign(directionX);

                    rb.velocity = new Vector2(direction * chaseSpeed, rb.velocity.y);
                    animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
                }

                return;
            }
        }

        DevriyeGez();
    }



    private void DevriyeGez()
    {
        float targetX = movingRight ? patrolRightPoint.x : patrolLeftPoint.x;

        if (Mathf.Abs(transform.position.x - targetX) <= 0.1f)
        {
            movingRight = !movingRight;
        }

        float direction = movingRight ? 1f : -1f;

        transform.localScale = new Vector3(
            Mathf.Abs(originalScale.x) * direction,
            originalScale.y,
            originalScale.z
        );

        rb.velocity = new Vector2(direction * patrolSpeed, rb.velocity.y);
        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
    }



    public void HasarAl(int hasar)
    {
        if (hasar <= 0 || isDead)
            return;

        currentHealth -= hasar;
        currentHealth = Mathf.Max(0, currentHealth);

        healthBarFill.transform.parent.gameObject.SetActive(true);
        healthBarFill.fillAmount = (float)currentHealth / maxHealth;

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
                transform.position.z
            );

            bloodEffect.transform.rotation = Quaternion.Euler(
                0f, 0f, yon > 0 ? 0f : 180f
            );

            bloodEffect.Play();
        }
    }

    private IEnumerator HasarParlamasi()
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

        healthBarFill.transform.parent.gameObject.SetActive(false);

        StopAllCoroutines();

        spriteRenderer.color = normalColor;

        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        capsuleCollider.enabled = false;

        animator.SetTrigger("Death");

        Destroy(gameObject, destroyDelay);
    }

    public void SaldiriHasariVer()
    {
        if (isDead || player == null)
            return;

        if (!PlayerHareket.instance.YerdeMi &&
            !PlayerHareket.instance.DusmanUzerindeMi)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange + 0.2f)
        {
            if (PlayerHealtKontrol.instance != null)
            {
                PlayerHealtKontrol.instance.HasarAl(attackDamage);
            }
        }
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    PlayerHareket.instance.DusmanUzerindeMi = true;
                    return;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHareket.instance.DusmanUzerindeMi = false;
        }
    }




}
