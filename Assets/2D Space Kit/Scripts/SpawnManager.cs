using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] spaceShipPrefabs;
    public InputAction spawnAction;

    public int SpaceShipIndex;

    void Start()
    {
        spawnAction.Enable();
        
    }

    void Update()
    {
        if (spawnAction.triggered)
        {
            Instantiate(spaceShipPrefabs[SpaceShipIndex], new Vector3(0,0,0), spaceShipPrefabs[SpaceShipIndex].transform.rotation);
        }
    }
}
