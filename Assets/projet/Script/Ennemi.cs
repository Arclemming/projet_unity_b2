using UnityEngine;

public class Ennemi : MonoBehaviour
{
    public float speed = 1.0f;
    public int damage = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    private playercontrol player = null;
    private Rigidbody2D EnemyRigidbody = null;


    private void Awake()
    {
        EnemyRigidbody = GetComponent<Rigidbody2D>();
        player = FindAnyObjectByType<playercontrol>();
    }

    private void FixedUpdate()
    {
        Vector2 playerDirection = (player.transform.position - transform.position).normalized;

        EnemyRigidbody.MovePosition(EnemyRigidbody.position + playerDirection * (speed * Time.fixedDeltaTime));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        {
            if (collision.gameObject == player.gameObject)
            {
                Barre_de_vie playerHealth = player.GetComponent<Barre_de_vie>();
                playerHealth.TakeDamage(damage);
                Destroy(gameObject);

            }
        }
    }
}
