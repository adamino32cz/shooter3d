using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Vector3 velocity;
    public float damage = 1f;
    public bool fromPlayer;
    public float life = 3f;

    void Start()
    {
        Align();
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        Align();
        life -= Time.deltaTime;
        if (life <= 0f) Destroy(gameObject);
        if (Mathf.Abs(transform.position.z) > 80f || Mathf.Abs(transform.position.x) > 40f)
            Destroy(gameObject);
    }

    void Align()
    {
        if (velocity.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(velocity.normalized, Vector3.up);
    }

    void OnTriggerEnter(Collider other)
    {
        if (fromPlayer)
        {
            var e = other.GetComponentInParent<EnemyShip>();
            if (e != null)
            {
                e.Hit(damage);
                Destroy(gameObject);
            }
        }
        else
        {
            var p = other.GetComponentInParent<PlayerShip>();
            if (p != null)
            {
                p.Hit();
                Destroy(gameObject);
            }
        }
    }
}
