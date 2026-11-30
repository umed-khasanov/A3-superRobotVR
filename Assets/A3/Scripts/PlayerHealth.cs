using UnityEngine;
using UnityEngine.SceneManagement;

// 3 HP + a small head-locked HUD (text created at runtime under the camera).
public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;
    public int maxHealth = 3;
    public int Health { get; private set; }
    public bool Dead { get; private set; }

    TextMesh info, message;
    float clearAt, restartAt;
    string infoLine = "";

    void Awake() { Instance = this; Health = maxHealth; }

    public void Damage(int n)
    {
        if (Dead) return;
        Health = Mathf.Max(0, Health - n);
        Show("HIT!", 1f);
        if (Health <= 0)
        {
            Dead = true;
            Show("GAME OVER", 99f);
            restartAt = Time.time + 4f;
        }
        Refresh();
    }

    public void SetInfo(string line) { infoLine = line; Refresh(); }
    public void Show(string text, float seconds)
    {
        EnsureHud();
        if (message == null) return;
        message.text = text;
        clearAt = Time.time + seconds;
    }

    void Refresh() { EnsureHud(); if (info != null) info.text = "HP " + Health + "/" + maxHealth + "\n" + infoLine; }

    void Update()
    {
        if (message != null && message.text != "" && Time.time > clearAt && !Dead) message.text = "";
        if (Dead && Time.time > restartAt) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void EnsureHud()
    {
        if (info != null) return;
        var cam = Camera.main;
        if (cam == null) return;
        info = MakeText(cam.transform, "HUD_Info", new Vector3(0f, -0.28f, 1.2f), 0.012f, 56);
        message = MakeText(cam.transform, "HUD_Message", new Vector3(0f, 0.05f, 1.5f), 0.03f, 90);
        message.text = "";
        Refresh();
    }

    static TextMesh MakeText(Transform parent, string name, Vector3 localPos, float charSize, int fontSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var t = go.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.font = font;
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        t.characterSize = charSize;
        t.fontSize = fontSize;
        t.anchor = TextAnchor.MiddleCenter;
        t.alignment = TextAlignment.Center;
        t.color = Color.white;
        return t;
    }
}
