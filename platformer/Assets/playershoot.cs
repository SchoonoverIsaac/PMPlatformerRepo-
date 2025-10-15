using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playershoot : MonoBehaviour
{
    public GameObject prefab;
    public float shootspeed = 10;
    public float bulletLifetime = 2f;
    public float shootDelay = 0.5f;
    float timer = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //track how much time has passed
        //delta = change, difference 
        //Time.deltaTime is the change/difference of time between frame updates 
        //60 frames/second, 1/60 = 0.01666s every frame 
        timer += Time.deltaTime;
        // if we press the "shoot button" (left click) & enough time has passed
        if (Input.GetButton("Fire1") && timer > shootDelay)
        {
            // reset our timer
            timer = 0;
            // get the mouse's position in the game 
            Vector3 mousePos = Input.mousePosition;
            Debug.Log(mousePos);
            mousePos.z = -Camera.main.transform.position.z;
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);
            mousePos.z = 0;
            // spawn a bullet 
            GameObject bullet = Instantiate(prefab, transform.position, Quaternion.identity);
            // push the bullet in the direction of the mouse 
            //destination (mousePos) - starting position (transform.position)
            Vector3 mouseDir = mousePos - transform.position;
            bullet.GetComponent<Rigidbody2D>().velocity = mouseDir * shootspeed;
            Destroy(bullet, bulletLifetime);
        }
    }
}
