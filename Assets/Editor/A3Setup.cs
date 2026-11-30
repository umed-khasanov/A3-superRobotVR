using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Tools > A3 > Setup Game Logic
// Adds Drone / HitItem / managers to the objects under "Grab" in the open scene.
public static class A3Setup
{
    [MenuItem("Tools/A3/Setup Game Logic")]
    static void Run()
    {
        var grab = GameObject.Find("Grab");
        if (grab == null) { Debug.LogError("A3Setup: no 'Grab' object in scene"); return; }

        var drones = new List<Drone>();
        Drone boss = null;
        int items = 0;

        foreach (Transform t in grab.transform)
        {
            string n = t.name;
            if (n.StartsWith("Enemy_EyeDrone"))
            {
                bool isBoss = n.Contains("Big");
                var d = GetOrAdd<Drone>(t.gameObject);
                EnsureCollider(t.gameObject, true);
                if (isBoss)
                {
                    d.health = 5; d.bulletsPerShot = 3; d.fireInterval = 1.6f; d.moveSpeed = 1.0f; d.bulletSpeed = 3.5f;
                    d.hoverDistance = 5f; d.minHitSpeed = 1.5f;
                    boss = d;
                }
                else
                {
                    d.health = 1; d.bulletSpeed = 3.5f; d.fireInterval = 1.8f; d.moveSpeed = 1.6f; d.hoverDistance = 3f;
                    drones.Add(d);
                }
            }
            else if (n.StartsWith("LowPolyRock") || n.StartsWith("wheel") || n.StartsWith("watermill"))
            {
                EnsureCollider(t.gameObject, false);
                var rb = GetOrAdd<Rigidbody>(t.gameObject);
                rb.mass = n.StartsWith("LowPolyRock") ? 5f : 2f;
                GetOrAdd<XRGrabInteractable>(t.gameObject);
                GetOrAdd<HitItem>(t.gameObject);
                items++;
            }
        }

        // gates: the object named "OpenGate" (if present), else anything under Castle with "gate" in the name
        var gates = new List<GameObject>();
        var og = GameObject.Find("OpenGate");
        if (og != null)
        {
            gates.Add(og);
            var grb = og.GetComponent<Rigidbody>();
            if (grb) { Undo.RecordObject(grb, "gate kinematic"); grb.isKinematic = true; }   // stays put until opened
        }
        else
        {
            var castle = GameObject.Find("Castle");
            if (castle != null)
                foreach (var tr in castle.GetComponentsInChildren<Transform>(true))
                    if (tr != castle.transform && tr.name.ToLower().Contains("gate")) gates.Add(tr.gameObject);
        }

        var exitGates = new List<GameObject>();
        var mg = GameObject.Find("MainOpenGate");
        if (mg != null)
        {
            exitGates.Add(mg);
            var mrb = mg.GetComponent<Rigidbody>();
            if (mrb) { Undo.RecordObject(mrb, "gate kinematic"); mrb.isKinematic = true; }
        }

        var gm = GameObject.Find("GameManager");
        if (gm == null) { gm = new GameObject("GameManager"); Undo.RegisterCreatedObjectUndo(gm, "GameManager"); }
        if (gm.GetComponent<PlayerHealth>() == null) gm.AddComponent<PlayerHealth>();
        var lm = GetOrAdd<LevelManager>(gm);
        lm.level1 = drones.ToArray();
        lm.boss = boss;
        lm.gates = gates.ToArray();
        lm.exitGates = exitGates.ToArray();

        EditorUtility.SetDirty(gm);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gm.scene);
        Debug.Log($"A3Setup: {drones.Count} drones, boss={(boss ? boss.name : "NONE")}, {items} grab items, {gates.Count} gate objects, {exitGates.Count} exit gates: " +
                  string.Join(", ", gates.ConvertAll(g => g.name)));
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c ? c : Undo.AddComponent<T>(go);
    }

    static void EnsureCollider(GameObject go, bool sphere)
    {
        if (go.GetComponentInChildren<Collider>() != null) return;
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        Vector3 local = go.transform.InverseTransformPoint(b.center);
        Vector3 ls = go.transform.lossyScale;
        if (sphere)
        {
            var c = Undo.AddComponent<SphereCollider>(go);
            c.center = local;
            c.radius = Mathf.Max(b.extents.x / Mathf.Abs(ls.x), b.extents.y / Mathf.Abs(ls.y), b.extents.z / Mathf.Abs(ls.z)) * 0.9f;
        }
        else
        {
            var c = Undo.AddComponent<BoxCollider>(go);
            c.center = local;
            c.size = new Vector3(b.size.x / Mathf.Abs(ls.x), b.size.y / Mathf.Abs(ls.y), b.size.z / Mathf.Abs(ls.z));
        }
    }
}
