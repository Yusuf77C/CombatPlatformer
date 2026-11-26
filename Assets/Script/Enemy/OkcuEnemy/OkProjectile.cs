
using UnityEngine;

public class OkProjectile : MonoBehaviour
{
    [Header("Arrow Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float destroyTime = 3f;

    private Vector2 direction;

    private void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    public void Firlat(Vector2 firlatmaYonu)
    {
        direction = firlatmaYonu.normalized;
    }

    private void Update()
    {
        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Oyuncu takla atıyorsa okun içinden geçmesine izin ver
            if (PlayerHareket.instance != null &&
                PlayerHareket.instance.TaklaSirasindaHasarAlinmaz)
            {
                return;
            }

            if (PlayerHealtKontrol.instance != null)
            {
                PlayerHealtKontrol.instance.HasarAl(damage);
            }

            Destroy(gameObject);
        }
    }
}
