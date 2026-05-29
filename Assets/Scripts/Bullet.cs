using UnityEngine;

public class Bullet : MonoBehaviour
{ 
    public Transform target;
    public float speed = 10f;
    public float rotateSpeed = 5f;
    public float lifeTime = 3f;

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
        float distance = Vector2.Distance(transform.position, target.position);

        if (distance <= hitDistance)
    {
        UI winloseUI =
            FindAnyObjectByType<UI>();

        if (winloseUI != null)
        {
            winloseUI.LoseGame();
        }

        Destroy(gameObject);
    }
    }

}
