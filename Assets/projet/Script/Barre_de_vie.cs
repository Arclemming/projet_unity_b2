using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Barre_de_vie : MonoBehaviour
{
    public int maxhealth = 10;
    public bool isPlayer = false;
    public bool isInvincible = false;
                       
    public ParticleSystem deathEffect = null;     
    public Image healthBar = null;                 

    private UI_Manager uiManager = null;
    private int Health = 0;

    private void Awake()
    {
        uiManager = FindAnyObjectByType<UI_Manager>();
        Health = maxhealth;
    }

    public void TakeDamage(int amount)
    {
        if (isInvincible)
            return;

        Health -= amount;

        float healthRatio = (float)Health / maxhealth;

      
        if (isPlayer && uiManager != null)
            uiManager.SetPlayerHealth(healthRatio);

      
        if (healthBar != null)
            healthBar.fillAmount = healthRatio;

      
        if (!isPlayer && healthRatio <= 0.5f)
        {
            Enemi enemy = GetComponent<Enemi>();
            if (enemy != null)
                enemy.Enrage();
        }

        if (Health <= 0)
        {
            if (isPlayer)
            {
               
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else
            {
                if (deathEffect != null)
                {
                    ParticleSystem effect = Instantiate(deathEffect, transform.position, Quaternion.identity);
                    effect.Play();
                    Destroy(effect.gameObject, 2f);
                }

                Destroy(gameObject);
            }
        }
    }
}
