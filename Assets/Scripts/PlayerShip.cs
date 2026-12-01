using UnityEngine;

public class PlayerShip : MonoBehaviour
{
    public float speed = 16f;
    public float fireDelay = 0.28f;
    public int spread = 1;
    public int rateLvl = 0;
    public int shield;
    public int lives = 3;
    public int maxLives = 5;
    public float invuln;
    public Transform muzzle;
    public GameObject bulletPrefab;
    public GameObject shieldFx;

    float _cd;
    Renderer[] _renderers;

    void Awake() { _renderers = GetComponentsInChildren<Renderer>(); }

    public float CurrentDelay => fireDelay * Mathf.Pow(0.78f, rateLvl);

    void Update()
    {
        if (GameManager.I == null || GameManager.I.state != GameManager.State.Play) return;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        var move = new Vector3(x, 0f, z);
        if (move.sqrMagnitude > 1f) move.Normalize();
        transform.position += move * speed * Time.deltaTime;
        var p = transform.position;
        p.x = Mathf.Clamp(p.x, -11f, 11f);
        p.y = 0f;
        p.z = Mathf.Clamp(p.z, -2f, 16f);
        transform.position = p;

        if (move.sqrMagnitude > 0.01f)
        {
            var tilt = Quaternion.Euler(0f, 0f, -x * 18f);
            transform.rotation = Quaternion.Slerp(transform.rotation, tilt, Time.deltaTime * 8f);
        }
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, Time.deltaTime * 6f);

        if (invuln > 0f)
        {
            invuln -= Time.deltaTime;
            bool on = Mathf.FloorToInt(invuln * 12f) % 2 == 0;
            foreach (var r in _renderers) if (r) r.enabled = on || invuln <= 0f;
        }

        if (shieldFx) shieldFx.SetActive(shield > 0);

        _cd -= Time.deltaTime;
        if ((Input.GetKey(KeyCode.Space) || Input.GetButton("Fire1")) && _cd <= 0f)
            Shoot();
    }

    public void Shoot()
    {
        if (_cd > 0f) return;
        _cd = CurrentDelay;
        if (!bulletPrefab) return;
        int n = Mathf.Clamp(spread, 1, 3);
        float spacing = 0.55f;
        float start = -((n - 1) * spacing) / 2f;
        Vector3 origin = muzzle ? muzzle.position : transform.position + Vector3.forward * 1.2f;
        for (int i = 0; i < n; i++)
        {
            var pos = origin + Vector3.right * (start + i * spacing);
            var go = Instantiate(bulletPrefab, pos, Quaternion.identity);
            var pr = go.GetComponent<Projectile>();
            pr.velocity = Vector3.forward * 36f;
            pr.fromPlayer = true;
            pr.damage = 1f;
        }
    }

    public void Hit()
    {
        if (invuln > 0f) return;
        if (shield > 0)
        {
            shield--;
            invuln = 1.1f;
            if (shieldFx) shieldFx.SetActive(false);
            return;
        }
        lives--;
        invuln = 1.6f;
        GameManager.I.OnPlayerHit();
    }
}
