using UnityEngine;

public class projectileDuration : MonoBehaviour
{
    variaveis var;
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "EndBorder" || collision.gameObject.tag == "Enemy" ||collision.gameObject.tag == "EnemyProjectile" ||collision.gameObject.tag == "Wall")
        {
            Destroy(this.gameObject);
        }
        
    }
}
