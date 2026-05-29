using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    private Vector2 input;

    void Update()
    {
        GetInput();
        Move();
    }

    void GetInput()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        input.Normalize();
    }

    void Move()
    {
        transform.position += (Vector3)(input * speed * Time.deltaTime);
    }
}
