using UnityEngine;

public class EnemyProjcDuration : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "EndBorder" || collision.gameObject.tag == "Player" || collision.gameObject.tag == "PlayerProjectile" || collision.gameObject.tag == "Wall")
        {
            Destroy(this.gameObject);
        }

    }
}
