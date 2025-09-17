using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 变换小管子 : MonoBehaviour
{
    public GameObject pipe;
    public float spawnrate = 2;
    private float timer = 0;
    public float height = 8;
    // Start is called before the first frame update
    void Start()
    {
        spawnpipe();

    }

    // Update is called once per frame
    void Update()
    {   if(timer < spawnrate)
        {
            timer = timer + Time.deltaTime;
        }

        else
        {
            spawnpipe();
            timer = 0;
        }
      
    }
    void spawnpipe()
    {
        float lowestpoint = transform.position.y - height;
        float hightestpoint = transform.position.y + height;
        Instantiate(pipe, new Vector3(transform.position.x,Random.Range(lowestpoint,hightestpoint),0 ), transform.rotation);
    }
}
