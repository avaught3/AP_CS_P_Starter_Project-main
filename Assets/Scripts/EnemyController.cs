using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
   public Transform target = null; 
   
    private bool inRange = false;
    Vector3 target_position;
    float speed = 3;
   [SerializeField] private GameObject detection;
   bool attacking = false;
   [SerializeField] private List<Transform> targetTransforms = new List<Transform>();
   int patrolNumber = 0;
   [SerializeField]  private int health = 5;
   bool isPlatformer = false;
   private Rigidbody2D body;
    
    public void Start()
    {
       body = GetComponent<Rigidbody2D>();
         target = targetTransforms[0];
           target_position = target.position;
           Scene currentScene = SceneManager.GetActiveScene();
       if(currentScene.name == "Overworld")
        {
            isPlatformer = false;
            body.gravityScale = 0;
        }
       else
        {
            isPlatformer = true;
            body.gravityScale =1;
        }
    }

    public void Update()
    {
        if(inRange)
        {
             target_position = target.position;
        }
       else
        {
            target_position = targetTransforms[patrolNumber].position;

            if(Vector3.Distance(transform.position, targetTransforms[patrolNumber].position)<.1)
            {
                patrolNumber +=1;
                if(patrolNumber == targetTransforms.Count)
                {
                    patrolNumber =0;
                }
            }
        }
        float step = speed * Time.deltaTime;
         transform.position = Vector3.MoveTowards(transform.position, target_position, step);
        
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
       if (other.gameObject.CompareTag("Player"))
        {
            print("Player is in range");
            inRange = true;
            target = other.gameObject.transform;
        } 
    }

      public void OnTriggerExit2D(Collider2D other)
    {
       if (other.gameObject.CompareTag("Player"))
        {
            print("Player is out of range");
            inRange = false;
            target = null;
        } 
    }
    public void ChangeHealth(int amount)
    {
        health = health-amount;
        if(health<0)
        {
            Die();
        }
    }
   
    void Die()
    {
        Destroy(gameObject);
    }

}