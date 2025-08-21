using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player_Life : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    public Image healthBar;
    public float health = 50f;
    public float maxHealth;
    public float healthPlayer;
    [SerializeField] private float damageFromEnemy = 10f; // Lượng máu mất khi va chạm Enemy
    [SerializeField] private AudioSource pHurt;
    [SerializeField] private AudioSource brokenTrap;

    void Start()
    {
        maxHealth = health;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Nếu có hệ thống LoadScript, lấy dữ liệu từ đó
        if (GameObject.Find("LoadSystem").GetComponent<LoadScript>().update)
        {
            health = GameObject.Find("LoadSystem").GetComponent<LoadScript>().health;
            this.gameObject.transform.position = new Vector2(
                GameObject.Find("LoadSystem").GetComponent<LoadScript>().playerPositionX, 
                GameObject.Find("LoadSystem").GetComponent<LoadScript>().playerPositionY
            );
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().update = false;
        }
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // SceneManager.LoadScene(0);
    }

    void Update()
    {
        // Cập nhật thanh máu
        healthBar.fillAmount = Mathf.Clamp(health / maxHealth, 0, 1);

        // Giới hạn máu không vượt quá max hoặc nhỏ hơn 0
        if (health <= 0)
        {
            health = 0;
            Die();
        }
        else if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Nhặt hộp máu
        if (other.gameObject.CompareTag("MedicalBox"))
        {
            Destroy(other.gameObject);
            health += healthPlayer; // Hồi máu
        }

        // Trúng đạn từ Enemy
        if (other.gameObject.CompareTag("EnemyBullet"))
        {
            health -= damageFromEnemy; // Giảm máu
            pHurt.Play();
        }

        // Chạm vào bẫy
        if (other.gameObject.CompareTag("Trap"))
        {
            Destroy(other.gameObject);
            health -= damageFromEnemy; // Giảm máu
            pHurt.Play();
        }

        // Chạm vào Enemy
        if (other.gameObject.CompareTag("Enemy"))
        {
            health -= damageFromEnemy; // Giảm máu khi va chạm Enemy
            pHurt.Play();

            // Hủy đối tượng Enemy (nếu cần)
            Destroy(other.gameObject);
        }
    }

    public void Die()
    {
        rb.bodyType = RigidbodyType2D.Static;
        anim.SetTrigger("death");
    }
}
