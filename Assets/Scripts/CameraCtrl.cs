using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCtrl : MonoBehaviour
{
    private PlayerCtrl player;
    private Vector3 lastPostion;
    private float distance;
    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<PlayerCtrl>();
        lastPostion = player.transform.position;
    }


    // Update is called once per frame
    void Update()
    {
        distance = player.transform.position.x - lastPostion.x;
        transform.position = new Vector3(
            transform.position.x + distance,
            transform.position.y,
            transform.position.z
            );
        lastPostion = player.transform.position;
    }

}

