using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using Unity.Mathematics;

public class Boss : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
   private float cooldown = 0f;
    private float maxCooldown = 1.5f;
    [SerializeField] private GameObject projectile_prefab;

 [SerializeField] Transform spawnpoint;
    void Start()
    {
         body = GetComponent<Rigidbody2D>();
         target = targetTransforms[0];
        target_position = target.position;
        body.gravityScale =3;
        cooldown = maxCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if(inRange)
        {
             target_position = target.position;
            cooldown-= Time.deltaTime;
        
        if (cooldown <=0)
         { 
            {
                Shoot();

                cooldown = maxCooldown;
            }
        
        } 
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
     private void Shoot()
    {
        cooldown = maxCooldown;

        print("Shoot Player");

     GameObject E_Fireball = Instantiate(projectile_prefab, spawnpoint.position, quaternion.identity);

     Projectile projectile= E_Fireball.GetComponent<Projectile>();
     projectile.target = target;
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
