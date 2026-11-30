#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Tools > A3 > Fix Scene   (run once with the A3 "town" scene open)
//  1) castle pieces: no gravity / kinematic -> nothing falls or flies up on Play
//  2) adds the XR rig (hands + fists) next to the drones if the scene has none, removes the bare Main Camera
//  3) adds GameStart (START button + speed scale) to GameManager
//  4) Build Settings: ONLY this scene, product name changed (the build was using the old A2 scene)
public static class A3FixScene
{
    const string RigPrefab = "Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

    [MenuItem("Tools/A3/Fix Scene (rig, castle physics, START, build)")]
    static void Run()
    {
        Scene scene = SceneManager.GetActiveScene();

        // 1) castle physics
        int frozen = 0;
        var castle = GameObject.Find("Castle");
        if (castle != null)
            foreach (var rb in castle.GetComponentsInChildren<Rigidbody>(true))
            {
                Undo.RecordObject(rb, "castle static");
                rb.useGravity = false;
                rb.isKinematic = true;
                frozen++;
            }

        // 2) XR rig
        bool hasRig = false;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name.ToLower().Contains("xr origin")) { hasRig = true; break; }

        if (!hasRig)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefab);
            if (prefab == null) Debug.LogError("A3Fix: rig prefab not found at " + RigPrefab);
            else
            {
                // spawn ~9 m in front of the level-1 drones, looking at them
                Vector3 sum = Vector3.zero; int n = 0;
                foreach (var d in Object.FindObjectsByType<Drone>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (!d.name.Contains("Big")) { sum += d.transform.position; n++; }
                Vector3 center = n > 0 ? sum / n : new Vector3(24f, 0f, -138f);
                Vector3 spawn = new Vector3(center.x, 0f, center.z + 9f);

                var oldCam = GameObject.Find("Main Camera");   // grab it BEFORE the rig (its camera has the same name)
                var rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                Undo.RegisterCreatedObjectUndo(rig, "XR rig");
                rig.transform.position = spawn;
                rig.transform.rotation = Quaternion.Euler(0f, 180f, 0f);   // face -Z (towards the castle)

                if (oldCam != null && oldCam.transform.root.name == "Main Camera") Undo.DestroyObjectImmediate(oldCam);

                // fists (same as the A2 builder)
                foreach (Transform t in rig.GetComponentsInChildren<Transform>(true))
                {
                    string tn = t.name.ToLower();
                    if (!tn.Contains("controller") || !(tn.Contains("left") || tn.Contains("right"))) continue;
                    if (tn.Contains("stabil") || tn.Contains("teleport") || tn.Contains("origin")) continue;
                    if (t.GetComponentInParent<HandHitter>() != null || t.Find("Fist") != null) continue;
                    if (t.parent != null && t.parent.name.ToLower().Contains("controller")) continue;
                    var fist = new GameObject("Fist");
                    fist.transform.SetParent(t, false);
                    fist.transform.localPosition = new Vector3(0, -0.02f, 0.03f);
                    fist.AddComponent<SphereCollider>().radius = 0.06f;
                    fist.AddComponent<Rigidbody>().isKinematic = true;
                    fist.AddComponent<HandHitter>();
                    Debug.Log("A3Fix: fist added on " + t.name);
                }
                Debug.Log("A3Fix: XR rig placed at " + spawn);
            }
        }

        // 3) START button + speed
        var gm = GameObject.Find("GameManager");
        if (gm == null) { gm = new GameObject("GameManager"); Undo.RegisterCreatedObjectUndo(gm, "GameManager"); }
        if (gm.GetComponent<GameStart>() == null) Undo.AddComponent<GameStart>(gm);

        // 4) build settings
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scene.path, true) };
        PlayerSettings.productName = "Superhot Robots A3";

        Debug.Log("A3Fix done: " + frozen + " castle rigidbodies frozen, build = " + scene.path);
    }
}
#endif
