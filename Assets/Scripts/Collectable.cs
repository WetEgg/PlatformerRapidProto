using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] int scoreValue = 100;
    [SerializeField] bool isDiamond = false;
    [SerializeField] int diamondValue = 1;
    [SerializeField] bool isHealing = false;
    [SerializeField] int healingValue = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            GameStateHandler gameStateHandler = other.GetComponent<GameStateHandler>();
            bool shouldCollect = false;

            if(isDiamond)
            {
                gameStateHandler.UpdateDiamonds(diamondValue);
                shouldCollect = true;
            }

            if(isHealing)
            {
                Health health = other.GetComponent<Health>();

                if (health.GetHealth() < health.GetMaxHealth())
                {
                    shouldCollect = true;
                    health.Heal(healingValue);
                }
            }

            if(shouldCollect)
            {
                gameStateHandler.UpdateScore(scoreValue);

                Destroy(gameObject);
            }
        }
    }
}
