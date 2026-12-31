using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 40f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed);
    }
}
