using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour

{
    public InputAction MoveAction;
    public Vector2 MoveInput;
    public float Speed = 10f;
    public float xRange = 30f;
    public GameObject projectilePrefab;
    public InputAction fireAction;
    void Start()
    {
        MoveAction.Enable();
        fireAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }

        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        MoveInput = MoveAction.ReadValue<Vector2>();
        transform.Translate(Vector2.right * MoveInput.x * Time.deltaTime * Speed);

        if (fireAction.triggered)
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}
