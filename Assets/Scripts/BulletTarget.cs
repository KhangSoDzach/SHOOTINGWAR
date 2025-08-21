using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletTarget : MonoBehaviour
{
    GameObject target;
    public float speed;
    Rigidbody2D bulletRB;
    void Start()
    {
        bulletRB = GetComponent<Rigidbody2D>();
        target = GameObject.FindGameObjectWithTag("Player");
        Vector2 moveDir = (target.transform.position - transform.position).normalized * speed;
        bulletRB.velocity = new Vector2(moveDir.x,moveDir.y);
        Destroy(this.gameObject,2);
    }
    /*
    void OnTriggerEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("TileMap"))
        {
            Destroy(gameObject);
        }
    }
    */

}
