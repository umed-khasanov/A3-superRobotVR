using UnityEngine;

// Slow drone bullet. Hits the player's head/chest, or is knocked away by a fast fist.
public class Bullet : MonoBehaviour
{
    public Vector3 velocity;
    public float life = 8f;
    const float HitRadius = 0.3f;

    static HandHitter[] hands;
    static float refreshAt;
    static Material mat;

    public static void Spawn(Vector3 pos, Vector3 vel)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(go.GetComponent<Collider>());
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 0.18f;
        if (mat == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            mat = new Material(sh);
            mat.color = new Color(1f, 0.1f, 0.1f);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(1f, 0.1f, 0.1f));
        }
        go.GetComponent<Renderer>().sharedMaterial = mat;
        var b = go.AddComponent<Bullet>();
        b.velocity = vel;
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }

        var cam = Camera.main;
        if (cam != null)
        {
            Vector3 head = cam.transform.position;
            Vector3 chest = head + Vector3.down * 0.35f;
            Vector3 p = transform.position;
            if ((p - head).sqrMagnitude < HitRadius * HitRadius || (p - chest).sqrMagnitude < HitRadius * HitRadius)
            {
                A3Sfx.Hurt(head);
                if (PlayerHealth.Instance != null) PlayerHealth.Instance.Damage(1);
                Destroy(gameObject);
                return;
            }
        }

        // parry: a fast hand knocks the bullet out
        if (Time.time > refreshAt) { hands = Object.FindObjectsByType<HandHitter>(FindObjectsSortMode.None); refreshAt = Time.time + 2f; }
        if (hands != null)
            foreach (var h in hands)
            {
                if (h == null) continue;
                if ((h.transform.position - transform.position).sqrMagnitude < 0.25f * 0.25f && h.Speed > 1f)
                {
                    A3Sfx.Clank(transform.position);
                    h.Pulse(0.6f, 0.1f);
                    Destroy(gameObject);
                    return;
                }
            }
    }
}
