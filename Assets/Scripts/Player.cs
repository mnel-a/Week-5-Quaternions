using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 6f;
    private Vector2 input;

    public Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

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

        if (input.x > 0)
        {
            animator.Play("Right");
        }
        else if (input.x < 0)
        {
            animator.Play("Left");
        }
        else if (input.y > 0)
        {
            animator.Play("Up");
        }
        else if (input.y < 0)
        {
            animator.Play("Down");
        }
    }

    void Move()
    {
        transform.position += (Vector3)(input * speed * Time.deltaTime);

        
    }
}
