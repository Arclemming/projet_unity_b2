using UnityEngine;

public class Enemi : MonoBehaviour
{
    public float speed = 1.0f;
    public int damage = 1;
    public float attackCooldown = 1.0f;    

    private float attackTimer = 0.0f;
    private playercontrol player = null;
    private Rigidbody2D EnemyRigidbody = null;

    private void Awake()
    {
        EnemyRigidbody = GetComponent<Rigidbody2D>();
        player = FindAnyObjectByType<playercontrol>();
    }

    private void Update()
    {
        if (attackTimer > 0)
            attackTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 playerDirection = (player.transform.position - transform.position).normalized;

        EnemyRigidbody.MovePosition(EnemyRigidbody.position + playerDirection * (speed * Time.fixedDeltaTime));
    }

   
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (player == null)
            return;

        if (collision.gameObject == player.gameObject && attackTimer <= 0)
        {
            Barre_de_vie playerHealth = player.GetComponent<Barre_de_vie>();
            playerHealth.TakeDamage(damage);
            attackTimer = attackCooldown;
        }
    }

   
    private bool isEnraged = false;

    public void Enrage()
    {
        if (isEnraged)
            return;

        isEnraged = true;
        speed = speed * 1.5f;
    }
}