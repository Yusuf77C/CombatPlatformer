using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraKontrol : MonoBehaviour
{

    PlayerHareket player;

    [SerializeField]

    Collider2D boundsBox;

    float halfYukseklik, halfGenislik;


    private void Awake()
    {
        player = Object.FindAnyObjectByType<PlayerHareket>();

    }

    private void Start()
    {
        halfYukseklik = Camera.main.orthographicSize;

        halfGenislik = halfYukseklik * Camera.main.aspect;

       
    }

    private void Update()
    {
        if (player != null)
        {
            transform.position = new Vector3(
                Mathf.Clamp(player.transform.position.x,boundsBox.bounds.min.x + halfGenislik,boundsBox.bounds.max.x-halfGenislik),
                Mathf.Clamp(player.transform.position.y,boundsBox.bounds.min.y+ halfYukseklik,boundsBox.bounds.max.y-halfYukseklik),
                transform.position.z);
        }
    }

}
