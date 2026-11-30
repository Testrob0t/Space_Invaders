using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMove : MonoBehaviour
{
    public GameObject game_over;
    public GameObject projectile;
    Rigidbody2D rb;
    variaveis var;
    float cooldown_;
    bool can_attack = true;
    void Start()
    {
        var = gameObject.GetComponent<variaveis>();
        rb = gameObject.GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        cooldown();
        if (Input.GetMouseButton(0) && can_attack == true)
        {  
            GameObject instance_projectile = Instantiate(projectile,transform.position + new Vector3(0,0.5f,0),Quaternion.identity);
            instance_projectile.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 100,ForceMode2D.Force);
            cooldown_ = 0;
            can_attack = false;
        }
    }
    void FixedUpdate()
    {
        move();
    }
    void move()
    {
        float horizontal = Input.GetAxis("Horizontal");
        Vector2 sentido = new Vector2 (horizontal,0);
        rb.linearVelocity = sentido* var.move_speed;
    }
 
    void cooldown()
    {
        if (cooldown_ > var.attack_speed && can_attack == false)
        {
            can_attack = true;
        }
        else
        {
            cooldown_ += Time.deltaTime;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "EnemyProjectile")
        {
            Destroy(this.gameObject);
            game_over.SetActive(true);
        }
    }
}
