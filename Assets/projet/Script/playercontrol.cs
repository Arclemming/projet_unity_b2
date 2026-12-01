using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class playercontrol : MonoBehaviour
{



    //[SerializeField] private int number = 0;
    public int damage = 1;
   
    public float walkSpeed = 4.0f;
    public float sprintSpeed = 8.0f;
    public bool toogleSprint = false;
    private bool isSprinting = false;
    public Animator animator = null;
    public ParticleSystem attackEffect = null;
    private Vector2 movementInput = Vector2.zero;
    private Rigidbody2D playerRigidbody = null;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Debug.Log("cc");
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
        AttackInput();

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


        float speed = walkSpeed;
        if (isSprinting)
            speed = sprintSpeed;
        transform.position += input * (speed * Time.deltaTime);

        //Animator Directional Mouvement Detection
        if (input.x != 0 || input.y != 0)
        {
            animator.SetFloat("Horizontal", input.x);
            animator.SetFloat("Vertical", input.y);
            animator.SetBool("Walking", true);

            float animatorSpeed = isSprinting ? 2 : 1;
            animator.speed = animatorSpeed;
        }
        else
        {
            animator.SetBool("Walking", false);
            animator.speed = 1;
        }

    }

    private void sprintInput()
    {
        if (Keyboard.current == null)
            return;

        if (toogleSprint)
        {
            if (Keyboard.current.leftShiftKey.isPressed)
            {
                isSprinting = !isSprinting;
            }
        }
        else
        {
            isSprinting = Keyboard.current.leftShiftKey.isPressed;
        }


    }



    private void AttackInput()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            attackEffect.Play();
            attackEffect.transform.right = movementInput;
            attackEffect.transform.rotation = Quaternion.Euler(0, 0, 90);

            Vector3 origin = transform.position + new Vector3(movementInput.x, movementInput.y, 0) * 0.5f;
            Vector3 size = Vector3.one * 1f;
            RaycastHit2D[] hit = Physics2D.BoxCastAll(origin, size, attackEffect.transform.eulerAngles.z, Vector3.zero, 0.0f);
            if (hit.Length > 0)
            {
                for (int i = 0; i < hit.Length; i++)
                {
                    GameObject hitObject = hit[i].transform.gameObject;

                    if (hitObject == gameObject)
                        continue;

                    Barre_de_vie health = hitObject.GetComponent<Barre_de_vie>();
                    if (health != null)
                        health.TakeDamage(damage);
                }
            }
        }






    }
}
