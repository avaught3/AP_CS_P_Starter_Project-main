using UnityEngine;
using TMPro;
using System.Numerics;
using System.Linq.Expressions;
public class StatManager : MonoBehaviour
{
public int health;

public int coins;
 //figure how to make health be seven at start

public static StatManager original;
[SerializeField]TextMeshProUGUI coinText;
[SerializeField]TextMeshProUGUI healthText;

void Awake()
    {
        if (original != null && original != this)
        {
            Destroy(gameObject);
            return;
        }
        original = this;
        DontDestroyOnLoad(gameObject);
    }

void Start()
    {
        
        coinText.text = "Coins: " +coins;
       healthText.text = "Health: " +health;
    }


    public void ChangeCoins(int amount)
    {
      coins = coins+amount;
           
            coinText.text = "Coins: " +coins;
           
    }

     public void ChangeHealth(int amount)
    {
         health = health + amount;
         
            healthText.text = "Health: " +health;
     
        //print("Health: " +health);
      
     //   Debug.Log("Health: " + health);

        //if (health <=0)
       // {
           // Debug.Log("PLayer died.");
      //  }
    }

     public void TakeDamage(int amount)
    {
       
        health = health - amount;

            healthText.text = "Health " +health;

         //Debug.Log("Health: " + health);
         //print("Health: " +health);

        if (health <=0)
        {
            Debug.Log("Player died.");
            Die();
        }
    }

    void Die()
    {
        return;

        //currentScene;
        //figure out how to reload the scence when you die
    }
 
}
