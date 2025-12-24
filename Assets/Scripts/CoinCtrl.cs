using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCtrl : MonoBehaviour
{

    public GameObject coinEffect;
    private GameObject point;
    private float coinPoints = 10f;
    // public AudioSource coinSound;

    void Start()
    {
        point = GameObject.Find("Destroyer");
    }

    void Update()
    {
        if (transform.position.x < point.transform.position.x)
        {
            Destroy(gameObject);
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
       
        if (other.gameObject.tag == "Player")
        {

            if (coinEffect != null)
            {
                Instantiate(coinEffect, transform.position, transform.rotation);

            }
            ScoreManager.instance.score += coinPoints;
            ScoreManager.numofcoins++;
            //print(ScoreManager.numofcoins);
            PlayerPrefs.SetInt("NumberOfCoins", ScoreManager.numofcoins);
            Destroy(gameObject);

        }

    }
}
