using UnityEngine;

public class LevelDown : MonoBehaviour
{
 
    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject Player = GameObject.FindWithTag("Player");
        GameObject gameManager = GameObject.FindWithTag("Manager");
        if (other.gameObject == Player)
        {
            gameManager.GetComponent<GameManager>().Level += 1;
        }
    }
}
