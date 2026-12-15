using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateHandler : MonoBehaviour
{
    private int score, diamonds = 0;

    [SerializeField] private SpawnPoint spawnPoint;

    [SerializeField] private GameObject levelEndHUDPrefab;

    [SerializeField] public Canvas hudCanvas;

    void Start()
    {
        HUD hud = gameObject.GetComponent<HUD>();
        SpawnAtSpawnPoint();
    }

    public void UpdateScore(int scoreChange) //Can pass positive or negative value to add or remove score
    {
        score += scoreChange;
        score = (int) Mathf.Clamp(score, 0, Mathf.Infinity);

        HUD hud = gameObject.GetComponent<HUD>();
        hud.UpdateScoreHUD(score);
    }

    public void UpdateDiamonds(int diamondsChange)
    {
        diamonds += diamondsChange;

        HUD hud = gameObject.GetComponent<HUD>();
        hud.UpdateDiamondsHUD(diamonds);
    }

    public void SpawnAtSpawnPoint()
    {
        transform.position = spawnPoint.transform.position;
    }

    public int GetSpawnPointNumber()
    {
        return spawnPoint.spawnPointNumber;
    }

    public void SetSpawnPoint(SpawnPoint newSpawnPoint)
    {
        spawnPoint = newSpawnPoint;
    }

    public void EndLevel()
    {
        GameObject player = GameObject.Find("Player");
        GameObject levelEndHUD = Instantiate(levelEndHUDPrefab, player.transform.position, Quaternion.identity);
        levelEndHUD.transform.parent = player.transform;
    }

    public void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void RestartLevel()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private void OnRespawn()
    {
        SpawnAtSpawnPoint();
        Health health = gameObject.GetComponent<Health>();
        health.TakeDamage(1);
    }
}
