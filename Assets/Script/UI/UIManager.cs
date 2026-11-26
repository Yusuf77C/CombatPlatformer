using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField]
    Slider PlayerSlider;


    [SerializeField]
    TMP_Text CoinText;

    private void Awake()
    {
        instance = this;
    }


    public void SliderUpdate(int GecerliDeger , int MaxDeger)
    {
        PlayerSlider.maxValue = MaxDeger;
        PlayerSlider.value = GecerliDeger;
    }


   public void CoinAdetUpdate()
    {
        CoinText.text = GameManager.instance.ToplananCoinAdeti.ToString();

    }

}
