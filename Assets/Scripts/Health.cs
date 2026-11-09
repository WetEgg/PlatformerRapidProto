using NUnit.Framework.Internal;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int maxHealth = 3;
    
    [SerializeField] private float invulnerabilityTime = 1;
    private float invulnerabilityTimeCurrent = 0;

    private bool isInvulnerable = false;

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
        if (invulnerabilityTimeCurrent > 0)
        {
            invulnerabilityTimeCurrent -= Time.deltaTime;
        }
        else
        {
            if(isInvulnerable)
            {
                isInvulnerable = false;
            }
        }
    }

    public void Heal(int healthToHeal)
    {
        if(healthToHeal > 0)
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

    public void TakeDamage(int damage)
    {
        if(isInvulnerable)
        {
            print("iframes");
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
            hud.UpdateHealthHUD(health);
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
    }

    public bool GetInvulnerable()
    {
        return isInvulnerable;
    }
}
