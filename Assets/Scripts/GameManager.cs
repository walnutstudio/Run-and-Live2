using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {


    public static GameManager instance;

    public GameObject gameOverPanle;
    public GameObject gamePause;

    GameObject player;
    GameObject Obstacles;
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        Time.timeScale = 1;

        player = GameObject.FindGameObjectWithTag("Player");
        Obstacles = GameObject.FindGameObjectWithTag("ObstacleSpawn");
    }
	

    public void GameOver()
    {
        ObstacleSpawner.instance.gameOver = true;
        StopScrolling();
        Invoke("GameOverPanleOpen", 1.2f);
    }


    public void GameOverPanleOpen()
    {
        gameOverPanle.SetActive(true);
    }
    void StopScrolling()
    {
       TextureScroll[] scrollingObjects = FindObjectsOfType<TextureScroll>();

        foreach (TextureScroll t in scrollingObjects)
        {
            t.scroll = false;
        }
    }


    void StartScrolling()
    {
        TextureScroll[] scrollingObjects = FindObjectsOfType<TextureScroll>();

        foreach (TextureScroll t in scrollingObjects)
        {
            t.scroll = true;
        }
    }
    public void Reload()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GamePlay");
    }
    public void Menu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }

    public void Pause()
    {
        if (Time.timeScale == 1)
        {
            gamePause.SetActive(true);
            Time.timeScale = 0;

        }
        else
        {
           
            gamePause.SetActive(false);
            Time.timeScale = 1;
        }
   }


    public void RevivePlayer()
    {
        //Debug.Log(player);
        //revivied = true;
        player.SetActive(false);
        player.SetActive(true);
        player.GetComponent<PlayerCtrl>().enabled = true;
        PlayerCtrl.instance.speed = 5;
        PlayerCtrl.instance.mileStone = 65;
        PlayerCtrl.instance.gameOver = false;
        PlayerCtrl.instance.spawnspeed = false;
        player.transform.position = new Vector2(player.transform.position.x -4, player.transform.position.y);
        ScoreManager.instance.IsScoreInscreasing = true;
        ObstacleSpawner.instance.gameOver = false;
        StartCoroutine(Obstacles.GetComponent<ObstacleSpawner>().SpawnCoins());
        StartCoroutine(Obstacles.GetComponent<ObstacleSpawner>().Spawn());
        StartScrolling();
       
    }

}
