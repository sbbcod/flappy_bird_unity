using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class 鸟鸟script : MonoBehaviour

{
    public Rigidbody2D myrigidbody;
    public float flapStrength;
    public logic_script logic;
    public bool birdIsAlive = true;
    // Start is called before the first frame update

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logic_script>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && birdIsAlive == true)

        {
            myrigidbody.velocity = Vector2.up * flapStrength;
        }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.Gameover();
        birdIsAlive = false;
    }
} 