using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Barre_de_vie : MonoBehaviour
{
    public ParticleSystem attackEffect = null;
    private Vector2 movementInput = Vector2.zero;
    public int damage = 1;
    public int maxhealth = 10;
    public bool isPlayer = false;

    public bool isInvincible = false;
    public AudioClip hitSound = null;

    private UI_Manager uiManager = null;
    private int Health = 0;
    private AudioSource audioSource = null;
    public Barre_de_vie playerHealth = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      Debug.Log("Barre_de_vie");
    }

    // Update is called once per frame
    void Update()
    {
        
       
    }



    private void Awake()
    {
        uiManager = FindAnyObjectByType<UI_Manager>();
        Health = maxhealth;

        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(int amount)
    {
        if (isInvincible)
            return;

        maxhealth -= amount;

        if (isPlayer)
        {
            float healthRatio = (float)maxhealth / Health;
            uiManager.SetPlayerHealth(healthRatio);

            audioSource.PlayOneShot(hitSound);
        }

        if (maxhealth <= 0)
        {
            if (isPlayer)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            else
                Destroy(gameObject);
        }
    }



   

    





   
  
}
