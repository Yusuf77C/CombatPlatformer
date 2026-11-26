using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHareket : MonoBehaviour
{

    public static PlayerHareket instance;

    [SerializeField] private SaldiriNoktasi saldiriNoktasi;


    Rigidbody2D rb;

    [SerializeField]

    Transform ZeminKontrolNoktasý;

    [SerializeField]
    Animator anim;

    public LayerMask ZeminMaske;

    private Collider2D oyuncuCollider;


    public float HareketHizi;
    public float ZiplamaGucu;

    [Header("Saldýrý")]
    public int SaldiriHasari = 10;
    public float SaldiriMenzili = 1.2f;

    [Header("Takla")]
    [SerializeField] private float taklaHizi = 9f;
    [SerializeField] private float taklaSuresi = 0.7f;
    [SerializeField] private float taklaBeklemeSuresi = 1f;

    public bool TaklaSirasindaHasarAlinmaz => taklaAtiyor;

    private bool taklaAtiyor;
    private bool taklaKullanilabilir = true;

    bool Zemindemi;
    public bool YerdeMi => Zemindemi;
    public bool DusmanUzerindeMi;
    bool ÝkinciKezZýplasýnmý;

    [SerializeField]

    float GeriTepkiSuresi, GeriTepkiGucu;
    float GeriTepkiSayacý;

    bool YonSagdami;


    private void Awake()
    {
        instance = this;

        rb = GetComponent<Rigidbody2D>();

        oyuncuCollider = GetComponent<Collider2D>();
    }


    private void Update()
    {
        // Takla atarken diðer hareketleri engelle
        if (taklaAtiyor)
        {
            anim.SetBool("Zemindemi", Zemindemi);
            anim.SetFloat("HareketHizi", Mathf.Abs(rb.velocity.x));
            return;
        }

        if (GeriTepkiSayacý <= 0)
        {
            HareketEt();
            Zipla();
            YonuDegistir();
            Takla();
            Saldiri();
        }
        else
        {
            GeriTepkiSayacý -= Time.deltaTime;

            if (YonSagdami)
            {
                rb.velocity = new Vector2(-GeriTepkiGucu, rb.velocity.y);
            }
            else
            {
                rb.velocity = new Vector2(GeriTepkiGucu, rb.velocity.y);
            }
        }

        anim.SetBool("Zemindemi", Zemindemi);
        anim.SetFloat("HareketHizi", Mathf.Abs(rb.velocity.x));
    }

    void HareketEt()
    {
        float h = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(h * HareketHizi, rb.velocity.y);

        

    }


    void YonuDegistir()
    {
        if (rb.velocity.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            YonSagdami = false;
        }
        else if (rb.velocity.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            YonSagdami = true;
        }
    }


    void Zipla()
    {
        Zemindemi = Physics2D.OverlapCircle(ZeminKontrolNoktasý.position, .2f, ZeminMaske);

        if(Input.GetButtonDown("Jump") && (Zemindemi || ÝkinciKezZýplasýnmý))
        {

            if (Zemindemi)
            {
                ÝkinciKezZýplasýnmý = true;
            }
            else
            {
                ÝkinciKezZýplasýnmý = false;
            }


            rb.velocity = new Vector2(rb.velocity.x, ZiplamaGucu);



            
        }
        
    }


    public void GeriTepkiFonksiyonu()
    {
        GeriTepkiSayacý = GeriTepkiSuresi;
        rb.velocity = new Vector2(0, rb.velocity.y);
    }


    public void HasarAnimasyonu()
    {
        anim.SetTrigger("Hasar");
    }



    void Takla()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) &&
            taklaKullanilabilir &&
            !taklaAtiyor &&
            GeriTepkiSayacý <= 0)
        {
            StartCoroutine(TaklaYap());
        }
    }

    IEnumerator TaklaYap()
    {
        taklaAtiyor = true;
        taklaKullanilabilir = false;

        // Player ile Enemy çarpýþmasýný geçici olarak kapat
        int playerLayer = LayerMask.NameToLayer("Default");
        int enemyLayer = LayerMask.NameToLayer("Enemy");

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

        anim.SetTrigger("Roll");

        float yon = transform.localScale.x;
        float gecenSure = 0f;

        while (gecenSure < taklaSuresi)
        {
            rb.velocity = new Vector2(
                yon * taklaHizi,
                rb.velocity.y
            );

            gecenSure += Time.deltaTime;
            yield return null;
        }

        rb.velocity = new Vector2(0f, rb.velocity.y);

        // Çarpýþmayý tekrar aç
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);

        taklaAtiyor = false;

        yield return new WaitForSeconds(taklaBeklemeSuresi);

        taklaKullanilabilir = true;
    }


    void Saldiri()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            anim.SetTrigger("Attack1");
        }
    }


    public void SaldiriAnimasyonHasari()
    {
        if (saldiriNoktasi != null)
        {
            saldiriNoktasi.Saldir();
        }
    }




}
