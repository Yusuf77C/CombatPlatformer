
using System.Collections;
using UnityEngine;

public class PlayerHealtKontrol : MonoBehaviour
{
    public static PlayerHealtKontrol instance;

    private Animator anim;
    private Rigidbody2D rb;
    private PlayerHareket playerHareket;

    public GameObject gameOverPanel;

    [Header("Health")]
    public int maxSaglik = 100;
    public int gecerliSaglik = 100;

    private bool olduMu = false;

    private void Awake()
    {
        instance = this;

        rb = GetComponent<Rigidbody2D>();
        playerHareket = GetComponent<PlayerHareket>();
    }

    private void Start()
    {
        gecerliSaglik = maxSaglik;

        anim = GetComponentInChildren<Animator>();

        UIManager.instance.SliderUpdate(gecerliSaglik, maxSaglik);
    }

    public void HasarAl(int hasar)
    {
        // Oyuncu takla atıyorsa hasar alma
        if (PlayerHareket.instance != null &&
            PlayerHareket.instance.TaklaSirasindaHasarAlinmaz)
        {
            return;
        }

        if (olduMu || hasar <= 0)
            return;

        gecerliSaglik -= hasar;
        gecerliSaglik = Mathf.Max(0, gecerliSaglik);

        UIManager.instance.SliderUpdate(gecerliSaglik, maxSaglik);

        if (gecerliSaglik <= 0)
        {
            Olum();
        }
        else
        {
            anim.SetTrigger("Hasar");
        }
    }

    private IEnumerator GameOverGoster()
    {
        yield return new WaitForSeconds(1f);

        gameOverPanel.SetActive(true);
    }

    private void Olum()
    {
        olduMu = true;

        playerHareket.enabled = false;

        rb.velocity = Vector2.zero;
        rb.simulated = false;

        anim.SetTrigger("Death");

        StartCoroutine(GameOverGoster());
    }
}
