using UnityEngine;

public class Bullet : MonoBehaviour
{ public Transform target;

    [Header("Movement")]
    public float speed = 10f;
    public float rotateSpeed = 5f;

    [Header("Lifetime")]
    public float lifeTime = 5f;

    [Header("Destroy Distance")]
    public float hitDistance = 1f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        HomeToTarget();

        CheckHit();
    }

    void HomeToTarget()
    {
        Vector2 direction = (target.position - transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

        transform.position += transform.right * speed * Time.deltaTime;
    }

    void CheckHit()
    {
        float distance =
            Vector2.Distance(transform.position, target.position);

        if (distance <= hitDistance)
        {
            Destroy(gameObject);

        }
    }

}
