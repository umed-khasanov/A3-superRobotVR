using UnityEngine;

// Level 1: kill all drones -> gates vanish -> boss wakes up. Kill the boss -> win.
public class LevelManager : MonoBehaviour
{
    public Drone[] level1;
    public Drone boss;
    public GameObject[] gates;       // open after all level-1 drones die
    public GameObject[] exitGates;   // open after the boss dies; walk through = win
    public float exitRadius = 1.8f;

    int alive;
    bool bossStarted, bossDead, won;

    void Start()
    {
        alive = 0;
        foreach (var d in level1) if (d != null) { alive++; d.Died += OnDroneDied; }
        if (boss != null) { boss.gameObject.SetActive(false); boss.Died += OnBossDied; }
        UpdateInfo();
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.Show("KILL ALL DRONES", 4f);
    }

    void OnDroneDied(Drone d)
    {
        alive--;
        UpdateInfo();
        if (alive <= 0) OpenGates();
    }

    void OpenGates()
    {
        foreach (var g in gates) if (g != null) { A3Sfx.Break(g.transform.position); g.SetActive(false); }
        if (boss != null) { boss.gameObject.SetActive(true); bossStarted = true; }
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.Show("GATE OPEN - BOSS!", 4f);
        UpdateInfo();
    }

    void OnBossDied(Drone d)
    {
        bossDead = true;
        foreach (var g in exitGates) if (g != null) { A3Sfx.Break(g.transform.position); g.SetActive(false); }
        if (exitGates.Length == 0) { Win(); return; }
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.Show("BOSS DOWN - ESCAPE!", 4f);
        UpdateInfo();
    }

    void Win()
    {
        won = true;
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.Show("YOU WIN!", 99f);
        UpdateInfo();
    }

    void Update()
    {
        if (bossStarted && !bossDead) UpdateInfo();
        if (bossDead && !won && Camera.main != null)
            foreach (var g in exitGates)
                if (g != null && Vector3.Distance(Camera.main.transform.position, g.transform.position) < exitRadius) { Win(); break; }
    }

    void UpdateInfo()
    {
        if (PlayerHealth.Instance == null) return;
        if (won) PlayerHealth.Instance.SetInfo("Escaped!");
        else if (bossDead) PlayerHealth.Instance.SetInfo("Leave through the gate");
        else if (bossStarted && boss != null) PlayerHealth.Instance.SetInfo("Boss HP: " + Mathf.Max(0, boss.health));
        else PlayerHealth.Instance.SetInfo("Drones left: " + alive);
    }
}
