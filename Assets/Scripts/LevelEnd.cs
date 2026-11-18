using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreDisplayTXT;
    [SerializeField] private TextMeshProUGUI diamondsDisplayTXT;

    private GameObject player;

    private void Start()
    {
        player = GameObject.Find("Player");
        HUD playerHUD = player.GetComponent<HUD>();

        scoreDisplayTXT.text = playerHUD.GetHUDScoreText();
        diamondsDisplayTXT.text = "Diamonds: " + playerHUD.GetHUDDiamondsText();
    }

    public void StartNextLevel()
    {
        player.GetComponent<GameStateHandler>().LoadNextLevel();
    }
}
