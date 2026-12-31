using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    private float topBound = 12;
    private float lowerBound = -40;
    void Start()
    {
        
    }
    void Update()
    {
     if(transform.position.y > topBound)
        {
            Destroy(gameObject);
        }   
    else if(transform.position.y < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}
