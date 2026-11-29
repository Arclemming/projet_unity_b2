using UnityEngine;
using UnityEngine.InputSystem;

public class playercontrol : MonoBehaviour
{
   
    public float Vector3;
    public float walkSpeed = 4.0f;
    public float sprintSpeed = 8.0f;
    public bool toogleSprint = false;
    private bool isSprinting = false;
    private Vector2 movementInput = Vector2.zero;
    
    private Rigidbody2D playerRigidbody = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("bite");


    }
    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();

    }
    // Update is called once per frame
    void Update()
    {
        MovementInput();
        sprintInput();

    }

    private void MovementInput()
    {
        if (Keyboard.current == null)
            return;

        Vector3 input = new Vector3();
        if (Keyboard.current != null && Keyboard.current.dKey.isPressed)
        {
            input.x += 1;
          Debug.Log("d");
        }
        if (Keyboard.current != null && Keyboard.current.aKey.isPressed)
        {
            input.x -= 1;
            Debug.Log("q");
        }
        if (Keyboard.current != null && Keyboard.current.wKey.isPressed)
        {
            input.y += 1;
            Debug.Log("z");
        }
        if (Keyboard.current != null && Keyboard.current.sKey.isPressed)
        {
            input.y -= 1;
            Debug.Log("s");
        }
        

    }



    private void sprintInput()
    {
        if (Keyboard.current == null)
            return;

        if (toogleSprint)
        {
            if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
            {
                isSprinting = !isSprinting;
            }
        }
        else
        {
            isSprinting = Keyboard.current.leftShiftKey.isPressed;
        }


    }

}
