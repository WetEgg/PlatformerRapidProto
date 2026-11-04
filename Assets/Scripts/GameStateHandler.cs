using System;
using System.Collections.Generic;
using Unity.Android.Gradle;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameStateHandler : MonoBehaviour
{
    private int score, diamonds = 0;

    [SerializeField] private SpawnPoint spawnPoint;

    public List<GameObject> levelCheckpoints = new List<GameObject>();

    void Start()
    {
        spawnAtSpawnPoint();
    }

    public void UpdateScore(int scoreChange) //Can pass positive or negative value to add or remove score
    {
        score += scoreChange;
    }

    public void UpdateDiamonds(int diamondsChange)
    {
        diamonds += diamondsChange;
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

    private void OnRespawn()
    {
        spawnAtSpawnPoint();
        print("respawning");
    }
}
