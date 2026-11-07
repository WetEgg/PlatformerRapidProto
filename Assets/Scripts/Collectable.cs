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
            gameStateHandler.UpdateScore(scoreValue);

            if(isDiamond)
            {
                gameStateHandler.UpdateDiamonds(diamondValue);
            }

            if(isHealing)
            {
                Health health = other.GetComponent<Health>();
                health.Heal(healingValue);
            }

            Destroy(gameObject);
        }
    }
}
