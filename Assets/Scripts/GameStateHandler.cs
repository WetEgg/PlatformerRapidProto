using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateHandler : MonoBehaviour
{
    private int score, diamonds = 0;

    [SerializeField] private SpawnPoint spawnPoint;

    void Start()
    {
        spawnAtSpawnPoint();
    }

    public void UpdateScore(int scoreChange) //Can pass positive or negative value to add or remove score
    {
        score += scoreChange;

        HUD hud = gameObject.GetComponent<HUD>();
        hud.UpdateScoreHUD(score);
    }

    public void UpdateDiamonds(int diamondsChange)
    {
        diamonds += diamondsChange;

        HUD hud = gameObject.GetComponent<HUD>();
        hud.UpdateDiamondsHUD(diamonds);
    }

    public void spawnAtSpawnPoint()
    {
        transform.position = spawnPoint.transform.position;
    }

    public int getSpawnPointNumber()
    {
        return spawnPoint.spawnPointNumber;
    }

    public void setSpawnPoint(SpawnPoint newSpawnPoint)
    {
        spawnPoint = newSpawnPoint;
    }

    public void EndLevel()
    {
        SceneManager.LoadScene("Level 2");
    }

    public void RestartLevel()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private void OnRespawn()
    {
        spawnAtSpawnPoint();
        print("respawning");
    }
}
