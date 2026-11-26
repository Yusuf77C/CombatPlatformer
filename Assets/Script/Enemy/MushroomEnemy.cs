
using UnityEngine;
using System.Collections;

public class MushroomEnemy : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    [Header("Detection")]
    public Transform player;
    public float detectionRange = 5f;

    private SpriteRenderer spriteRenderer;
    private Color normalRenk;

    private Rigidbody2D rb;
    private Animator animator;

    [Header("Health Bar")]
    [SerializeField] private UnityEngine.UI.Image healthBarFill;

    [Header("Attack")]
    public float attackRange = 1.2f;
    public float attackCooldown = 2f;

    [Header("Damage")]
    public int attackDamage = 10;

    [Header("Health")]
    public int maxHealth = 30;

    [Header("Blood Effect")]
    public ParticleSystem bloodEffect;
    public float bloodOffsetX = 0.35f;
    public float bloodOffsetY = 0.2f;
    private int currentHealth;
    private bool isDead;

    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;
        CanBariniGuncelle();
        healthBarFill.transform.parent.gameObject.SetActive(false);

        spriteRenderer = GetComponent<SpriteRenderer>();
        normalRenk = spriteRenderer.color;
    }



    private void Update()
    {
        if (isDead)
            return;

        if (player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);
        Debug.Log("Düşman - Oyuncu Mesafesi: " + distance);

        if (distance <= detectionRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            // Oyuncuya doğru dön
            if (direction.x > 0)
            {
                transform.localScale = new Vector3(2.7f, 2.7f, 1f);
            }
            else if (direction.x < 0)
            {
                transform.localScale = new Vector3(-2.7f, 2.7f, 1f);
            }

            if (distance <= attackRange)
            {
                // Saldırı mesafesinde dur
                rb.velocity = new Vector2(0f, rb.velocity.y);
                animator.SetFloat("Speed", 0f);

                // Saldırı zamanı geldiyse saldır
                if (Time.time >= nextAttackTime)
                {
                    animator.SetTrigger("Attack");
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                // Oyuncuyu takip et
                rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
                animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            }
        }
        else
        {
            // Oyuncu algılama alanından çıktı
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animator.SetFloat("Speed", 0f);
        }
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Oyuncu mantarın üst yüzeyine temas ediyorsa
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



    private void CanBariniGuncelle()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }




    public void HasarAl(int hasar)
    {
        if (isDead || hasar <= 0)
            return;

        currentHealth -= hasar;
        currentHealth = Mathf.Max(0, currentHealth);

        CanBariniGuncelle();
        healthBarFill.transform.parent.gameObject.SetActive(true);

        // Hasar parlaması
        StartCoroutine(HasarParlamasi());

        // Kan efekti
        if (bloodEffect != null)
        {
            float yon = Mathf.Sign(transform.localScale.x);

            bloodEffect.transform.position = new Vector3(
                transform.position.x + (bloodOffsetX * yon),
                transform.position.y + bloodOffsetY,
                transform.position.z
            );

            bloodEffect.transform.rotation = Quaternion.Euler(
                0f, 0f, yon > 0 ? 0f : 180f
            );

            bloodEffect.Play();
        }

        // Ölüm kontrolü
        if (currentHealth <= 0)
        {
            Olum();
        }
    }




    private IEnumerator HasarParlamasi()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = normalRenk;
    }


    private void Olum()
    {
        isDead = true;
        healthBarFill.transform.parent.gameObject.SetActive(false);

        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        GetComponent<Collider2D>().enabled = false;

        animator.SetTrigger("Death");

        StartCoroutine(OlumSonrasi());
    }

    private IEnumerator OlumSonrasi()
    {
        yield return new WaitForSeconds(6f);

        Destroy(gameObject);
    }


    public void SaldiriHasariVer(int hasar)
    {
        if (player == null)
            return;

        // Oyuncu havadaysa hasar verme
        if (!PlayerHareket.instance.YerdeMi &&
    !PlayerHareket.instance.DusmanUzerindeMi)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange + 0.2f)
        {
            if (PlayerHealtKontrol.instance != null)
            {
                PlayerHealtKontrol.instance.HasarAl(hasar);
            }
        }
    }


}
