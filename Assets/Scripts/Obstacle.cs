using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour {

    private GameObject point;
    Rigidbody2D rb;

    [SerializeField]
    private float moveSpeed;

    void Start()
    {
        point = GameObject.Find("Destroyer");
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (transform.position.x < point.transform.position.x)
        {
            Destroy(gameObject);
        }

    }
    private void FixedUpdate()
    {
        if (PlayerCtrl.instance.spawnspeed)
        {
            moveSpeed = 0;
        }
        rb.velocity = Vector2.left * moveSpeed;
    }

}
