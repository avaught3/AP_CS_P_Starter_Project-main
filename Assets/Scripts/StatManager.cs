using UnityEngine;
using TMPro;
using System.Numerics;
using System.Linq.Expressions;
using UnityEngine.SceneManagement;
public class StatManager : MonoBehaviour
{
public int health;
public int Maxhealth = 10;

public int coins;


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
        health = Maxhealth;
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
    }

     public void TakeDamage(int amount)
    {
       
        health = health - amount;

            healthText.text = "Health: " +health;

        if (health <=0)
        {
            Debug.Log("Player died.");
            ResetScene();
        }
    }

    public void ResetScene()
    {
        health = Maxhealth;
        coins = coins / 2;
        coinText.text = "Coins: " + coins;
       healthText.text = "Health: " +health;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
 
}
