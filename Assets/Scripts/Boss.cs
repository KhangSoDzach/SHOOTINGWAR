using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    public float health;
    public float maxHealth;
    private Animator anim;
    private float timeBwtDamage = 1.5f;
    public Image bossHeathBar;
    public GameObject death;
    public Transform player;
    private bool isFlipped=false;
    public EnemyShootPlayer esp;
    bool update = true;
    void Start()
    {
        maxHealth = health;
        anim = GetComponent<Animator>();
        if((GameObject.Find("LoadSystem").GetComponent<LoadScript>().update) && (update)){
            health = GameObject.Find("LoadSystem").GetComponent<LoadScript>().boss;
            // this.gameObject.transform.position = new Vector2(GameObject.Find("LoadSystem").GetComponent<LoadScript>().playerPositionX, GameObject.Find("LoadSystem").GetComponent<LoadScript>().playerPositionY);
            update = false;
        }
        esp = GetComponent<EnemyShootPlayer>();
    }
    void Update()
    {
        bossHeathBar.fillAmount = Mathf.Clamp(health/maxHealth,0,1);
        // them de an thanh mau
        if(GetComponent<Renderer>().isVisible){
            bossHeathBar.enabled = true;
        }
        else{
            bossHeathBar.enabled = false;
        }
        // het lenh de an hien thi thanh mau
        if (health <= 100) {
            anim.SetTrigger("stageTwo");
        }   

        if (health <= 0) {
            anim.SetTrigger("death");
            gameObject.GetComponent<Boss>().enabled = false;
            esp.enabled = false;
        }

        // give the player some time to recover before taking more damage !
        if (timeBwtDamage > 0) {
            timeBwtDamage -= Time.deltaTime;
        }
    }
    public void LookPlayer()
    {
        UnityEngine.Vector3 flipped = transform.localScale;
        flipped.z *= -1f;
        if(transform.position.x>player.position.x && isFlipped)
        {
            transform.localScale = flipped;
            transform.Rotate(0f,180f,0f);
            isFlipped = false;
        }
        else if(transform.position.x<player.position.x && !isFlipped)
        {
            transform.localScale = flipped;
            transform.Rotate(0f,180f,0f);
            isFlipped = true;
        }
    }
    public void Death(){
        Destroy(gameObject);
    }
}
