using UnityEngine;

public class WallFunc : MonoBehaviour
{
    variaveis var;
    void Start()
    {
        var = gameObject.GetComponent<variaveis>();
        
    }

    void Update()
    {
        if(var.wall_hp <= 0)
        {
            Destroy(this.gameObject);
        }
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "EnemyProjectile" || collision.gameObject.tag == "PlayerProjectile")
        {
            var.wall_hp -= 1;
        }
    }
}
