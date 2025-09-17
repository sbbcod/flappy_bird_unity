using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class 中管子 : MonoBehaviour
{




    // Start is called before the first frame update
    public logic_script logic;
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logic_script>();
    }







    // Update is called once per frame
    void Update()
    {
      
    }
    private void OnTriggerEnter2D(Collider2D collusion)
    {
        logic.addScore();
    }   
}
