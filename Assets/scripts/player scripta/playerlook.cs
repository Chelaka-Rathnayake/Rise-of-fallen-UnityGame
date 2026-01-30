using UnityEngine;

public class playerlook : MonoBehaviour
{
    public Camera cam;
    public float xrotation = 0f;

    public float xsensitivity = 30f;
    public float ysensitivity = 30f;
   
    public void processlook(Vector2 input)
    {
        float mousex = input.x;
        float mousey = input.y;

        // looking up dawn

        xrotation -= (mousey *Time.deltaTime)* ysensitivity;
        xrotation = Mathf.Clamp(xrotation, -80f, 80f);

        //camera transform

        cam.transform.localRotation = Quaternion.Euler(xrotation, 0f, 0f);

        //player rotation 
        transform.Rotate(Vector3.up * (mousex * Time.deltaTime) * xsensitivity);
    }
}
