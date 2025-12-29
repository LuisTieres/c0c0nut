using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public GameObject[] Obstacles;
    public GameObject Player;
    float distanceGone;
    [SerializeField] TextMeshProUGUI distanceText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI highscoreText;
    public float Score;
    public float[] obstacle3Position;
    public int foregroundSortingOrder = 5;
    public float Level;

    public float startTimer = 60;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highscoreText.text = (PlayerPrefs.GetInt("HighScore")).ToString();
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {
        CheckControlScheme();
        if (Time.timeScale > 0)
        {
            distanceGone += Player.GetComponent<PlayerController>().fallSpeed / 120;
            Score += Player.GetComponent<PlayerController>().fallSpeed / 120;
            CheckHighScore();
            distanceText.text = System.Math.Round(distanceGone).ToString();
            startTimer -= 1;
            if (startTimer <= 0)
            {
                if (Level == 0)
                {
                    GameObject Box = Instantiate(Obstacles[Random.Range(0, 3)], transform.position, Quaternion.identity);
                    if (Box.CompareTag("Obstacle_1")) //Baloon
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_2")) //Kite
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_3")) //Airplane
                    {
                        Box.transform.position = new Vector2(obstacle3Position[Random.Range(0, obstacle3Position.Length)], GameObject.FindWithTag("Player").transform.position.y - Random.Range(4f, 8f));
                    }
                }
                else if (Level == 1)
                {
                    GameObject Box = Instantiate(Obstacles[Random.Range(3, 6)], transform.position, Quaternion.identity);
                    if (Box.CompareTag("Obstacle_1")) //Baloon
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_2")) //Kite
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_3")) //Airplane
                    {
                        Box.transform.position = new Vector2(obstacle3Position[Random.Range(0, obstacle3Position.Length)], GameObject.FindWithTag("Player").transform.position.y - Random.Range(4f, 8f));
                    }
                }
                else if (Level == 2)
                {
                    GameObject Box = Instantiate(Obstacles[Random.Range(6, 9)], transform.position, Quaternion.identity);
                    if (Box.CompareTag("Obstacle_1")) //Baloon
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_2")) //Kite
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_3")) //Airplane
                    {
                        Box.transform.position = new Vector2(obstacle3Position[Random.Range(0, obstacle3Position.Length)], GameObject.FindWithTag("Player").transform.position.y - Random.Range(4f, 8f));
                    }
                }
                else if (Level == 3)
                {
                    GameObject Box = Instantiate(Obstacles[Random.Range(9, 12)], transform.position, Quaternion.identity);
                    if (Box.CompareTag("Obstacle_1")) //Baloon
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_2")) //Kite
                    {
                        Box.transform.position = new Vector2(Random.Range(-2f, 2f), GameObject.FindWithTag("Player").transform.position.y - 8);
                    }
                    else if (Box.CompareTag("Obstacle_3")) //Airplane
                    {
                        Box.transform.position = new Vector2(obstacle3Position[Random.Range(0, obstacle3Position.Length)], GameObject.FindWithTag("Player").transform.position.y - Random.Range(4f, 8f));
                    }
                }


                startTimer = 60;
            }
        }
    }
    public void CheckHighScore()
    {
        scoreText.text = System.Math.Round(Score).ToString();
        if (Score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", Mathf.RoundToInt(Score));
        }
    }
    public void CheckControlScheme()
    {
        GameObject gamePad = GameObject.FindWithTag("GamePad");

        if (Player.GetComponent<PlayerController>().touchControls == true)
        {
            gamePad.SetActive(false);
        }
    }
    void SetSortingOrder(GameObject obj, int order)
    {
        // Handle SpriteRenderer
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = order;
        }

        // Handle multiple renderers (for composite objects)
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.sortingOrder = order;
        }
    }
}
