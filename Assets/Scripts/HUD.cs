using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Image heartContainer1;
    [SerializeField] private Image heartContainer2;
    [SerializeField] private Image heartContainer3;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int scoreTextLength = 5;

    [SerializeField] private TextMeshProUGUI diamondsText;

    public void UpdateScoreHUD(int score)
    {
        string newScoreText = score.ToString();

        int zeroPrefixLength = newScoreText.Length;
        int numOfZeroes = scoreTextLength - zeroPrefixLength;

        for(int i = 0; i < numOfZeroes; i++)
        {
            newScoreText = "0" + newScoreText;
        }

        newScoreText = "Score: " + newScoreText;

        scoreText.text = newScoreText;
    }

    public void UpdateHealthHUD(int health)
    {
        switch(health)
        {
            case 0:
            {
                heartContainer1.enabled = false;
                heartContainer2.enabled = false;
                heartContainer3.enabled = false;

                break;
            }
            case 1:
            {
                heartContainer1.enabled = true;
                heartContainer2.enabled = false;
                heartContainer3.enabled = false;

                break;
            }
            case 2:
            {
                heartContainer1.enabled = true;
                heartContainer2.enabled = true;
                heartContainer3.enabled = false;

                break;
            }
            case 3:
            {
                heartContainer1.enabled = true;
                heartContainer2.enabled = true;
                heartContainer3.enabled = true;

                break;
            }
        }
    }

    public void UpdateDiamondsHUD(int diamonds)
    {
        diamondsText.text = ": " + diamonds;
    }

    public string GetHUDScoreText()
    {
        return scoreText.text;
    }

    public string GetHUDDiamondsText()
    {
        return diamondsText.text;
    }
}