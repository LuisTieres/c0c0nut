using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    float iFrames = 30f; // Invincibility time
    bool isHit;
    Rigidbody2D rb;
    float dirX;
    float tiltSpeed = 15f;
    Vector2 targetPos;
    Vector2 targetVelocity;
    public float fallSpeed = 2f;
    public float touchSpeed;
    bool wentThrough = false;
    float fastTimer = 120f;
    int stackedSpeed;
    public GameObject gManager;
    float healthPoints = 3;
    public Animator diverAnimatior;
    public Animator cameraAnimatior;
    private string onCamHit = "CameraOnHit";
    private string onHit = "OnHit";
    private string defaultState = "Character";
    public bool touchControls = false;

    void Start()
    {
        isHit = false;
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        rb.linearVelocity = ctx.ReadValue<Vector2>() * tiltSpeed;
        Vector2 gamepadLocation = ctx.ReadValue<Vector2>();
        if (gamepadLocation.y <= 0)
        {
            GoFaster();
        }

        if (gamepadLocation.y >= 0)
        {
            GoSlower();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (isHit)
        {
            cameraAnimatior.Play(onCamHit);
            diverAnimatior.Play(onHit);
            iFrames = iFrames - 0.5f;
            if (iFrames <= 0)
            {
                iFrames = 30f;
                diverAnimatior.Play(defaultState);
                isHit = false;

            }
        }

        if (wentThrough == true)
        {
            fastTimer = fastTimer - 0.5f;
        }
        if (fastTimer <= 0)
        {
            wentThrough = false;
            fallSpeed = 2f;
            fastTimer = 120f;
            stackedSpeed = 0;
        }

        if (touchControls == false)
        {
            dirX = Input.acceleration.x * tiltSpeed;
        }

    }

    private void FixedUpdate()
    {
        if (touchControls == false)
        {
            targetVelocity = new Vector2(dirX, 0f);
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, Time.deltaTime * 15f);
            if (Input.touchCount > 0 && !isHit)
            {
                GoFaster();
            }
        }
            transform.position = new Vector2(Mathf.Clamp(transform.position.x, -2f, 2), transform.position.y - (fallSpeed / 120));
        
    }

    public void GoFaster()
    {
        if (touchControls == false)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == UnityEngine.TouchPhase.Began)
            {
                Mathf.Lerp(fallSpeed, 6f, 5f);
                fallSpeed = 6f + stackedSpeed;
            }
            if (touch.phase == UnityEngine.TouchPhase.Ended || touch.phase == UnityEngine.TouchPhase.Canceled)
            {
                if (wentThrough == true)
                {
                    fallSpeed = 2f + stackedSpeed;
                }
                else
                {
                    Mathf.Lerp(fallSpeed, 2f, 2f);
                    fallSpeed = 2f;
                }
            }
        }
        else
        {
            Mathf.Lerp(fallSpeed, 6f, 5f);
            fallSpeed = 6f + stackedSpeed;
        }
    }
    public void GoSlower()
    {
        if (wentThrough == true)
        {
            fallSpeed = 2f + stackedSpeed;
        }
        else
        {
            Mathf.Lerp(fallSpeed, 2f, 2f);
            fallSpeed = 2f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) // Player Hits Obstacle
    {
        if (collision.gameObject.CompareTag("End"))
             SceneManager.LoadScene(0);

        if (collision.gameObject.CompareTag("Hitbox") && (isHit == false))
        {
            gManager.GetComponent<GameManager>().CheckHighScore();

            if (healthPoints > 1)
            {
                fallSpeed = 2f;
                healthPoints--;
                isHit = true;
                audioManager.instance.PlaySFX(audioManager.instance.randomSFX2);
            }
            else
            {
                audioManager.instance.PlaySFX(audioManager.instance.randomSFX1);
                SceneManager.LoadScene(0);
            }
        }


        float gmScore = gManager.GetComponent<GameManager>().Score;
        if (collision.tag == "MissCollider")
        {
            print("SpedUP");
            Destroy(collision.gameObject);
            if (wentThrough == true)
            {
                stackedSpeed += 1;
                fastTimer = 120f;
                fallSpeed = fallSpeed + 1f;
                gmScore += stackedSpeed;
                gManager.GetComponent<GameManager>().Score = gmScore;
                gManager.GetComponent<GameManager>().CheckHighScore();

            }
            if (wentThrough == false)
            {
                stackedSpeed += 1;
                wentThrough = true;
                fallSpeed = fallSpeed + 1f;
                gmScore += 1f;
                gManager.GetComponent<GameManager>().Score = gmScore;
                gManager.GetComponent<GameManager>().CheckHighScore();

            }
        }
    }
    public void Touch()
    {
        if (touchControls == false)
        touchControls = true;
        if (touchControls == true)
        touchControls = false;
    }
   

}

