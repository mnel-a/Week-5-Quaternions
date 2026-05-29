using UnityEngine;

public class Turret : MonoBehaviour
{
    public Transform target;
    public float rotateSpeed = 5f;
    public GameObject missilePrefab;
    public Transform firePoint;
    public float fireRate = 1f;
    private float fireTimer;

    void Update()
    {
        if (target == null) return;

        RotateToTarget();

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            Fire();
            fireTimer = 0f;
        }
    }

    void RotateToTarget()
    {
        Vector3 direction = target.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
    }

    void Fire()
    {
        GameObject missile = Instantiate( missilePrefab, firePoint.position, firePoint.rotation);

        Bullet missileScript = missile.GetComponent<Bullet>();

        missileScript.target = target;
    }

}
