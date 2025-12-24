using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour {


    public static ScoreManager instance;
    public Text hiScoreText;
    public Text scoreText;
    public Text coinsCount;

    public static int numofcoins;
    public float pointsPerSecond;
    public float score;
    private float hiScore;

    public bool IsScoreInscreasing;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
       numofcoins = PlayerPrefs.GetInt("NumberOfCoins", 0);
    }

    // Use this for initialization
    void Start ()
    {
        IsScoreInscreasing = true;

        if (PlayerPrefs.HasKey("HiScore"))
        {
            hiScore = PlayerPrefs.GetFloat("HiScore");
        }	

	}
	
	// Update is called once per frame
	void Update ()
    {
        if (IsScoreInscreasing)
        {
            score += pointsPerSecond * Time.deltaTime;
        }
        if(score > hiScore)
        {
            hiScore = score;
            PlayerPrefs.SetFloat("HiScore", hiScore);
        }
    

        scoreText.text = Mathf.Round(score).ToString();
        hiScoreText.text = Mathf.Round(hiScore).ToString();
        coinsCount.text = PlayerPrefs.GetInt("NumberOfCoins", 0).ToString();


    }

    
}
