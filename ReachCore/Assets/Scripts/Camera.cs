using UnityEngine;

public class Camera : MonoBehaviour
{

    public GameObject Character;
    public GameObject Screen;
    public float Offset = 2;
    // Update is called once per frame
    void Update()
    {
        //if(Screen.transform.position.y > -100)
        //{
            Screen.transform.position = new Vector3(0, Character.transform.position.y - Offset, Character.transform.position.z - 10);
       // }
        
    }
}
