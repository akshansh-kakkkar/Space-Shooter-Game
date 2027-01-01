using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] spaceShipPrefabs;
    public InputAction spawnAction;
    private  float spawnRange = 40; 
    private float spawnPosY = 40;
    public float startDelay = 2;
    public float spawnInterval = 1.5f;

    void Start()
    {
        InvokeRepeating("SpawnRandomEnemy", startDelay, spawnInterval);
        spawnAction.Enable();
    }

    void Update()
    {

    }

    void SpawnRandomEnemy()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRange, spawnRange), 25, spawnPosY);
        int SpaceShipIndex = Random.Range(0,spaceShipPrefabs.Length);
        Instantiate(spaceShipPrefabs[SpaceShipIndex], spawnPos, spaceShipPrefabs[SpaceShipIndex].transform.rotation);

    }
}

