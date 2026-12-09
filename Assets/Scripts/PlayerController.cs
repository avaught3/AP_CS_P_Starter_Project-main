using System;
using NUnit.Framework;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    private static readonly int WalkDirHash = Animator.StringToHash("WalkDir");
    float speed=4;
    float xdirection;
    float ydirection;
    float xvector;
    float yvector;
     private Animator anim;
    private SpriteRenderer renderer;
  [SerializeField]  private int coins;
  [SerializeField]  public int health = 10;
private Rigidbody2D body;
private float cooldown = 0f;
private float maxCooldown = 1.5f;
private bool inRange = false;
Transform target;
String facing;
[SerializeField] GameObject attack_box;
[SerializeField] private GameObject projectile_prefab;
GameObject currentEnemy;
[SerializeField] float jumpforce;
bool isPlatformer = false;
int jumpsRemaining =1;
int maxJumps =1;
bool onGround = true;
StatManager manager;


    private void Start()
    {
        manager = FindAnyObjectByType<StatManager>();
        anim = GetComponentInChildren<Animator>();
        renderer = GetComponentInChildren<SpriteRenderer>();
       body = GetComponent<Rigidbody2D>();
        cooldown = maxCooldown;
   
       Scene currentScene = SceneManager.GetActiveScene();
       if(currentScene.name == "Overworld")
        {
            isPlatformer = false;
            body.gravityScale = 0;
        }
       
       else
        {
            isPlatformer = true;
            body.gravityScale = 2;
        }
    }

    private void Update()
    {
    
       xdirection = Input.GetAxis("Horizontal");
       xvector = xdirection * speed;
       
       //move by vector amount
       if (xdirection>0)
        {
            facing = "Right";
            attack_box.transform.position = transform.position + new Vector3(0.5f,0.5f,0);
        }
        else if (xdirection<0)
        {
            facing = "Left";
            attack_box.transform.position = transform.position + new Vector3(-0.5f,0.5f,0);
        }
        
        
        if(!isPlatformer)
       {
        ydirection = Input.GetAxis("Vertical");
        yvector = ydirection * speed;
       
        if (ydirection>0)
        {
            facing = "Up";
            attack_box.transform.position = transform.position + new Vector3(0,1,0);
        }
       
        else if (ydirection<0)
        {
            facing = "Down";
            attack_box.transform.position = transform.position + new Vector3(0,0,0);
        }
            body.linearVelocity = new Vector2(xvector, yvector);
       }

        else
        {
            if(Input.GetKeyDown(KeyCode.J) && jumpsRemaining>=1)
            {
                yvector = jumpforce;
                body.AddForceY(jumpforce, ForceMode2D.Impulse);
                jumpsRemaining -=1;
                
            }
            body.linearVelocityX = xvector;
        
             if (Input.GetKeyDown(KeyCode.Q))
            {
                print("fireball attack");
                 cooldown-= Time.deltaTime;
        
                 if (cooldown <=0)
                      {
                          Shoot();

                        cooldown = maxCooldown;
                      }
            } 

            if (Input.GetKeyDown(KeyCode.E))
             {
                 print("tried to attack");
                 currentEnemy.GetComponent<EnemyController>().ChangeHealth(-1);
                 cooldown = 0.5f;
             }
       }

       if(!isPlatformer)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                print("fireball attack");
                Shoot();
                 cooldown-= Time.deltaTime;
        
                 if (cooldown <=0)
                      {
                          Shoot();

                        cooldown = maxCooldown;
                      }
            } 
        }
         UpdateAnimation();
        
   
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
           print("you have" + manager.coins + "coins");
            manager.ChangeCoins(1);
        }
       
       if(other.CompareTag("HealthPotion"))
        {
            Destroy(other.gameObject);
          print("you have" + manager.health + "health");
            manager.ChangeHealth(5);
        }
       
       if(other.CompareTag("Boots"))
        {
            Destroy(other.gameObject);
            maxJumps = 2;
            jumpsRemaining=maxJumps;
        }
  
        if(other.CompareTag("Ladder"))
        {
            isPlatformer = false;
            body.gravityScale = 0;
        }
         
        if (other.CompareTag("Spikes"))
        {
            manager.TakeDamage(1);
        }
       
        if (other.CompareTag("E_Fireball"))
        {
            manager.TakeDamage(2);
        }

    
    }
private void OnTriggerExit2D(Collider2D other)
    {
         if(other.CompareTag("Ladder"))
         {
          isPlatformer = true;
          body.gravityScale = 2;
         }
    }

void UpdateAnimation()
    {
        bool isMoving = xvector !=0 || yvector !=0;
        anim.SetBool("IsWalking", isMoving);

        if (Mathf.Abs(xvector) > Mathf.Abs(yvector))
        {
            anim.SetInteger("WalkDir", 1);
            if (xvector < 0)
            {
                renderer.flipX = false;
            }
            else
            {
                renderer.flipX = true;
            }
        }
       
        else if (yvector > 0)
        {
            anim.SetInteger("WalkDir", 0);
        }
       
        else if (yvector < 0)
        {
            anim.SetInteger("WalkDir", 2);
        
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
        }
     
        if (collision.gameObject.CompareTag("Platform"))
        {
            transform.SetParent(collision.gameObject.transform);
            transform.SetParent(null);
            collision.gameObject.GetComponent<Platform>().isOn = true;
            jumpsRemaining = maxJumps; 
        }
    }
  

    public void TakeDamage(int amount)
    {
        health = health - amount;
         Debug.Log("Health: " + health);
         print("you have" +health);

        if (health <=0)
        {
            Debug.Log("Player died.");
            return;
        }
    
    }

    public void ChangeCoins(int amount)
    {
    }
    
    public void ChangeHealth(int amount)
    {
            print("you have " +health + " health");
             health = health + amount;
      
        Debug.Log("Health: " + health);

        if (health <=0)
        {
            Debug.Log("PLayer died.");
            manager.ResetScene();
        }
    }
    public void Shoot()
    {
        print("shoot fireball");
        cooldown = maxCooldown;
         GameObject Fireball = Instantiate(projectile_prefab, transform.position, Quaternion.identity);

        PlayerProjectile projectile= Fireball.GetComponent<PlayerProjectile>();
        projectile.SetDirection(facing);
    }
}
    