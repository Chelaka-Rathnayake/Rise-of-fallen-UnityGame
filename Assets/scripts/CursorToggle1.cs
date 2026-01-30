using UnityEngine;

public class cursorToggle : MonoBehaviour
{
    private bool cursorToggled = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) // Toggle mouse with T
        {
            cursorToggled = !cursorToggled;

            if (cursorToggled)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }
}
