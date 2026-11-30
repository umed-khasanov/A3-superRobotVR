using System.Collections;
using UnityEngine;

// Flying one-eyed drone. Hovers near the player, fires slow bullets (dodge or punch them away).
// A punch (HandHitter) or a thrown item (HitItem) damages it. At 0 health it switches off and falls.
public class Drone : MonoBehaviour
{
    [Header("Health")]
    public int health = 1;

    [Header("Movement")]
    public float moveSpeed = 1.2f;
    public float hoverDistance = 3.5f;
    public float activateRange = 30f;

    [Header("Shooting")]
    public float fireInterval = 2.5f;
    public float bulletSpeed = 2.5f;     // slow on purpose, so you can dodge
    public int bulletsPerShot = 1;
    public float spreadDegrees = 12f;

    [Header("Getting hit")]
    public float minPunchSpeed = 1.5f;
    public float minHitSpeed = 2f;
    public float hitCooldown = 0.4f;

    public System.Action<Drone> Died;
    public bool IsDead { get; private set; }

    Rigidbody rb;
    float nextFire, lastHit, seed;
    Vector3 baseScale;
    static Material bulletMat;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        seed = Random.value * 10f;
        baseScale = transform.localScale;
    }

    void OnEnable() { nextFire = Time.time + Random.Range(1f, fireInterval); }

    void Update()
    {
        if (IsDead) return;
        if (!GameStart.Started) { nextFire = Time.time + Random.Range(1.5f, 3f); return; }   // wait for START
        float k = GameStart.SpeedScale;
        var cam = Camera.main;
        if (cam == null) return;
        Vector3 p = cam.transform.position;
        Vector3 flat = transform.position - p; flat.y = 0;
        if (flat.sqrMagnitude < 0.01f) flat = Vector3.forward;
        if (flat.magnitude > activateRange) return;

        // circle slowly around the player at hoverDistance, at head height
        float swing = Mathf.Sin(Time.time * 0.5f + seed) * 35f;
        Vector3 dir = Quaternion.Euler(0, swing, 0) * flat.normalized;
        Vector3 target = p + dir * hoverDistance;
        target.y = p.y + Mathf.Sin(Time.time * 1.3f + seed) * 0.2f;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * k * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(p - transform.position), 5f * Time.deltaTime);

        if (Time.time >= nextFire)
        {
            nextFire = Time.time + fireInterval / k * Random.Range(0.8f, 1.2f);
            Fire(p);
        }
    }

    void Fire(Vector3 aimAt)
    {
        A3Sfx.Shoot(transform.position);
        for (int i = 0; i < bulletsPerShot; i++)
        {
            float off = bulletsPerShot == 1 ? 0 : (i - (bulletsPerShot - 1) * 0.5f) * spreadDegrees;
            Vector3 d = Quaternion.Euler(0, off, 0) * (aimAt - transform.position).normalized;
            Bullet.Spawn(transform.position + d * 0.5f, d * bulletSpeed * GameStart.SpeedScale);
        }
    }

    // --- getting hit ---
    void OnTriggerEnter(Collider other)
    {
        if (IsDead) return;
        var fist = other.GetComponent<HandHitter>();
        if (fist == null || fist.Speed < minPunchSpeed) return;
        if (Hit(fist.Velocity)) fist.Pulse(0.9f, 0.15f);
    }

    void OnCollisionEnter(Collision c)
    {
        if (IsDead) return;
        var item = c.collider.GetComponentInParent<HitItem>();
        if (item == null || c.relativeVelocity.magnitude < minHitSpeed) return;
        if (Hit(-c.relativeVelocity)) item.Pulse(0.8f, 0.15f);
    }

    bool Hit(Vector3 push)
    {
        if (IsDead || Time.time - lastHit < hitCooldown) return false;
        lastHit = Time.time;
        health--;
        if (health > 0) A3Sfx.Clank(transform.position);
        StartCoroutine(Pulse());
        if (health <= 0) Die(push);
        return true;
    }

    IEnumerator Pulse()
    {
        transform.localScale = baseScale * 1.2f;
        yield return new WaitForSeconds(0.1f);
        if (!IsDead) transform.localScale = baseScale;
    }

    void Die(Vector3 push)
    {
        IsDead = true;
        A3Sfx.Break(transform.position);
        transform.localScale = baseScale;
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.AddForce(push.normalized * 1.5f + Vector3.up * 1f, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * 3f, ForceMode.Impulse);
        Died?.Invoke(this);
    }
}
