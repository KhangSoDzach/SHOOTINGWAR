using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootScripts : MonoBehaviour
{
    public Transform gun;
    public Animator gunAnimator;
    Vector2 direction;
    public GameObject bullet;
    public float bulletSpeed;
    public float fireRate;
    float ReadyForNextShot;
    public Transform shootPoint;
    public float damage;
    [SerializeField] private AudioSource shootEffect;

    void Update()
    {
        // Lấy vị trí chuột trong không gian thế giới
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direction = mousePos - (Vector2)gun.position;

        // Xoay súng về hướng chuột
        FaceMouse();

        // Xử lý bắn súng
        if (Input.GetMouseButton(0))
        {
            if (Time.time > ReadyForNextShot)
            {
                shootEffect.Play();
                ReadyForNextShot = Time.time + 1 / fireRate;
                Shoot();
            }
        }
    }

    void FaceMouse()
    {
        // Xoay súng dựa vào hướng chuột
        gun.transform.right = direction;
    }

    void Shoot()
    {
        // Tạo viên đạn và bắn ra theo hướng của shootPoint
        GameObject BulletIns = Instantiate(bullet, shootPoint.position, shootPoint.rotation);
        BulletIns.GetComponent<Rigidbody2D>().AddForce(shootPoint.right * bulletSpeed);
        gunAnimator.SetTrigger("Shoot");
        Destroy(BulletIns, 3f);
    }
}
