using UnityEngine;
using UnityEngine.InputSystem;

public class playercontrol : MonoBehaviour
{
    public int damage = 1;

    public float walkSpeed = 4.0f;
    public float sprintSpeed = 8.0f;
    public bool toogleSprint = false;
    private bool isSprinting = false;
    public Animator animator = null;
    public ParticleSystem attackEffect = null;

    
    private Vector2 lastDirection = Vector2.down;

   
    public int buffDamage = 2;
    public float buffSpeed = 2.0f;
    public float buffDuration = 5.0f;
    public float buffCooldown = 10.0f;
    private bool isBuffed = false;
    private float buffTimer = 0.0f;
    private float cooldownTimer = 0.0f;

    void Start()
    {
        Debug.Log("cc");
    }

    void Update()
    {
        MovementInput();
        sprintInput();
        AttackInput();
        BuffInput();
    }

    private void MovementInput()
    {
        if (Keyboard.current == null)
            return;

        Vector3 input = new Vector3();
        if (Keyboard.current.dKey.isPressed)
        {
            input.x += 1;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            input.x -= 1;
        }
        if (Keyboard.current.wKey.isPressed)
        {
            input.y += 1;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            input.y -= 1;
        }

        float speed = walkSpeed;
        if (isSprinting)
            speed = sprintSpeed;
        transform.position += input * (speed * Time.deltaTime);

        if (input.x != 0 || input.y != 0)
        {
            
            lastDirection = new Vector2(input.x, input.y).normalized;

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

    private void AttackInput()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (attackEffect != null)
                attackEffect.Play();

            
            Vector3 origin = transform.position + new Vector3(lastDirection.x, lastDirection.y, 0) * 0.5f;
            Vector3 size = Vector3.one * 1f;
            RaycastHit2D[] hit = Physics2D.BoxCastAll(origin, size, 0f, Vector2.zero, 0.0f);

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

    private void BuffInput()
    {
        if (Keyboard.current == null)
            return;

      
        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;

       
        if (Keyboard.current.eKey.wasPressedThisFrame && !isBuffed && cooldownTimer <= 0)
        {
            isBuffed = true;
            buffTimer = buffDuration;
            damage += buffDamage;
            walkSpeed += buffSpeed;
            sprintSpeed += buffSpeed;
            Debug.Log("Rage activee");
        }

       
        if (isBuffed)
        {
            buffTimer -= Time.deltaTime;
            if (buffTimer <= 0)
            {
                isBuffed = false;
                damage -= buffDamage;
                walkSpeed -= buffSpeed;
                sprintSpeed -= buffSpeed;
                cooldownTimer = buffCooldown;
                Debug.Log("Rage terminee");
            }
        }
    }
}
