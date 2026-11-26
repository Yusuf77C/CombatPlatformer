using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToplamaManager : MonoBehaviour
{
    [SerializeField]
    bool coinmi;
    bool toplandimi;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !toplandimi)
        {
            toplandimi = true;

            GameManager.instance.ToplananCoinAdeti++;
            UIManager.instance.CoinAdetUpdate();

            Destroy(gameObject);
        }
    }

}
