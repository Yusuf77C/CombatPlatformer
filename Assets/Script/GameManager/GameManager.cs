using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int ToplananCoinAdeti;


    private void Awake()
    {
        instance = this;
    }


    private void Start()
    {
        ToplananCoinAdeti = 0;
    }
}
