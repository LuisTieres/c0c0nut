using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class ControlCheck : MonoBehaviour
{
    bool touchControlsMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void Update()
    {
        GameObject playerCharacter = GameObject.FindWithTag("Player");
        playerCharacter.GetComponent<PlayerController>().touchControls = touchControlsMenu;
    }

    // Update is called once per frame
    public void TouchControl()
    {
        if (touchControlsMenu == false)
            touchControlsMenu = true;
        if (touchControlsMenu == true)
            touchControlsMenu = false;
    }
}
