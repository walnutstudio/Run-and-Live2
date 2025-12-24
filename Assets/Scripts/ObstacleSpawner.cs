using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour {

    public static ObstacleSpawner instance;
    //public GameObject obstacle;

    public GameObject[] obstacles;

    public GameObject coin;

    public bool gameOver = false;

    public float minSpawnTime, maxSpawnTime;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }


    // Use this for initialization
    void Start () {
        StartCoroutine("Spawn");
        StartCoroutine("SpawnCoins");
    }
	

    public IEnumerator Spawn()
    {
        float waitTime = 1f;

        yield return new WaitForSeconds(waitTime);

        while (!gameOver)
        {
           
            SpawnOstacle();
            
            waitTime = Random.Range(minSpawnTime, maxSpawnTime);

            yield return new WaitForSeconds(waitTime);
        }
    }

    public IEnumerator SpawnCoins()
    {
        float waitTime = 1f;

        yield return new WaitForSeconds(waitTime);

        while (!gameOver)
        {

            SpawnCoin();

            waitTime = Random.Range(0.5f, 2.6f);

            yield return new WaitForSeconds(waitTime);
        }
    }



    public void SpawnCoin()
    {
        float height = Random.Range(2f, 3f);
        coin.transform.position = new Vector2( transform.position.x, transform.position.y + height);
        Instantiate(coin, coin.transform.position, Quaternion.identity);
    }

    void SpawnOstacle()
    {
        int random = Random.Range(0, obstacles.Length);
        Instantiate(obstacles[random], transform.position, Quaternion.identity);

       
    }
}
