using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public GameObject prefab;
    public float shootspeed = 10f;
    public float bulletLifetime = 2f;
    public float shootDelay = 0.5f;
    float timer = 0;
    GameObject Player;
    public float shootTriggerDistance = 5;
    // the distance the player needs to be for us to shoot
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        //if the player is in range AND if we've wated our shootDelay
        Vector3 shootDir = Player.transform.position - transform.position;
        if (shootDir.magnitude < shootTriggerDistance && timer > shootDelay)
        {
            //shoot twoards the player 
            timer = 0;
            GameObject bullet = Instantiate(prefab, transform.position, Quaternion.identity);
            //normilize the shoot direction
            shootDir.Normalize();
            //push the bullet twoards the player 
            bullet.GetComponent<Rigidbody2D>().velocity = shootDir * shootspeed;
            Destroy(bullet, bulletLifetime);
        }
        
    }
}
