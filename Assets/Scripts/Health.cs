using NUnit.Framework.Internal;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Health : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int maxHealth = 3;
    
    private bool isInvulnerable = false;

    [SerializeField] private float invulnerabilityTime = 1;
    private float invulnerabilityTimeCurrent = 0;

    private bool invulnerabilityFlashing = false;
    [SerializeField] private float invulnerabilityFlashingInterval = 0.1f;
    private float invulnerabilityFlashingNextUpdate;

    [SerializeField] SpriteRenderer[] spriteRenderers;

    private void Start()
    {
        health = maxHealth;

        if(gameObject.CompareTag("Player"))
        {
            HUD hud = gameObject.GetComponent<HUD>();
            hud.UpdateHealthHUD(health);
        }
    }

    private void Update()
    {
        if (isInvulnerable)
        {
            invulnerabilityTimeCurrent -= Time.deltaTime;

            if(invulnerabilityTimeCurrent <= invulnerabilityFlashingNextUpdate)
            {
                invulnerabilityFlashingNextUpdate -= invulnerabilityFlashingInterval;

                foreach (SpriteRenderer spriteRenderer in spriteRenderers)
                {
                    Color color = spriteRenderer.color;
                    color.a = invulnerabilityFlashing ? 1 : 0;

                    spriteRenderer.enabled = invulnerabilityFlashing;
                    spriteRenderer.color = color;
                }

                invulnerabilityFlashing = invulnerabilityFlashing ? false : true;
            }

            if(invulnerabilityTimeCurrent <= 0)
            {
                isInvulnerable = false;
                invulnerabilityFlashing = false;

                foreach (SpriteRenderer spriteRenderer in spriteRenderers)
                {
                    Color color = spriteRenderer.color;
                    color.a = 1;

                    spriteRenderer.enabled = true;
                    spriteRenderer.color = color;
                }
            }
        }
    }

    public void Heal(int healthToHeal)
    {
        if(healthToHeal <= 0)
        {
            print("health cannot be negative or zero!");
            return;
        }    

        health += healthToHeal;
        health = Mathf.Clamp(health, 0, maxHealth);

        if(gameObject.CompareTag("Player"))
        {
            HUD hud = gameObject.GetComponent<HUD>();
            hud.UpdateHealthHUD(health);
        }
    }

    public int GetHealth()
    {
        return health;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if(GetInvulnerable())
        {
            return;
        }

        if(damage < 0)
        {
            print("damage cannot be negative or zero!");
            return;
        }

        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        if(gameObject.CompareTag("Player"))
        {
            HUD hud = gameObject.GetComponent<HUD>();
            
            if (health == 0)
            {
                health = maxHealth;
                GameStateHandler gameStateHandler = gameObject.GetComponent<GameStateHandler>();

                gameStateHandler.UpdateScore(-1000);
                gameStateHandler.SpawnAtSpawnPoint();
                hud.UpdateHealthHUD(health);
            }
            else
            {
                hud.UpdateHealthHUD(health);
            }
        }
        else
        {
            if(health == 0)
            {
                Destroy(gameObject);
            }
        }

        isInvulnerable = true;
        invulnerabilityTimeCurrent = invulnerabilityTime;
        invulnerabilityFlashingNextUpdate = invulnerabilityTimeCurrent - invulnerabilityFlashingInterval;
    }

    public bool GetInvulnerable()
    {
        return isInvulnerable;
    }
}
