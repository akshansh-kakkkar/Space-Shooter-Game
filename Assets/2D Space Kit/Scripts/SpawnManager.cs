using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] spaceShipPrefabs;
    public InputAction spawnAction;
    private  float spawnRange = 40; 
    private float spawnPosY = 40;
    void Start()
    {
        spawnAction.Enable();
        
    }

    void Update()
    {
        if (spawnAction.triggered)
        {
            Vector3 spawnPos = new Vector3(Random.Range(-spawnRange, spawnRange), 20, spawnPosY);
            int SpaceShipIndex = Random.Range(0,spaceShipPrefabs.Length);
            Instantiate(spaceShipPrefabs[SpaceShipIndex], spawnPos, spaceShipPrefabs[SpaceShipIndex].transform.rotation);
        }
    }
}
