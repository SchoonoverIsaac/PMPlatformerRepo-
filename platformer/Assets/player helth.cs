using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class playerhelth : MonoBehaviour
{
    //store players helth
    public float health = 10;
    float maxHealth;
    //we need a refrence to our healthBar game object
    public Image healthBar;
    //if we colide with something taqgged as Enemy, take damage 
    //if helth gets to low, we die (reload the level)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            health--;
            healthBar.fillAmount = health / maxHealth;
            //if our health gets to low, we shold die (reload level
            if (health <= 0)
            {
                //reload the level
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            }
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Destroy(collision.gameObject);
            health--;
            healthBar.fillAmount = health / maxHealth;
            //if our health gets to low, we shold die (reload level
            if (health <= 0)
            {
                //reload the level
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        maxHealth = health;
        healthBar.fillAmount = health / maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
