using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    public float moveSpeed = 5f;
    public float jumpSpeed = 5f;
    bool grounded = false;
    public AudioClip jumpsound;
    AudioSource audiosource;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audiosource = Camera.main.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //when you press left, right, move the character left & right
        float moveX = Input.GetAxis("Horizontal");
        //maintain the integrity of our Y velocity
        Vector3 velocity = rb.velocity;
        velocity.x = moveX * moveSpeed;
        rb.velocity = velocity;
        //if you press space AND you're on the ground, jump the character
        if (Input.GetButtonDown("Jump") && grounded)
        {
            //play my jump sound 
            if(audiosource != null && jumpsound != null)
            {
                // play the jump sound 
                audiosource.PlayOneShot(jumpsound);
            }
            rb.AddForce(new Vector2(0, 100 * jumpSpeed));
        }
    }
    //if you collide with the ground, you are grounded
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = false;
        }
    }
}
