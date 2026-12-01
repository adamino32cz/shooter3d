using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public enum State { Menu, Play, Shop, Over }
    public static GameManager I { get; private set; }

    public State state = State.Menu;
    public PlayerShip player;
    public GameObject[] enemyPrefabs; // grunt, zig, tank, shooter, dive, meteor, ufo (index by kind)
    public GameObject playerBullet;
    public GameObject enemyBullet;
    public Text scoreText, coinsText, waveText, livesText, bannerText, highText;
    public GameObject menuPanel, shopPanel, overPanel, hudRoot;
    public Text overStats, shopCoins;
    public Button btnPlay, btnAgain, btnNext;
    public Button btnSpread, btnRate, btnShield, btnLife;

    public int score, coins, wave = 1;
    int _high;
    float _bannerT;
    float _waveClearT = -1f;
    public int _pending;
    bool _spawning;
    const string PrefKey = "shooter3d_high";

    void Awake()
    {
        I = this;
        _high = PlayerPrefs.GetInt(PrefKey, 0);
    }

    void Start()
    {
        if (btnPlay) btnPlay.onClick.AddListener(StartGame);
        if (btnAgain) btnAgain.onClick.AddListener(StartGame);
        if (btnNext) btnNext.onClick.AddListener(NextWave);
        if (btnSpread) btnSpread.onClick.AddListener(() => Buy("spread"));
        if (btnRate) btnRate.onClick.AddListener(() => Buy("rate"));
        if (btnShield) btnShield.onClick.AddListener(() => Buy("shield"));
        if (btnLife) btnLife.onClick.AddListener(() => Buy("life"));
        ShowMenu();
        if (HasArg("-demo")) StartCoroutine(DemoRoutine());
    }

    static bool HasArg(string a)
    {
        foreach (var s in System.Environment.GetCommandLineArgs())
            if (s == a) return true;
        return false;
    }

    public static string ArgValue(string key, string fallback = "")
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == key) return args[i + 1];
        return fallback;
    }

    IEnumerator DemoRoutine()
    {
        yield return null;
        StartGame();
    }

    void Update()
    {
        if (_bannerT > 0f)
        {
            _bannerT -= Time.deltaTime;
            if (_bannerT <= 0f && bannerText) bannerText.gameObject.SetActive(false);
        }
        if (state == State.Menu && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
            StartGame();
        if (state == State.Shop && Input.GetKeyDown(KeyCode.Return)) NextWave();
        if (state == State.Over && Input.GetKeyDown(KeyCode.Return)) StartGame();

        if (state == State.Play)
        {
            if (!_spawning && _pending <= 0 && FindObjectsOfType<EnemyShip>().Length == 0 && _waveClearT < 0f)
            {
                _waveClearT = 1.2f;
                Banner("Vlna " + wave + " hotova", 1.1f);
            }
            if (_waveClearT >= 0f)
            {
                _waveClearT -= Time.deltaTime;
                if (_waveClearT <= 0f) OpenShop();
            }
        }
    }

    public void ShowMenu()
    {
        state = State.Menu;
        Time.timeScale = 1f;
        if (menuPanel) menuPanel.SetActive(true);
        if (shopPanel) shopPanel.SetActive(false);
        if (overPanel) overPanel.SetActive(false);
        if (hudRoot) hudRoot.SetActive(false);
        if (highText)
        {
            highText.text = _high > 0 ? "Nejlepší skóre: " + _high : "";
            highText.gameObject.SetActive(_high > 0);
        }
        if (player) player.gameObject.SetActive(false);
        ClearWorld();
    }

    public void StartGame()
    {
        score = 0; coins = 0; wave = 1;
        ClearWorld();
        if (player)
        {
            player.gameObject.SetActive(true);
            player.transform.position = Vector3.zero;
            player.transform.rotation = Quaternion.identity;
            player.lives = 3;
            player.shield = 0;
            player.spread = 1;
            player.rateLvl = 0;
            player.invuln = 0.8f;
        }
        if (menuPanel) menuPanel.SetActive(false);
        if (shopPanel) shopPanel.SetActive(false);
        if (overPanel) overPanel.SetActive(false);
        if (hudRoot) hudRoot.SetActive(true);
        state = State.Play;
        RefreshHud();
        StartWave(1);
    }

    void ClearWorld()
    {
        foreach (var e in FindObjectsOfType<EnemyShip>()) Destroy(e.gameObject);
        foreach (var p in FindObjectsOfType<Projectile>()) Destroy(p.gameObject);
        StopAllCoroutines();
        _pending = 0;
        _spawning = false;
        _waveClearT = -1f;
    }

    public void StartWave(int n)
    {
        wave = n;
        _pending = 0;
        _waveClearT = -1f;
        RefreshHud();
        Banner("Vlna " + n, 1.4f);
        StartCoroutine(SpawnWave(n));
    }

    IEnumerator SpawnWave(int n)
    {
        _spawning = true;
        float hpMul = 1f + Mathf.Max(0, n - 1) * 0.12f;
        float spMul = 1f + Mathf.Max(0, n - 1) * 0.06f;
        int pattern = n <= 6 ? n : 3 + ((n - 3) % 6);
        if (n == 1)
        {
            // V formation
            var xs = new[] { 0f, -2.4f, 2.4f, -4.8f, 4.8f, -7.2f, 7.2f };
            var zs = new[] { 30f, 32.2f, 32.2f, 34.4f, 34.4f, 36.6f, 36.6f };
            for (int i = 0; i < xs.Length; i++)
            {
                if (i > 0) yield return new WaitForSeconds(0.16f);
                Spawn(EnemyShip.Kind.Grunt, new Vector3(xs[i], 0f, zs[i]), hpMul, spMul);
            }
        }
        else if (n == 2)
        {
            for (int row = 0; row < 2; row++)
            {
                for (int i = 0; i < 6; i++)
                {
                    yield return new WaitForSeconds(0.14f);
                    Spawn(EnemyShip.Kind.Zig, new Vector3(-10f + i * 4f, 0f, 32f + row * 5f), hpMul, spMul);
                }
            }
        }
        else if (pattern == 3)
        {
            for (int i = 0; i < 8 + n / 2; i++)
            {
                yield return new WaitForSeconds(0.12f);
                Spawn(i % 3 == 2 ? EnemyShip.Kind.Meteor : EnemyShip.Kind.Swarm,
                    new Vector3(Random.Range(-10f, 10f), 0f, 34f + (i % 4) * 2f), hpMul, spMul);
            }
            for (int i = 0; i < 5; i++)
            {
                yield return new WaitForSeconds(0.18f);
                Spawn(EnemyShip.Kind.Grunt, new Vector3(-8f + i * 4f, 0f, 32f), hpMul, spMul);
            }
        }
        else if (pattern == 4)
        {
            Spawn(EnemyShip.Kind.Tank, new Vector3(0f, 0f, 34f), hpMul, spMul);
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.2f);
                float side = i % 2 == 0 ? -12.5f : 12.5f;
                Spawn(EnemyShip.Kind.Strafe, new Vector3(side, 0f, 18f + (i / 2) * 5f), hpMul, spMul);
            }
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(0.15f);
                Spawn(EnemyShip.Kind.Zig, new Vector3(-6f + i * 4f, 0f, 32f), hpMul, spMul);
            }
        }
        else if (pattern == 5)
        {
            Spawn(EnemyShip.Kind.Ufo, new Vector3(0f, 0f, 34f), hpMul, spMul);
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.2f);
                Spawn(EnemyShip.Kind.Shooter, new Vector3(-10f + i * 4f, 0f, 32f), hpMul, spMul);
            }
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(0.16f);
                Spawn(EnemyShip.Kind.Dive, new Vector3(-9f + i * 6f, 0f, 36f), hpMul, spMul);
            }
        }
        else if (pattern == 6)
        {
            // wall then divers
            int wall = Mathf.Min(9, 6 + n / 3);
            for (int i = 0; i < wall; i++)
            {
                yield return new WaitForSeconds(0.1f);
                var k = i % 4 == 3 ? EnemyShip.Kind.Tank : EnemyShip.Kind.Grunt;
                Spawn(k, new Vector3(-12f + i * (24f / Mathf.Max(1, wall - 1)), 0f, 33f), hpMul, spMul);
            }
            yield return new WaitForSeconds(0.6f);
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.14f);
                Spawn(EnemyShip.Kind.Dive, new Vector3(-10f + (i % 6) * 4f, 0f, 36f), hpMul, spMul);
            }
        }
        else
        {
            var roster = new[]
            {
                EnemyShip.Kind.Grunt, EnemyShip.Kind.Zig, EnemyShip.Kind.Shooter,
                EnemyShip.Kind.Tank, EnemyShip.Kind.Dive, EnemyShip.Kind.Strafe, EnemyShip.Kind.Swarm
            };
            int count = Mathf.Min(10 + n * 2, 24);
            for (int i = 0; i < count; i++)
            {
                yield return new WaitForSeconds(0.12f);
                var k = roster[i % roster.Length];
                int col = i % 8;
                int row = i / 8;
                Spawn(k, new Vector3(-10.5f + col * 3f, 0f, 32f + row * 4.5f), hpMul, spMul);
            }
        }
        _spawning = false;
    }

    void Spawn(EnemyShip.Kind k, Vector3 pos, float hpMul, float spMul)
    {
        int idx = (int)k;
        GameObject prefab = null;
        if (enemyPrefabs != null && idx >= 0 && idx < enemyPrefabs.Length) prefab = enemyPrefabs[idx];
        if (!prefab)
        {
            // fallback: first available
            if (enemyPrefabs != null)
                foreach (var p in enemyPrefabs) if (p) { prefab = p; break; }
        }
        if (!prefab) return;
        _pending++;
        var go = Instantiate(prefab, pos, Quaternion.identity);
        var e = go.GetComponent<EnemyShip>();
        if (!e) e = go.AddComponent<EnemyShip>();
        e.bulletPrefab = enemyBullet;
        e.Init(k, hpMul, spMul);
    }

    public void OnEnemyKilled(EnemyShip e)
    {
        if (e == null) return;
        score += e.score;
        coins += e.coins;
        _pending = Mathf.Max(0, _pending - 1);
        RefreshHud();
    }

    public void OnPlayerHit()
    {
        RefreshHud();
        if (player && player.lives <= 0) EndGame();
    }

    void EndGame()
    {
        state = State.Over;
        if (score > _high) { _high = score; PlayerPrefs.SetInt(PrefKey, _high); PlayerPrefs.Save(); }
        if (hudRoot) hudRoot.SetActive(true);
        if (shopPanel) shopPanel.SetActive(false);
        if (overPanel) overPanel.SetActive(true);
        if (overStats) overStats.text = "Skóre " + score + " · vlna " + wave + " · mince " + coins + "\nNejlepší skóre: " + _high;
        Banner("", 0f);
    }

    void OpenShop()
    {
        state = State.Shop;
        if (shopPanel) shopPanel.SetActive(true);
        RefreshShop();
    }

    public void NextWave()
    {
        if (shopPanel) shopPanel.SetActive(false);
        state = State.Play;
        StartWave(wave + 1);
    }

    int Cost(string id)
    {
        if (!player) return 99;
        if (id == "spread") return 20 + player.spread * 10;
        if (id == "rate") return 20 + player.rateLvl * 10;
        if (id == "shield") return 30;
        if (id == "life") return 40;
        return 99;
    }

    bool Maxed(string id)
    {
        if (!player) return true;
        if (id == "spread") return player.spread >= 3;
        if (id == "rate") return player.rateLvl >= 3;
        if (id == "shield") return player.shield >= 1;
        if (id == "life") return player.lives >= player.maxLives;
        return true;
    }

    public void Buy(string id)
    {
        if (Maxed(id) || coins < Cost(id)) { RefreshShop(); return; }
        coins -= Cost(id);
        if (id == "spread") player.spread++;
        if (id == "rate") player.rateLvl++;
        if (id == "shield") player.shield = 1;
        if (id == "life") player.lives++;
        RefreshHud();
        RefreshShop();
    }

    void RefreshShop()
    {
        if (shopCoins) shopCoins.text = "Máš " + coins + " mincí. Vyber vylepšení a pokračuj.";
        Label(btnSpread, "Širší palba", "spread");
        Label(btnRate, "Rychlejší palba", "rate");
        Label(btnShield, "Štít", "shield");
        Label(btnLife, "Extra život", "life");
    }

    void Label(Button b, string name, string id)
    {
        if (!b) return;
        bool off = Maxed(id) || coins < Cost(id);
        b.interactable = !off;
        var t = b.GetComponentInChildren<Text>();
        if (t) t.text = name + "  —  " + (Maxed(id) ? "MAX" : Cost(id) + " ☆");
    }

    public void RefreshHud()
    {
        if (scoreText) scoreText.text = "Skóre  " + score;
        if (coinsText) coinsText.text = "Mince  " + coins;
        if (waveText) waveText.text = "Vlna  " + wave;
        if (livesText) livesText.text = player ? "Životy  " + player.lives : "";
    }

    public void Banner(string msg, float t)
    {
        if (!bannerText) return;
        if (string.IsNullOrEmpty(msg) || t <= 0f)
        {
            bannerText.gameObject.SetActive(false);
            _bannerT = 0f;
            return;
        }
        bannerText.text = msg;
        bannerText.gameObject.SetActive(true);
        _bannerT = t;
    }
}
