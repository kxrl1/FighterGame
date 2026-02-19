using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float horizontalInput;
    float moveSpeed = 8f;
    bool isFacingRight = true; 
    float jumpPower = 25f;
    bool isJumping = false;
    bool isCrouching = false;

    Rigidbody2D rb;

    [Header("Fighting Game Settings")]
    public Transform opponent; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        isCrouching = Input.GetAxisRaw("Vertical") < 0 && !isJumping;

        FaceOpponent();

        if(Input.GetButtonDown("Jump") && !isJumping && !isCrouching)
        {
            // Nüüd anname hüppel ainult ülespoole jõudu juurde, 
            // külgsuunas liikumist juhib nüüdsest FixedUpdate
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            isJumping = true;
        }
    }

    private void FixedUpdate()
    {
        if (isCrouching)
        {
            // Küürutades horisontaalne liikumine peatub
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
        else
        {
            // Eemaldasime piirangu! Nüüd rakendatakse kiirust ka siis, kui isJumping on tõene.
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
        }
    }

    void FaceOpponent()
    {
        if (opponent == null) return;

        if (opponent.position.x > transform.position.x && !isFacingRight)
        {
            Flip();
        }
        else if (opponent.position.x < transform.position.x && isFacingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 ls = transform.localScale;
        ls.x *= -1f;
        transform.localScale = ls;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
        }
    }
}