using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

// Marks an object the player can grab and throw to hurt drones. Returns to its start spot after a throw.
[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class HitItem : MonoBehaviour
{
    public float resetDelay = 6f;

    XRGrabInteractable grab;
    Rigidbody rb;
    Vector3 startPos;
    Quaternion startRot;
    HapticImpulsePlayer haptics;
    Coroutine routine;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;
        grab.selectEntered.AddListener(a =>
        {
            if (routine != null) StopCoroutine(routine);
            haptics = a.interactorObject.transform.GetComponentInParent<HapticImpulsePlayer>();
            Pulse(0.3f, 0.05f);
        });
        grab.selectExited.AddListener(_ => routine = StartCoroutine(ResetLater()));
    }

    public void Pulse(float amplitude, float duration)
    {
        if (haptics != null) haptics.SendHapticImpulse(amplitude, duration);
    }

    IEnumerator ResetLater()
    {
        yield return new WaitForSeconds(resetDelay);
        if (grab.isSelected) yield break;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(startPos, startRot);
    }
}
