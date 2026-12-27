using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    SpriteRenderer sr;

    Rigidbody2D rb;

    public float speed = 0f;

    public Vector2 direction;

    private Vector2 dashDirection;
    private float dashTimer = 0f;
    public float dashspeed = 8f;
    public float dashTime = 0.15f;

    public float dashCooldown = 1f;

    public float nextdashtime = 0f;

    public GameObject snowballPrefab;

    private bool hasSnowball = false;

    private Animator anim;

    public int health = 5;

    public SnowBallPickUp pickup;


    public bool platformer = false;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float jumpForce = 8f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (platformer) rb.gravityScale = 2.5f;
        else rb.gravityScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // pause / game over alatt ne mozogjon
        if (Time.timeScale == 0f) return;

        if (platformer && transform.position.y < -10f)
        {
            GameManager.Instance.JatekVege();
            return;
        }

        PlayerMovement();

        Vector2 mozgás = direction * speed;
        if(dashTimer > 0)
        {
            mozgás = dashDirection * dashspeed;
            dashTimer -= Time.deltaTime;
        }

        if(rb != null)
        {
            if (platformer)
            {
                rb.linearVelocity = new Vector2(mozgás.x, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = mozgás;
            }
        }
        else
        {
            transform.position += (Vector3)mozgás * Time.deltaTime;
        }
    }

    void PlayerMovement()
    {
        float h = 0f;
        float v = 0f;
        if (Keyboard.current.dKey.isPressed)
        {
            h = 1f;
            sr.flipX = false;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            h = -1f;
            sr.flipX = true;
        }
        if (!platformer)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                v += 1f;
            }
            else if (Keyboard.current.sKey.isPressed)
            {
                v -= 1f;
            }
        }
        if (h != 0f || v != 0f)
        {
            anim.SetFloat("Speed", 1f);
            speed = 3f;
            direction = new Vector2(h, v).normalized;
        }
        else
        {
            anim.SetFloat("Speed", 0f);
            speed = 0f;
            direction = Vector2.zero;
        }

        if(Keyboard.current.leftShiftKey.wasPressedThisFrame && direction != Vector2.zero && nextdashtime <= Time.time)
        {
            dashDirection = direction;
            dashTimer = dashTime;
            nextdashtime = Time.time + dashCooldown;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && hasSnowball)
        {
            Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 mouseDirection = mouse - (Vector2)transform.position;

            GameObject snowBall = Instantiate(snowballPrefab, transform.position, Quaternion.identity);
            snowBall.GetComponent<SnowBall>().Launch(mouseDirection, true);
            hasSnowball = false;
        }
        if (platformer)
        {
            bool talajon = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
            if (Keyboard.current.spaceKey.wasPressedThisFrame && talajon)
            {
                Ugras();
            }
        }

    }

    public void Ugras()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (hasSnowball || !collision.CompareTag("snowpile")) return;

        hasSnowball = true;
        Destroy(collision.gameObject);
        pickup.Spawn();

        /*
        if (collision.CompareTag("Hóember"))
        {
            Debug.Log("Összetört a hóember");
            Destroy(collision.gameObject);
        }
        else if(collision.CompareTag("Fa"))
        {
            Debug.LogWarning("Nem hóemberrel ütköztél");
            collision.gameObject.GetComponent<SpriteRenderer>().flipY = true;
        }
        else if (collision.CompareTag("Level2"))
        {
            SceneManager.LoadScene("Level2");
        }
        */
    }

    IEnumerator WaitForHitAnim()
    {
        anim.SetBool("Hit", true);
        yield return new WaitForSeconds(0.3f);
        anim.SetBool("Hit", false);
    }

    public void TakeDamage(int damage)
    { 
        health -= damage;
        StartCoroutine(WaitForHitAnim());
        if (health <= 0)
        {
            // hogy a HUD-on ne legyen -1
            health = 0;
            GameManager.Instance.JatekVege();
        }
    }
}
