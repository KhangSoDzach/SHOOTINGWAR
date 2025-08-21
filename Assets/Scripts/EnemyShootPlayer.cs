using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class EnemyShootPlayer : MonoBehaviour
{
    public float shootingRange;
    public float fireRate = 1f;
    private float nextFireTime;
    public GameObject bullet;
    public GameObject bulletParent;
    private Transform player;
    private ShootScripts shoot;
    public Animator anim;
    public Boss boss;
    private bool changeStage2 = true;
    [SerializeField]private AudioSource shootEffect;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        boss = GetComponent<Boss>();
    }

    // Update is called once per frame
    void Update()
    {
        float distanceFromPlayer = Vector2.Distance(player.position, transform.position);
        if(distanceFromPlayer<= shootingRange && nextFireTime<Time.time)
        {
            Instantiate(bullet,bulletParent.transform.position,Quaternion.identity);
            nextFireTime = Time.time + fireRate;
            anim.SetTrigger("Shoot");
            shootEffect.Play();
            if ((boss.health <= 200) && (changeStage2))
            {
                fireRate = fireRate - 0.5f;
                changeStage2 = false;
            }
        }
        anim.SetTrigger("Idle");
        boss.LookPlayer();
    }
    // void OnCollisionEnter2D(Collision2D other)
    // {
    //     if(other.gameObject.CompareTag("Bullet"))
    //     {
    //         Destroy(other.gameObject);
    //         Destroy(gameObject);
    //     }
    // }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
    }
}
