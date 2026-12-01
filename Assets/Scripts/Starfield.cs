using UnityEngine;

public class Starfield : MonoBehaviour
{
    public float speed = 10f;
    public float zMin = -28f;
    public float zMax = 90f;

    Transform[] _stars;
    float[] _spd;

    void Awake()
    {
        var ts = new Transform[transform.childCount];
        _spd = new float[ts.Length];
        for (int i = 0; i < ts.Length; i++)
        {
            ts[i] = transform.GetChild(i);
            float sc = ts[i].localScale.x;
            _spd[i] = speed * Mathf.Lerp(0.45f, 1.5f, Mathf.InverseLerp(0.03f, 0.18f, sc));
        }
        _stars = ts;
    }

    void Update()
    {
        if (GameManager.I != null && GameManager.I.state == GameManager.State.Menu)
        {
            // Slow drift on the menu too, so the background feels alive.
        }
        float dt = Time.unscaledDeltaTime;
        for (int i = 0; i < _stars.Length; i++)
        {
            var t = _stars[i];
            if (!t) continue;
            var p = t.position;
            p.z -= _spd[i] * dt;
            if (p.z < zMin)
            {
                p.z = zMax;
                p.x = Random.Range(-42f, 42f);
                p.y = Random.Range(-6f, 28f);
            }
            t.position = p;
        }
    }
}
