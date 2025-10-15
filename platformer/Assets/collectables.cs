using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class collectables : MonoBehaviour
{
    //store the number of collected items in a variable 
    public int coins = 0;
    public TMP_Text text;
    //whenever we collide with an object , see if it is a collectable 
    //if it is a collectable, add to the count 
    //destroy the collected item so we can't spam collect 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.tag == "Coin")
        {
            coins++;
            text.text = "Coins:" + coins + " /3 ";
            Destroy(collision.gameObject);
        }
    }   
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
