using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour {

    public static PlayerCtrl instance;
    //public ScoreManager scoreManager;

    public float speed;
    Rigidbody2D rb;
    Animator anim;
    bool grounded;
    public bool gameOver;
    public bool spawnspeed = false;

   

    // private float coinPoints = 10f;
    public float mileStone;
    private float mileStoneCount;
    public float speedMultipler;

    public AudioSource backgroundSound;
    public AudioSource jumpSound;
    public AudioSource coinSound;
    public AudioSource deathSond;

    GameObject Obstacles;

    [SerializeField]
    float jumpForce;




    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        rb = GetComponent<Rigidbody2D>();

        anim = GetComponent<Animator>();

        Obstacles = GameObject.FindGameObjectWithTag("ObstacleSpawn");
    }


    void Start()
    {
        mileStoneCount = mileStone;
        //player = GameObject.FindGameObjectWithTag("Player");

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x > mileStoneCount)
        {
            mileStoneCount += mileStone;
            speed = speed * speedMultipler;
            mileStone += mileStone * speedMultipler;
        }

        rb.velocity = new Vector2(speed, rb.velocity.y);
        //if (Input.GetMouseButtonDown(0) && !gameOver)
        //{
        //    if (grounded)
        //    {

        //        Jump();
        //        jumpSound.Play();

        //    }
        //}



    }
    public void JumpBtn()
    {
        if (!gameOver)
        {
            if (grounded)
            {

                Jump();
                jumpSound.Play();

            }
        }

    }
    void Jump()
    {
        grounded = false;
        rb.velocity = Vector2.up * jumpForce;
        anim.SetInteger("State", 1);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
            anim.SetInteger("State", 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Obstacles")
        {
            Destroy(other.gameObject);
            gameObject.GetComponent<PlayerCtrl>().enabled = false;
            anim.Play("PlayerDeath");
            GameManager.instance.GameOver();
            gameOver = true;
            spawnspeed = true;
            speed = 0;
            deathSond.Play();
            backgroundSound.Stop();
            ScoreManager.instance.IsScoreInscreasing = false;
            StopCoroutine(Obstacles.GetComponent<ObstacleSpawner>().SpawnCoins());
            StopCoroutine(Obstacles.GetComponent<ObstacleSpawner>().Spawn());
           // Invoke("PlayerDeath", 1f);
           

        }

        if (other.gameObject.tag == "Coin")
        {
            coinSound.Play();

            //ScoreManager.instance.score += coinPoints;
            //ScoreManager.numofcoins++;
            ////print(ScoreManager.numofcoins);
            //PlayerPrefs.SetInt("NumberOfCoins", ScoreManager.numofcoins);
            //Destroy(other.gameObject);
        }

    }

    public void PlayerDeath()
    {
       // gameObject.SetActive(false);
    }


   
}
