using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class pusher : MonoBehaviour
{
    // Start is called before the first frame update

    public bool forcemove;
    public Rigidbody2D rb;
    public static pusher instance;
    private float time=0;

    void Awake()
    {
      
        if(instance==null)
        {
            instance = this;
        }
        rb = GetComponent<Rigidbody2D>();
       
        
    }


    private void Update()
    {


        if (forcemove == true)
        {
            if (time > 1 && time < 2.6f)
            {

                if (transform.position.x > 7.1f)
                {
                    rb.linearVelocity = Vector2.left * 1.2f;
                }
                else
                {
                    rb.linearVelocity = Vector2.left * 0f;
                }
                

                // 1 second wait + 1.2 second warning = shoot at 2.2
                if (transform.position.x < 7.3f && time > 2.2f)
                {
                    if (transform.position.x > 3.1f)
                    {
                        rb.linearVelocity = Vector2.left * 20f;
                    }
                    else
                    {
                        rb.linearVelocity = Vector2.left * 0f;
                    }
                }
            }
            else if(time>2.7f)
            {
                if (transform.position.x < 7.6f)
                {
                    rb.linearVelocity = Vector2.right * 5.0f;
                }
                else
                {
                    rb.linearVelocity = Vector2.right * 0f;
                    forcemove = false;
                    time = 0;
                }
            }
            time = time + Time.deltaTime;
        }
    }
        
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag=="Player")
        {
            jetpacker.instance.ispushed = true;
        }
    }
}
