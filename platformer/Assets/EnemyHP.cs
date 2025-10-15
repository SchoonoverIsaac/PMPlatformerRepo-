using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    public int health = 3;
    public int dropChance = 100;
    public GameObject prefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.tag + ".");
        // when i am hit by a player bullet
        if (collision.gameObject.tag == "PlayerBullet")
        {
            //destroy the bullets
            Destroy(collision.gameObject);
            //reduse my hp
            health--;
            //destroy myself if i get too low in health 
            if (health < 0)
            {
                Destroy(gameObject);
                //create a random variable to determine if we shold drop an item or not
                //maximum of Random.Range is exclusive, so we have to add +1
                int r = Random.Range(1, 100);//give a random variable between 1 and 100
                if (dropChance >=r)
                {
                    //drop item !
                    Instantiate(prefab, transform.position, Quaternion.identity);
                }

            }
        }
    }
}
