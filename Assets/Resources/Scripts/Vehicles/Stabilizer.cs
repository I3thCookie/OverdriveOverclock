using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Stabilizer : MonoBehaviour
{
    [Header("Thresholds (degree/sec)")]
    [SerializeField] private float ActivateSpeed = 360f;
    [SerializeField] private float DeactivateSpeed = 90f;

    [Header("Stopping / Damping")]
    [SerializeField] private float SlowdownSpeed = 360f;
    [SerializeField, Range(0f, 5f)] private float Effectiveness = 1.5f;

    private Rigidbody RigiBody;

    public bool IsStabilizing { get; private set; }

    void Awake() => RigiBody = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        float speed = RigiBody.angularVelocity.magnitude * Mathf.Rad2Deg;

        if (!IsStabilizing && speed > ActivateSpeed) IsStabilizing = true;
        else if (IsStabilizing && speed < DeactivateSpeed) IsStabilizing = false;

        if (!IsStabilizing || speed < 0.01f) return;
        ActiveStabilize(speed);
    }

    private void ActiveStabilize(float speed)
    {
        float reduction = (SlowdownSpeed + Effectiveness * speed) * Time.fixedDeltaTime;
        float ds = Mathf.Max(speed - reduction, 0f) - speed;
        Vector3 dv = ds * Mathf.Deg2Rad * RigiBody.angularVelocity.normalized;
        RigiBody.AddTorque(dv, ForceMode.VelocityChange);
    }
}