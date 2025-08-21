using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmRotation : MonoBehaviour
{
    public GameObject myPlayer;
    private SpriteRenderer playerSprite;

    void Start()
    {
        // Lấy SpriteRenderer để điều chỉnh hướng nhân vật
        playerSprite = myPlayer.GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        // Lấy vị trí chuột và tính toán góc xoay
        Vector3 difference = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        difference.Normalize();

        // Tính toán góc quay
        float rotationZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;

        // Xoay súng
        transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);

        // Xử lý nhân vật quay theo hướng súng
        if (rotationZ < -90 || rotationZ > 90)
        {
            // Quay ngược súng khi góc vượt quá giới hạn
            transform.localRotation = Quaternion.Euler(180, 0, -rotationZ);

            // Lật nhân vật nếu cần
            if (playerSprite != null && !playerSprite.flipX)
            {
                playerSprite.flipX = true;
            }
        }
        else
        {
            // Giữ súng ở góc bình thường
            transform.localRotation = Quaternion.Euler(0, 0, rotationZ);

            // Trả lại hướng nhân vật nếu cần
            if (playerSprite != null && playerSprite.flipX)
            {
                playerSprite.flipX = false;
            }
        }
    }
}
