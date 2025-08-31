using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rigidBody;
    private Animator animator;
    private AudioSource audio;
    public Joystick joystick;
    public float walkSpeed = 1.5f;
    public float runSpeed = 3f;
    private Boolean facingRight = true;

    private void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        float x = joystick.Horizontal;
        float y = joystick.Vertical;
        float speed;

        if (Math.Abs(x) > 0f || Math.Abs(y) > 0f)
        {
            animator.SetFloat("speed", Math.Abs(x) > Math.Abs(y) ? Math.Abs(x) : Math.Abs(y));
            if (!audio.isPlaying)
            {
                audio.Play();
            }

            if (Math.Abs(x) > 0.7f || Math.Abs(y) > 0.7f)
            {
                audio.pitch = 3;
            }
            else
            {
                audio.pitch = 1;
            }
        }
        else
        {
            animator.SetFloat("speed", 0);
            audio.Stop();
        }

        if (x >= 0 && !facingRight)
        {
            Flip();
        }
        else if (x < 0 && facingRight)
        {
            Flip();
        }

        if (Math.Abs(x) > 0.7f || Math.Abs(y) > 0.7f)
        {
            speed = runSpeed;
        }
        else
        {
            speed = walkSpeed;
        }

        rigidBody.velocity = new Vector2(x, y).normalized * speed;
    }

    private void Flip()
    {
        facingRight = !facingRight;
        var scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}