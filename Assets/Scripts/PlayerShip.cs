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
    public Transform[] guns;
    public Transform visual;
    public GameObject bulletPrefab;
    public GameObject shieldFx;

    float _cd;
    Renderer[] _renderers;

    void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>();
        if (!visual)
        {
            var t = transform.Find("Model");
            if (t) visual = t;
        }
    }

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
        // Root stays unpitched so the muzzle stays on the flight line.
        transform.SetPositionAndRotation(p, Quaternion.identity);

        var vis = visual ? visual : transform;
        if (vis != transform)
        {
            var want = move.sqrMagnitude > 0.01f
                ? Quaternion.Euler(z * 8f, 0f, -x * 18f)
                : Quaternion.identity;
            vis.localRotation = Quaternion.Slerp(vis.localRotation, want, Time.deltaTime * 8f);
        }

        if (invuln > 0f)
        {
            invuln -= Time.deltaTime;
            bool on = Mathf.FloorToInt(invuln * 12f) % 2 == 0;
            foreach (var r in _renderers)
                if (r && r.gameObject.name != "Shield") r.enabled = on || invuln <= 0f;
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

        Vector3 fwd = Vector3.forward;
        int n = Mathf.Clamp(spread, 1, 3);
        Vector3[] origins = GunOrigins(n, fwd);

        for (int i = 0; i < origins.Length; i++)
        {
            var pos = origins[i];
            var go = Instantiate(bulletPrefab, pos, Quaternion.LookRotation(fwd, Vector3.up));
            var pr = go.GetComponent<Projectile>();
            pr.velocity = fwd * 36f;
            pr.fromPlayer = true;
            pr.damage = 1f;
            if (Fx.I) Fx.I.MuzzleFlash(pos, fwd, new Color(0.45f, 0.95f, 1.4f));
        }
    }

    Vector3[] GunOrigins(int n, Vector3 fwd)
    {
        if (n >= 2 && guns != null && guns.Length >= 2 && guns[0] && guns[1])
        {
            if (n == 2) return new[] { guns[0].position, guns[1].position };
            var mid = muzzle ? muzzle.position : (guns[0].position + guns[1].position) * 0.5f;
            return new[] { guns[0].position, mid, guns[1].position };
        }

        Vector3 origin = muzzle ? muzzle.position : transform.position + fwd * 1.4f;
        if (n <= 1) return new[] { origin };
        float spacing = 0.42f;
        float start = -((n - 1) * spacing) / 2f;
        var arr = new Vector3[n];
        for (int i = 0; i < n; i++)
            arr[i] = origin + Vector3.right * (start + i * spacing);
        return arr;
    }

    public void Hit()
    {
        if (invuln > 0f) return;
        if (Fx.I) Fx.I.HitFlash(_renderers);
        if (shield > 0)
        {
            shield--;
            invuln = 1.1f;
            if (shieldFx) shieldFx.SetActive(false);
            return;
        }
        lives--;
        invuln = 1.6f;
        if (Fx.I) Fx.I.Explosion(transform.position, new Color(0.4f, 0.8f, 1.2f), 10);
        GameManager.I.OnPlayerHit();
    }
}
