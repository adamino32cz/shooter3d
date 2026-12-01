using System.Collections;
using UnityEngine;

// Přikazy: -demo  (automaticky hraje)
//          -screenshot /cesta.png  (po -shotDelay vteřinách uloží snímek a skončí)
//          -shotDelay 2.5
public class AutoDemo : MonoBehaviour
{
    public PlayerShip player;

    IEnumerator Start()
    {
        if (!Has("-demo") && string.IsNullOrEmpty(GameManager.ArgValue("-screenshot")))
            yield break;

        float delay = 2.8f;
        float.TryParse(GameManager.ArgValue("-shotDelay", "2.8"), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out delay);

        // počkej na start hry
        float wait = 0f;
        while ((GameManager.I == null || GameManager.I.state != GameManager.State.Play) && wait < 5f)
        {
            wait += Time.deltaTime;
            yield return null;
        }

        float t = 0f;
        while (t < delay)
        {
            t += Time.deltaTime;
            if (player == null && GameManager.I) player = GameManager.I.player;
            if (player && GameManager.I && GameManager.I.state == GameManager.State.Play)
            {
                // jemný pohyb do stran a střelba
                var p = player.transform.position;
                p.x = Mathf.Sin(Time.time * 1.4f) * 5f;
                player.transform.position = p;
                player.Shoot();
            }
            yield return null;
        }

        var path = GameManager.ArgValue("-screenshot", "");
        if (!string.IsNullOrEmpty(path))
        {
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSeconds(0.4f);
            Debug.Log("[Shooter3D] screenshot " + path);
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

    static bool Has(string a)
    {
        foreach (var s in System.Environment.GetCommandLineArgs())
            if (s == a) return true;
        return false;
    }
}
