using UnityEngine;

public class MoveEnemy : MonoBehaviour
{
    public float speed = 40f;
    void Start()
    {
        
    }

    void Update()
    {
        transform.Translate(Vector2.up * Time.deltaTime * speed);
    }
}
