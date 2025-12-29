using UnityEngine.Tilemaps;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Obstacle : MonoBehaviour
{
    float destroyTimer = 210;
    float boxSpeedV = 8f;
    float boxSpeedVP = 2f;
    float boxSpeedH = 2f;
    public float[] planeSpeeds;
    float startPosition;
    public Finish coreCheck; 
    SpriteRenderer spriteRenderer;
    

    public void Start()
    {
        startPosition = transform.position.x;
        spriteRenderer = GetComponent<SpriteRenderer>();
        GameObject managerCode = GameObject.FindWithTag("Manager");
        // Check the tag immediately when the object spawns
        if (gameObject.CompareTag("Obstacle_3"))
        {
            if (managerCode.GetComponent<GameManager>().Level == 0)
            {
                // Play plane SFX
                audioManager.instance.PlaySFX(audioManager.instance.plane);
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale > 0)
        {
            coreCheck = FindAnyObjectByType<Finish>();
            if (coreCheck.reachedCore == true)
            {
                spriteRenderer.flipY = true;
            }
                if (gameObject.CompareTag("Obstacle_1"))
                {
                    transform.position = new Vector2(transform.position.x, transform.position.y + (boxSpeedV / 120));
                }
                else if (gameObject.CompareTag("Obstacle_2"))
                {
                    if (startPosition <= 0)
                    {
                        transform.position = new Vector2(transform.position.x + (boxSpeedH / 120), transform.position.y + (boxSpeedV / 120));
                    }
                    else
                    {
                        spriteRenderer.flipX = true;
                        transform.position = new Vector2(transform.position.x - (boxSpeedH / 120), transform.position.y + (boxSpeedV / 120));
                    }

                }
                else if (gameObject.CompareTag("Obstacle_3"))
                {
                    if (startPosition <= 0)
                    {
                        transform.position = new Vector2(transform.position.x + (planeSpeeds[Random.Range(0, planeSpeeds.Length)] / 120), transform.position.y + (boxSpeedVP / 120));
                    }
                    else
                    {
                        spriteRenderer.flipX = true;
                        transform.position = new Vector2(transform.position.x - (planeSpeeds[Random.Range(0, planeSpeeds.Length)] / 120), transform.position.y + (boxSpeedVP / 120));
                    }
                }
            
            destroyTimer -= 1;
            if (destroyTimer <= 0)
            {
                boxSpeedH = boxSpeedH + 0.05f;
                boxSpeedV = boxSpeedV + 0.05f;
                Destroy(gameObject);
            }
        }
        
    }
    
}
