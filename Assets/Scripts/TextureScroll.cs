using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureScroll : MonoBehaviour {


    public static TextureScroll instance;
    public bool scroll = true;
    public float scrollSpeed;
    Material backgroundMaterial;
   
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        backgroundMaterial = GetComponent<Renderer>().material;
    }


	// Use this for initialization
	void Start ()
    {
		
	}
	
	// Update is called once per frame
	void Update ()
    {
        if (scroll)
        {
            Vector2 offset = new Vector2(scrollSpeed * Time.time, 0);
            backgroundMaterial.mainTextureOffset = offset;
        }
	}
}
