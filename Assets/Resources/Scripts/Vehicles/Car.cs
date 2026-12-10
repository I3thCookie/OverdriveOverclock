using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public sealed class Car : MonoBehaviour
{
    [Header("Rigid Body")]
    [SerializeField] private Rigidbody rb = null;
    [SerializeField] private Vector3 CenterMassOffset = new(0f, -0.5f, 0f);

    [Header("Wheels")]
    [SerializeField] private List<Wheel> Wheels;

    [Header("Car Customization")]
    [SerializeField] private float BaseMotorTorque = Constants.MotorTorque;
    [SerializeField] private float MaxSteerAngle = Constants.MaxSteerAngle;
    [SerializeField] private float BaseSoftMaxSpeed = Constants.SoftMaxSpeed;

    /// Values to be scaled via <see cref="StatModifier"/>: Acceleration and SpeedCap respectively
    public float MotorTorque { get; private set; } = 0;
    public float SoftMaxSpeed { get; private set; } = 0;

    private Controls controls;

    // Cached inputs
    private float InputAcceleration;
    private float InputSteering;

    public Vector3 CurrentSpeed => rb.linearVelocity * 3.6f;
    public float SpeedKmh => CurrentSpeed.magnitude;
    public float ForwardSpeed => Vector3.Dot(CurrentSpeed, transform.forward);
    public float SteerAngle => Wheels.Where(static w => w.Steer == true).ToList()[0].Collider.steerAngle;
    public bool IsGrounded => Wheels.Any(w => w.Collider.isGrounded);

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.centerOfMass += CenterMassOffset;

        controls = new Controls();

        // Limiting negative values

        BaseMotorTorque = Math.Abs(BaseMotorTorque);
        MaxSteerAngle = Math.Abs(MaxSteerAngle);
        BaseSoftMaxSpeed = Math.Abs(BaseSoftMaxSpeed);

        MotorTorque = BaseMotorTorque;
        SoftMaxSpeed = BaseSoftMaxSpeed;
    }

    void FixedUpdate()
    {
        ApplyAccelerate();
        ApplySteering();
    }

    void LateUpdate() => UpdateWheelVisuals();

    private void ApplyAccelerate()
    {
        foreach (Wheel w in Wheels)
        {
            if (CurrentSpeed.magnitude > SoftMaxSpeed) continue;
            if (w.Drive) w.Collider.motorTorque = InputAcceleration * MotorTorque;
        }
    }

    private void ApplySteering()
    {
        foreach (Wheel w in Wheels)
            if (w.Steer) w.Collider.steerAngle = InputSteering * MaxSteerAngle;
    }

    private void UpdateWheelVisuals() => throw new NotImplementedException();

    // Range -1 to 1 inputs (1D Axis)

    private void OnEnable()
    {
        controls.Driving.Accelerate.performed += OnAccelerate;
        controls.Driving.Accelerate.canceled  += OnAccelerate;
        controls.Driving.Steer.performed      += OnSteer;
        controls.Driving.Steer.canceled       += OnSteer;

        controls.Driving.Enable();
    }

    private void OnDisable()
    {
        controls.Driving.Accelerate.performed -= OnAccelerate;
        controls.Driving.Accelerate.canceled  -= OnAccelerate;
        controls.Driving.Steer.performed      -= OnSteer;
        controls.Driving.Steer.canceled       -= OnSteer;

        controls.Driving.Disable();
    }

    private void OnDestroy() => controls.Dispose();

    private void OnAccelerate(InputAction.CallbackContext ctx) => InputAcceleration = ctx.ReadValue<float>();
    private void OnSteer(InputAction.CallbackContext ctx) => InputSteering = ctx.ReadValue<float>();
}