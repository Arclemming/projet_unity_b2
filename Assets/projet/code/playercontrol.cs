using UnityEngine;
using UnityEngine.InputSystem;

public class playercontrol : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("bite");


    }

    // Update is called once per frame
    void Update()
    {
        InputSystem.actions.FindAction("Move");

    }

    public void OnMove()
    {
        
    }

    






}
