using UnityEngine;
using UnityEngine.InputSystem;

// Put this on GameManager. Drones stay idle until the player punches the START button
// (or presses Space in the simulator). speedScale slows drones + bullets down globally.
public class GameStart : MonoBehaviour
{
    static GameStart instance;

    [Range(0.2f, 1.5f)] public float speedScale = 0.6f;   // < 1 = slower drones, slower bullets, slower shooting
    [Range(0f, 1f)] public float musicVolume = 0.3f;
    public float buttonReach = 0.6f;                      // metres in front of the player

    bool started;
    GameObject button;

    // If there is no GameStart in the scene the game just runs like before.
    public static bool Started { get { return instance == null || instance.started; } }
    public static float SpeedScale { get { return instance == null ? 1f : instance.speedScale; } }

    AudioSource musicSrc;

    void Awake()
    {
        instance = this; started = false;
        musicSrc = gameObject.AddComponent<AudioSource>();
        musicSrc.clip = A3Sfx.Music();
        musicSrc.loop = true;
        musicSrc.spatialBlend = 0f;      // 2D, plays in your head
        musicSrc.volume = musicVolume;
        musicSrc.playOnAwake = false;
        musicSrc.Play();
    }
    void OnDestroy() { if (instance == this) instance = null; }

    void Update()
    {
        if (started) return;
        if (button == null) CreateButton();
        var kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame) Begin();
    }

    static Material Unlit(Color c)
    {
        var sh = Shader.Find("Universal Render Pipeline/Unlit");
        if (sh == null) sh = Shader.Find("Unlit/Color");
        var m = new Material(sh);
        m.color = c;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        return m;
    }

    static TextMesh Text(Transform parent, string text, Vector3 localPos, float charSize, int fontSize, Color color)
    {
        var go = new GameObject("Text_" + text);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var t = go.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.font = font;
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        t.text = text;
        t.characterSize = charSize;
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.anchor = TextAnchor.MiddleCenter;
        t.alignment = TextAlignment.Center;
        t.color = color;
        return t;
    }

    void CreateButton()
    {
        var cam = Camera.main;
        if (cam == null) return;

        Vector3 fwd = cam.transform.forward; fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.001f) fwd = Vector3.forward;
        fwd.Normalize();

        // root: forward points AWAY from the player, so text on the near side (-Z) reads correctly
        button = new GameObject("StartButton");
        button.transform.position = cam.transform.position + fwd * buttonReach + Vector3.down * 0.3f;
        button.transform.rotation = Quaternion.LookRotation(fwd);

        // dark base plate with a thin bright frame
        var frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(frame.GetComponent<Collider>());
        frame.transform.SetParent(button.transform, false);
        frame.transform.localScale = new Vector3(0.52f, 0.40f, 0.03f);
        frame.transform.localPosition = new Vector3(0f, 0f, 0.012f);
        frame.GetComponent<Renderer>().sharedMaterial = Unlit(new Color(0.9f, 0.9f, 0.9f));

        var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(plate.GetComponent<Collider>());
        plate.transform.SetParent(button.transform, false);
        plate.transform.localScale = new Vector3(0.5f, 0.38f, 0.03f);
        plate.transform.localPosition = Vector3.zero;
        plate.GetComponent<Renderer>().sharedMaterial = Unlit(new Color(0.07f, 0.07f, 0.09f));
        // (plate is nearer to the player than the frame's back, so the frame shows as a border)
        plate.transform.localPosition = new Vector3(0f, 0f, -0.004f);

        // big round pad
        var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(pad.GetComponent<Collider>());
        pad.name = "Pad";
        pad.transform.SetParent(button.transform, false);
        pad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        pad.transform.localScale = new Vector3(0.26f, 0.02f, 0.26f);      // 26 cm wide, 4 cm thick
        pad.transform.localPosition = new Vector3(0f, -0.045f, -0.035f);
        var padMat = Unlit(new Color(0.1f, 0.85f, 0.25f));
        pad.GetComponent<Renderer>().sharedMaterial = padMat;

        // labels
        Text(button.transform, "START", new Vector3(0f, -0.045f, -0.062f), 0.008f, 90, Color.black);
        Text(button.transform, "PUNCH TO BEGIN", new Vector3(0f, 0.155f, -0.025f), 0.0035f, 80, new Color(0.7f, 1f, 0.75f));

        // trigger that a fist can touch
        var box = button.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, 0f, -0.04f);
        box.size = new Vector3(0.5f, 0.38f, 0.12f);

        var touch = button.AddComponent<StartButtonTouch>();
        touch.owner = this;
        touch.pad = pad.transform;
        touch.padMat = padMat;
    }

    public void Begin()
    {
        if (started) return;
        started = true;
        var cam = Camera.main;
        Vector3 p = cam != null ? cam.transform.position : Vector3.zero;
        int listeners = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length;
        Debug.Log("A3 audio: AudioListeners in scene = " + listeners + ", AudioListener.volume = " + AudioListener.volume + ", pause = " + AudioListener.pause);
        if (listeners == 0) Debug.LogWarning("A3 audio: NO AudioListener in the scene - add one to the camera (Camera Offset > Main Camera).");
        AudioListener.pause = false;
        if (AudioListener.volume < 0.05f) AudioListener.volume = 1f;
        A3Sfx.Click(p);
        A3Sfx.Go(p);
        if (button != null) Destroy(button, 0.35f);
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.Show("GO!", 1.5f);
    }
}

// Lives on the button: pulses while waiting, a fist (HandHitter) touching it starts the game.
public class StartButtonTouch : MonoBehaviour
{
    public GameStart owner;
    public Transform pad;
    public Material padMat;

    bool pressed;
    Vector3 padStart;
    bool hasStart;

    void Update()
    {
        if (pad == null) return;
        if (!hasStart) { padStart = pad.localPosition; hasStart = true; }

        if (pressed)
        {
            // pad sinks in and flashes white
            pad.localPosition = Vector3.Lerp(pad.localPosition, padStart + new Vector3(0f, 0f, 0.025f), 20f * Time.deltaTime);
            SetColor(Color.white);
            return;
        }

        float s = 0.5f + 0.5f * Mathf.Sin(Time.time * 3f);                 // gentle pulse
        pad.localScale = new Vector3(0.26f + 0.012f * s, 0.02f, 0.26f + 0.012f * s);
        SetColor(Color.Lerp(new Color(0.08f, 0.7f, 0.2f), new Color(0.35f, 1f, 0.45f), s));
    }

    void SetColor(Color c)
    {
        if (padMat == null) return;
        padMat.color = c;
        if (padMat.HasProperty("_BaseColor")) padMat.SetColor("_BaseColor", c);
    }

    void OnTriggerEnter(Collider other)
    {
        if (pressed || owner == null || other.GetComponent<HandHitter>() == null) return;
        pressed = true;
        owner.Begin();
    }
}
