using UnityEngine;

public class Fx : MonoBehaviour
{
    public static Fx I { get; private set; }
    public Material burstMat;
    public Material flashMat;

    void Awake() { I = this; }
    void OnDestroy() { if (I == this) I = null; }

    public void Explosion(Vector3 pos, Color color, int bits = 14)
    {
        var go = new GameObject("Explosion");
        go.transform.position = pos;
        var burst = go.AddComponent<BurstBits>();
        burst.Setup(color, bits, burstMat);
        // shockwave flash
        MuzzleFlash(pos, Vector3.up, color, 0.55f, 0.28f);
    }

    public void MuzzleFlash(Vector3 pos, Vector3 fwd, Color color, float scale = 0.22f, float life = 0.07f)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "MuzzleFlash";
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.position = pos + fwd.normalized * 0.05f;
        go.transform.localScale = Vector3.one * scale;
        var r = go.GetComponent<Renderer>();
        if (flashMat)
        {
            var m = new Material(flashMat);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 2.2f);
            }
            r.sharedMaterial = m;
        }
        var fade = go.AddComponent<FlashFade>();
        fade.life = life;
        fade.grow = 1.8f;
        var lightGo = new GameObject("flashLight");
        lightGo.transform.SetParent(go.transform, false);
        var l = lightGo.AddComponent<Light>();
        l.type = LightType.Point;
        l.range = 4.5f;
        l.intensity = 2.4f;
        l.color = color;
    }

    public void HitFlash(Renderer[] rends)
    {
        if (rends == null) return;
        var go = new GameObject("HitFlashHook");
        var h = go.AddComponent<HitFlashDriver>();
        h.Run(rends, 0.12f);
    }
}

public class BurstBits : MonoBehaviour
{
    struct Bit
    {
        public Transform t;
        public Vector3 vel;
        public float life;
        public float max;
        public Vector3 scale;
    }

    Bit[] _bits;
    float _t;

    public void Setup(Color color, int count, Material mat)
    {
        _bits = new Bit[count];
        for (int i = 0; i < count; i++)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(c.GetComponent<Collider>());
            c.transform.SetParent(transform, false);
            c.transform.localPosition = Random.insideUnitSphere * 0.15f;
            c.transform.localRotation = Random.rotation;
            float s = Random.Range(0.07f, 0.18f);
            c.transform.localScale = Vector3.one * s;
            var r = c.GetComponent<Renderer>();
            if (mat)
            {
                var m = new Material(mat);
                var col = Color.Lerp(color, Color.white, Random.Range(0f, 0.45f));
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                if (m.HasProperty("_Color")) m.SetColor("_Color", col);
                if (m.HasProperty("_EmissionColor"))
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", col * 1.6f);
                }
                r.material = m;
            }
            var dir = Random.onUnitSphere;
            dir.y = Mathf.Abs(dir.y) * 0.5f;
            _bits[i] = new Bit
            {
                t = c.transform,
                vel = dir * Random.Range(6f, 14f),
                life = Random.Range(0.28f, 0.5f),
                max = 0.5f,
                scale = c.transform.localScale
            };
        }
    }

    void Update()
    {
        _t += Time.deltaTime;
        bool any = false;
        for (int i = 0; i < _bits.Length; i++)
        {
            var b = _bits[i];
            if (!b.t) continue;
            b.life -= Time.deltaTime;
            if (b.life <= 0f)
            {
                Destroy(b.t.gameObject);
                continue;
            }
            any = true;
            b.t.position += b.vel * Time.deltaTime;
            b.vel *= 1f - 2.5f * Time.deltaTime;
            b.t.Rotate(b.vel * (40f * Time.deltaTime), Space.World);
            float k = Mathf.Clamp01(b.life / 0.25f);
            b.t.localScale = b.scale * k;
            _bits[i] = b;
        }
        if (!any || _t > 1.2f) Destroy(gameObject);
    }
}

public class FlashFade : MonoBehaviour
{
    public float life = 0.08f;
    public float grow = 1.6f;
    Vector3 _s;
    float _max;

    void Awake()
    {
        _s = transform.localScale;
        _max = life;
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }
        float u = 1f - life / _max;
        transform.localScale = _s * Mathf.Lerp(1f, grow, u);
    }
}

public class HitFlashDriver : MonoBehaviour
{
    Renderer[] _rends;
    Color[] _base;
    Color[] _emis;
    bool[] _hadEmis;
    float _t;
    const float Dur = 0.12f;

    public void Run(Renderer[] rends, float _)
    {
        _rends = rends;
        _base = new Color[rends.Length];
        _emis = new Color[rends.Length];
        _hadEmis = new bool[rends.Length];
        for (int i = 0; i < rends.Length; i++)
        {
            var r = rends[i];
            if (!r) continue;
            var m = r.material;
            _base[i] = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : (m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white);
            _hadEmis[i] = m.IsKeywordEnabled("_EMISSION") && m.HasProperty("_EmissionColor");
            _emis[i] = _hadEmis[i] ? m.GetColor("_EmissionColor") : Color.black;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", Color.white * 2f);
            }
        }
        _t = Dur;
    }

    void Update()
    {
        _t -= Time.deltaTime;
        if (_t > 0f) return;
        for (int i = 0; i < _rends.Length; i++)
        {
            var r = _rends[i];
            if (!r) continue;
            var m = r.material;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", _base[i]);
            if (m.HasProperty("_Color")) m.SetColor("_Color", _base[i]);
            if (m.HasProperty("_EmissionColor"))
            {
                if (_hadEmis[i]) m.SetColor("_EmissionColor", _emis[i]);
                else
                {
                    m.SetColor("_EmissionColor", Color.black);
                    m.DisableKeyword("_EMISSION");
                }
            }
        }
        Destroy(gameObject);
    }
}
