using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Damage : MonoBehaviour
{
    public Player_Life pHealth;
    public float damage;
    private Animator anim;
    private Rigidbody2D rb;
    private PlayerMove mov;
    private float hurForce = 10f;
    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    // private void OnCollisionEnter2D(Collision2D other)
    // {
    //     if(other.gameObject.CompareTag("Player"))
    //     {
    //         other.gameObject.GetComponent<Player_Life>().health -=damage;
    //         anim.SetTrigger("hurt");
    //     }

    // }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Player_Life>().health -= damage;
            Destroy(gameObject);
        }
        if (other.gameObject.CompareTag("TileMap"))
        {
            Destroy(gameObject);
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("Boss"))
        {
            Destroy(gameObject);
            other.gameObject.GetComponent<Boss>().health -= damage;
        }
    }
}