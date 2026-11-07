using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int maxHealth = 1;

    private void Start()
    {
        health = maxHealth;

        HUD hud = gameObject.GetComponent<HUD>();
        hud.UpdateHealthHUD(health);
    }

    public void Heal(int healthToHeal) //Can be used to heal or damage
    {
        health += healthToHeal;
        health = Mathf.Clamp(health, 0, maxHealth);

        HUD hud = gameObject.GetComponent<HUD>();
        hud.UpdateHealthHUD(health);
    }

    public int GetHealth()
    {
        return health;
    }
}
