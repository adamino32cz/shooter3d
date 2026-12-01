using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    public enum Kind { Grunt, Zig, Tank, Shooter, Dive, Meteor, Ufo, Strafe, Swarm }

    public Kind kind;
    public float hp = 1f;
    public float maxHp = 1f;
    public float speed = 6f;
    public int score = 10;
    public int coins = 1;
    public float shootEvery;
    public GameObject bulletPrefab;
    public bool meteor;
    public Transform muzzle;
    public Transform visual;

    float _originX;
    float _phase;
    float _age;
    float _shootT;
    int _dir = 1;
    bool _diving;
    Renderer[] _renderers;

    void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>();
        if (!visual)
        {
            var t = transform.Find("Model");
            if (t) visual = t;
        }
        if (!muzzle)
        {
            var t = transform.Find("Muzzle");
            if (t) muzzle = t;
        }
    }

    public void Init(Kind k, float hpMul, float spMul)
    {
        kind = k;
        _originX = transform.position.x;
        _phase = Random.Range(0f, Mathf.PI * 2f);
        _dir = transform.position.x >= 0f ? -1 : 1;
        if (k != Kind.Strafe) _dir = Random.value < 0.5f ? -1 : 1;
        meteor = false;
        switch (k)
        {
            case Kind.Grunt:   hp = 1; speed = 6f;  score = 10; coins = 1; shootEvery = 0; break;
            case Kind.Zig:     hp = 1; speed = 6.5f; score = 15; coins = 1; shootEvery = 0; break;
            case Kind.Tank:    hp = 3; speed = 4f;  score = 30; coins = 2; shootEvery = 1.8f; break;
            case Kind.Shooter: hp = 2; speed = 5f;  score = 25; coins = 2; shootEvery = 1.35f; break;
            case Kind.Dive:    hp = 1; speed = 9f;  score = 20; coins = 1; shootEvery = 0; break;
            case Kind.Meteor:  hp = 3; speed = 5.5f; score = 16; coins = 2; meteor = true; break;
            case Kind.Ufo:     hp = 12; speed = 7f; score = 150; coins = 8; shootEvery = 0.7f; break;
            case Kind.Strafe:  hp = 2; speed = 8.5f; score = 22; coins = 2; shootEvery = 1.1f; break;
            case Kind.Swarm:   hp = 1; speed = 8f;  score = 8;  coins = 1; shootEvery = 0; meteor = true; break;
        }
        hp = Mathf.Max(1f, Mathf.Round(hp * hpMul));
        maxHp = hp;
        speed *= spMul;
        _shootT = shootEvery > 0 ? Random.Range(0.3f, 1f) : 0f;
    }

    void Update()
    {
        if (GameManager.I == null || GameManager.I.state != GameManager.State.Play) return;
        _age += Time.deltaTime;
        var p = transform.position;
        if (kind == Kind.Ufo)
        {
            if (p.z > 18f) p.z -= Mathf.Min(speed, 6f) * Time.deltaTime;
            else
            {
                p.x += _dir * speed * Time.deltaTime;
                if (p.x < -10f || p.x > 10f) _dir *= -1;
            }
        }
        else if (kind == Kind.Strafe)
        {
            p.x += _dir * speed * Time.deltaTime;
            p.z -= speed * 0.28f * Time.deltaTime;
            if (p.x < -13f || p.x > 13f) _dir *= -1;
        }
        else if (meteor)
        {
            p.z -= speed * Time.deltaTime;
            p.x += Mathf.Sin(_phase + _age) * (kind == Kind.Swarm ? 2.4f : 1.4f) * Time.deltaTime;
            transform.Rotate(20f * Time.deltaTime, 40f * Time.deltaTime, 10f * Time.deltaTime);
        }
        else if (kind == Kind.Zig)
        {
            p.z -= speed * Time.deltaTime;
            p.x = _originX + Mathf.Sin(_phase + _age * 2.2f) * 3.5f;
        }
        else if (kind == Kind.Dive)
        {
            var player = GameManager.I.player;
            if (!_diving && p.z < 22f) _diving = true;
            if (_diving && player)
            {
                var dir = (player.transform.position - p);
                dir.y = 0;
                if (dir.sqrMagnitude > 0.01f) dir.Normalize();
                p += dir * speed * Time.deltaTime;
            }
            else p.z -= speed * 0.5f * Time.deltaTime;
        }
        else
        {
            p.z -= speed * Time.deltaTime;
        }
        transform.position = p;
        if (!meteor)
        {
            Vector3 face = kind == Kind.Ufo ? new Vector3(_dir, 0f, 0f) : Vector3.back;
            if (kind == Kind.Strafe) face = new Vector3(_dir, 0f, -0.4f);
            if (kind == Kind.Dive && GameManager.I && GameManager.I.player)
            {
                face = GameManager.I.player.transform.position - p;
                face.y = 0f;
            }
            if (face.sqrMagnitude > 0.0001f)
            {
                var want = Quaternion.LookRotation(face.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, want, 1f - Mathf.Exp(-8f * Time.deltaTime));
            }
        }

        if (shootEvery > 0f && p.z < 28f && p.z > -4f)
        {
            _shootT -= Time.deltaTime;
            if (_shootT <= 0f)
            {
                _shootT = shootEvery * Random.Range(0.8f, 1.2f);
                Shoot();
            }
        }

        if (p.z < -10f || Mathf.Abs(p.x) > 22f)
        {
            if (GameManager.I) GameManager.I._pending = Mathf.Max(0, GameManager.I._pending - 1);
            Destroy(gameObject);
        }
    }

    void Shoot()
    {
        if (!bulletPrefab || GameManager.I.player == null) return;
        var origin = muzzle ? muzzle.position : transform.position + transform.forward * 0.8f;
        var dir = (GameManager.I.player.transform.position - origin);
        dir.y = 0;
        if (dir.sqrMagnitude < 0.01f) dir = Vector3.back;
        dir.Normalize();
        int shots = kind == Kind.Ufo ? 3 : 1;
        for (int i = 0; i < shots; i++)
        {
            var d = dir;
            if (shots == 3) d = Quaternion.Euler(0f, (i - 1) * 12f, 0f) * dir;
            var go = Instantiate(bulletPrefab, origin, Quaternion.LookRotation(d, Vector3.up));
            var pr = go.GetComponent<Projectile>();
            pr.velocity = d * (kind == Kind.Ufo ? 16f : 14f);
            pr.fromPlayer = false;
            if (Fx.I) Fx.I.MuzzleFlash(origin, d, new Color(1.3f, 0.35f, 0.2f), 0.16f, 0.06f);
        }
    }

    public void Hit(float dmg)
    {
        hp -= dmg;
        if (Fx.I) Fx.I.HitFlash(_renderers);
        if (hp <= 0f)
        {
            if (Fx.I) Fx.I.Explosion(transform.position, meteor ? new Color(1f, 0.7f, 0.3f) : new Color(1f, 0.45f, 0.2f), meteor ? 16 : 12);
            GameManager.I.OnEnemyKilled(this);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var p = other.GetComponentInParent<PlayerShip>();
        if (p != null)
        {
            p.Hit();
            if (kind != Kind.Ufo)
            {
                if (Fx.I) Fx.I.Explosion(transform.position, new Color(1f, 0.45f, 0.2f), 12);
                GameManager.I.OnEnemyKilled(this);
                Destroy(gameObject);
            }
            else
            {
                hp -= 2f;
                if (hp <= 0f)
                {
                    if (Fx.I) Fx.I.Explosion(transform.position, new Color(1f, 0.45f, 0.2f), 18);
                    GameManager.I.OnEnemyKilled(this);
                    Destroy(gameObject);
                }
            }
        }
    }
}
