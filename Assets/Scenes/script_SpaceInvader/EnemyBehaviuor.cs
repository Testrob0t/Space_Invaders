using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyBehaviuor : MonoBehaviour
{
    
    variaveis var;
    public GameObject projectile;
    int shot;
    float cool_down;
    bool can_attack = false;
    public static bool movimento = true;
    void Start()
    {
        
        var = gameObject.GetComponent<variaveis>();
        var.attack_speed = 7;
    }

    // Update is called once per frame
    void Update()
    {
        cooldown();
        if (can_attack == true )
        {
            shot = Random.Range(0,26);
            if(shot == 5)
            {
                 GameObject tiro = Instantiate(projectile,transform.position,Quaternion.identity);
                 tiro.GetComponent<Rigidbody2D>().AddForce(Vector2.down * 100,ForceMode2D.Force);
                 cool_down = 0;
                 can_attack = false;
            }
            else
            {
                 cool_down = 0;
                 can_attack = false;
            }
        }
    }
    void FixedUpdate()
    {
        Moves();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PlayerProjectile")
        {
            Destroy(this.gameObject);
           
        }
    }
   void cooldown()
    {
        if(cool_down > var.attack_speed && can_attack == false)
        {
            can_attack = true;
        }
        else
        {
            cool_down += Time.deltaTime;
        }
    }
    void Moves()
    {
        if(movimento == true)
        {
           transform.position += new Vector3(var.enemy_speed,0,0);    
        }
        if(movimento == false)
        {
            transform.position += new Vector3(-var.enemy_speed,0,0);
        }
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
       

    if (collision.gameObject.tag == "fimD")
    {
      movimento = false;
    }

    if (collision.gameObject.tag == "fim")
    {
       movimento = true;
    }  
   
    }
}
