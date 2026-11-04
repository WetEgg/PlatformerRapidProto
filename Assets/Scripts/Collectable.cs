using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] int scoreValue = 100;
    [SerializeField] bool isDiamond = false;
    [SerializeField] int diamondValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameStateHandler gameStateHandler = other.GetComponent<GameStateHandler>();
            gameStateHandler.UpdateScore(scoreValue);

            if(isDiamond)
            {
                gameStateHandler.UpdateDiamonds(diamondValue);
            }
        }
    }
}
