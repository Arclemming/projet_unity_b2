using UnityEngine;
using UnityEngine.InputSystem;

public class playercontrol : MonoBehaviour

{
    public float walkSpeed = 4.0f;
    private Vector2 movementInput = Vector2.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      Debug.Log("Player control script started.");
    }

    // Update is called once per frame
    void Update()
    {
        MovementInput();
    }
    private void MovementInput()
    {
        if (Keyboard.current == null)
            return;

        Vector3 input = new Vector3();
        if (Keyboard.current != null && Keyboard.current.dKey.isPressed)
        {
            input.x += 1;

        }
        if (Keyboard.current != null && Keyboard.current.aKey.isPressed)
        {
            input.x -= 1;


        }
        if (Keyboard.current != null && Keyboard.current.wKey.isPressed)
        {
            input.y += 1;

        }
        if (Keyboard.current != null && Keyboard.current.sKey.isPressed)
        {
            input.y -= 1;

        }
    }

}
