using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private float dirX;
    private Animator anim;
    private SpriteRenderer sprite;
    private BoxCollider2D coll;
    [SerializeField] private LayerMask jumpableGround;
    [SerializeField] private float speed = 5.0f;
    private Rigidbody2D rb;
    [SerializeField] private float jumpPower = 5.0f;
    private Vector3 respawnPoint;
    public GameObject fallDeath;
    public Player_Life pHealth;

    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallCheckDistance = 0.1f;
    [SerializeField] private float wallPushForce = 10f;

    private enum MovementState { idle, running, jumping, falling, hurt }
    [SerializeField] private AudioSource jumpSoundEffect;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        respawnPoint = transform.position;
        pHealth = GetComponent<Player_Life>();
    }

    private void Update()
    {
        if (Time.timeScale > 0)
        {
            // Di chuyển ngang
            dirX = Input.GetAxisRaw("Horizontal");
            rb.velocity = new Vector2(dirX * speed, rb.velocity.y);

            // Nhảy
            if (Input.GetButtonDown("Jump") && IsGround())
            {
                jumpSoundEffect.Play();
                rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            }

            // Cập nhật hoạt ảnh
            UpdateAnimationUpdate();

            // Xử lý đẩy nhân vật ra khỏi tường
            HandleWallPush();
        }
    }

    private void UpdateAnimationUpdate()
    {
        MovementState state;

        if (dirX > 0f)
        {
            state = MovementState.running;
            sprite.flipX = false;
        }
        else if (dirX < 0f)
        {
            state = MovementState.running;
            sprite.flipX = true;
        }
        else
        {
            state = MovementState.idle;
        }

        if (rb.velocity.y > 0.1f)
        {
            state = MovementState.jumping;
        }
        else if (rb.velocity.y < -0.1f)
        {
            state = MovementState.falling;
        }

        anim.SetInteger("state", (int)state);

        // Cập nhật vị trí của fallDeath theo nhân vật
        fallDeath.transform.position = new Vector2(transform.position.x, fallDeath.transform.position.y);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Fall"))
        {
            // Gọi hàm Die() từ Player_Life
            if (pHealth != null)
            {
                pHealth.Die();
            }
            else
            {
                Debug.LogError("Player_Life component is missing on the Player object!");
            }
        }
    }


    private bool IsGround()
    {
        // Kiểm tra nhân vật đang đứng trên mặt đất
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.2f, jumpableGround);
    }

    private void HandleWallPush()
    {
        // Kiểm tra nếu nhân vật đang chạm tường
        bool touchingWallRight = Physics2D.Raycast(transform.position, Vector2.right, wallCheckDistance, wallLayer);
        bool touchingWallLeft = Physics2D.Raycast(transform.position, Vector2.left, wallCheckDistance, wallLayer);

        if ((touchingWallRight && dirX > 0) || (touchingWallLeft && dirX < 0))
        {
            // Đẩy nhân vật ra khỏi tường
            float pushDirection = touchingWallRight ? -1 : 1;
            rb.AddForce(new Vector2(pushDirection * wallPushForce, 0f), ForceMode2D.Impulse);
        }
    }
}
