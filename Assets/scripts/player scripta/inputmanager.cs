using UnityEngine;

public class inputmanager : MonoBehaviour
{
    private Playerinput playerinput;
    public Playerinput.OnfootActions Onfoot;
    private PlayerMotor motor;
    private playerlook look;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerinput = new Playerinput();
        Onfoot = playerinput.Onfoot;
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<playerlook>();

        Onfoot.Jump.performed += ctx => motor.jump(); //callback contect ekk dla jump ek call krnw
        Onfoot.Crouch.performed += ctx => motor.crouch();
        Onfoot.Sprint.performed += ctx => motor.sprint();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        motor.ProcessMove(Onfoot.Movement.ReadValue<Vector2>());
    }
    private void LateUpdate()
    {
        look.processlook(Onfoot.Look.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        Onfoot.Enable();
    }
    private void OnDisable()
    {
        Onfoot.Disable();
    }
}


