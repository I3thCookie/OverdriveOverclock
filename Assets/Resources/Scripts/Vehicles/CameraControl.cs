using UnityEngine;
using Unity.Cinemachine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] CinemachineCamera CMCamera;
    [SerializeField] Rigidbody Target;

    [Header("FOV")]
    [SerializeField] float MinFOV = 60f;
    [SerializeField] float MaxFOV = 105f;
    [SerializeField] float MaxFOVSpeed = 300f;

    [Header("Animation")]
    [SerializeField] float SmoothTime = 0.25f; // Seconds
    [SerializeField] AnimationCurve Easing = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private float FOVVelocity;

    void LateUpdate()
    {
        float targetFOV = Mathf.Lerp(MinFOV, MaxFOV,
            Easing.Evaluate(Mathf.Clamp01(Target.linearVelocity.magnitude / MaxFOVSpeed)));

        CMCamera.Lens.FieldOfView = Mathf.SmoothDamp(
            CMCamera.Lens.FieldOfView, targetFOV, ref FOVVelocity, SmoothTime);
    }
}