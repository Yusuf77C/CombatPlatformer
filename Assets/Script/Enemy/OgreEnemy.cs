
using System.Collections;
using UnityEngine;

public class OgreEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 1.2f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 6f;

    [Header("Patrol")]
    [SerializeField] private float patrolDistance = 4f;
    [SerializeField] private float patrolWaitTime = 2f;

    private Vector2 patrolLeftPoint;
    private Vector2 patrolRightPoint;
    private bool movingRight = true;
    private bool isWaiting;
    private float waitTimer;

    [Header("Attack")]
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private float chargeDuration = 5f;
    [SerializeField] private int attackDamage = 15;
    [SerializeField] private float chargeSpeed = 4f;
    [SerializeField] private float knockbackForce = 8f;

    private bool isCharging;
    private bool hasHitPlayer;
    private bool isResting;
    private float chargeStartTime;


    [Header("Health")]
    [SerializeField] private int maxHealth = 90;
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



    private void DevriyeGez()
    {
        // Bekleme durumundaysa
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

        // Hedef noktayı belirle
        float targetX = movingRight
            ? patrolRightPoint.x
            : patrolLeftPoint.x;

        float distance = Mathf.Abs(transform.position.x - targetX);

        // Hedef noktaya ulaştıysa beklemeye başla
        if (distance <= 0.1f)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animator.SetFloat("Speed", 0f);

            isWaiting = true;
            waitTimer = patrolWaitTime;

            return;
        }

        // Hedef noktaya doğru hareket et
        float direction = movingRight ? 1f : -1f;

        transform.localScale = new Vector3(
            Mathf.Abs(originalScale.x) * direction,
            originalScale.y,
            originalScale.z
        );

        rb.velocity = new Vector2(
            direction * patrolSpeed,
            rb.velocity.y
        );

        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
    }





    private void Update()
    {
        if (isDead)
            return;

        if (player != null)
        {
            float distance = Vector2.Distance(
                transform.position,
                player.position
            );

            // Oyuncu algılama alanından çıktıysa
            if (distance > detectionRange)
            {
                isCharging = false;
                isResting = false;

                animator.SetBool("IsCharging", false);
                rb.velocity = new Vector2(0f, rb.velocity.y);

                DevriyeGez();
                return;
            }

            float directionX = player.position.x - transform.position.x;

            // Oyuncuya doğru dön
            if (directionX > 0)
            {
                transform.localScale = new Vector3(
                    Mathf.Abs(originalScale.x),
                    originalScale.y,
                    originalScale.z
                );
            }
            else if (directionX < 0)
            {
                transform.localScale = new Vector3(
                    -Mathf.Abs(originalScale.x),
                    originalScale.y,
                    originalScale.z
                );
            }

            // Dinlenme durumundaysa
            if (isResting)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
                animator.SetFloat("Speed", 0f);
                animator.SetBool("IsCharging", false);

                if (Time.time >= nextAttackTime)
                {
                    isResting = false;
                    isCharging = true;
                    hasHitPlayer = false;
                    chargeStartTime = Time.time;

                    animator.SetBool("IsCharging", true);
                    animator.SetTrigger("Attack");
                }

                return;
            }

            // Hücum ediyorsa
            if (isCharging)
            {
                // 5 saniye içinde oyuncuya vuramadıysa yorul
                if (Time.time - chargeStartTime >= chargeDuration)
                {
                    isCharging = false;
                    isResting = true;

                    nextAttackTime = Time.time + attackCooldown;

                    rb.velocity = new Vector2(0f, rb.velocity.y);

                    animator.SetBool("IsCharging", false);
                    animator.SetFloat("Speed", 0f);

                    return;
                }

                float direction = Mathf.Sign(directionX);

                rb.velocity = new Vector2(
                    direction * chargeSpeed,
                    rb.velocity.y
                );

                return;
            }

            // Yeni hücuma başla
            if (Time.time >= nextAttackTime)
            {
                isCharging = true;
                hasHitPlayer = false;
                chargeStartTime = Time.time;

                animator.SetBool("IsCharging", true);
                animator.SetFloat("Speed", 0f);
                animator.SetTrigger("Attack");
            }

            return;
        }

        isCharging = false;
        isResting = false;

        animator.SetBool("IsCharging", false);

        DevriyeGez();
    }





    private void FixedUpdate()
    {
        if (isDead)
            return;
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
     bloodEffect.transform.position.z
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
        if (isDead || player == null || !isCharging || hasHitPlayer)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > attackRange + 1f)
            return;

        hasHitPlayer = true;
        isCharging = false;
        isResting = true;

        nextAttackTime = Time.time + attackCooldown;

        rb.velocity = new Vector2(0f, rb.velocity.y);

        animator.SetBool("IsCharging", false);
        animator.SetFloat("Speed", 0f);

        animator.Play("Ogre_Idle");

        if (PlayerHealtKontrol.instance != null)
        {
            PlayerHealtKontrol.instance.HasarAl(attackDamage);
        }

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();

        if (playerRb != null)
        {
            float knockbackDirection = Mathf.Sign(
                player.position.x - transform.position.x
            );

            playerRb.velocity = new Vector2(
                knockbackDirection * knockbackForce,
                knockbackForce * 0.5f
            );
        }
    }



    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Hücum sırasında
        if (isCharging)
        {
            SaldiriHasariVer();
            return;
        }

        // Oyuncu Ogre'nin üzerinde duruyorsa
        if (PlayerHareket.instance != null &&
            PlayerHareket.instance.DusmanUzerindeMi &&
            Time.time >= nextAttackTime)
        {
            if (PlayerHealtKontrol.instance != null)
            {
                PlayerHealtKontrol.instance.HasarAl(attackDamage);
            }

            nextAttackTime = Time.time + attackCooldown;
        }
    }




}
