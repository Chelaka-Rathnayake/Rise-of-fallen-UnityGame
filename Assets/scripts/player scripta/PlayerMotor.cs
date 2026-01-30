using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity;
    public float speed = 5f;
    private bool isgrounded;
    public float gravity = -9.8f;
    public float jumphight = 3f;
    public float crouchtimer;
    private bool crouching;
    private bool sprinting;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        isgrounded = controller.isGrounded;

        crouchtimer += Time.deltaTime;
        float p = crouchtimer / 1;

        p *= p;

        if (crouching)
        {
            controller.height = Mathf.Lerp(controller.height, 1f, p);
        }
        else
        {
            controller.height = Mathf.Lerp(controller.height, 2f, p);
        }
        if (p>1)
        {
           
            crouchtimer = 0f;
        }

    }
    // recieve inputs and apply to charactor controller
    public void ProcessMove(Vector2 input)
    {
        Vector3 movedirection = Vector3.zero;
        movedirection.x = input.x;
        movedirection.z = input.y;
        controller.Move(transform.TransformDirection(movedirection)* speed * Time.deltaTime);
        
        playerVelocity.y += gravity * Time.deltaTime;
        if (isgrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }
        Debug.Log(playerVelocity.y);

        controller.Move(playerVelocity* Time.deltaTime);
    }
    public void jump()
    {
        if (isgrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumphight * -3.0f * gravity);
        }
    }
    public void crouch()
    {
        crouching = !crouching;
        crouchtimer = 0;
    
    }
    public void sprint()
    {
        sprinting = !sprinting;
        if (sprinting)
        {
            speed = 8;
        }
        else
        {
            speed = 5;
        }
    }
}
