using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class Car : MonoBehaviour
{
    [Header("Rigid Body")]
    [SerializeField] private Rigidbody rb = null;
    [SerializeField] private Vector3 CenterMassOffset = Constants.CenterMassOffset;

    [Header("Wheels")]
    [SerializeField] private List<Wheel> Wheels;

    [Header("Steering Cutomization")]
    [SerializeField] private float SteerFrames = Constants.SteerFrames;
    [SerializeField] private float ReturnFrames = Constants.ReturnFrames;

    [Header("Brakes Cutomization")]
    [SerializeField] private float BrakeTorque = Constants.BrakeTorque;

    [Header("Car Customization")]
    [SerializeField] private float BaseMotorTorque = Constants.MotorTorque;
    [SerializeField] private float MaxSteerAngle = Constants.MaxSteerAngle;
    [SerializeField] private float BaseSoftMaxSpeed = Constants.SoftMaxSpeed;

    [Header("Jumping Cutomization")]
    [SerializeField] private Vector3 JumpForce = Constants.JumpForce;

    private Controls controls;

    // Cached inputs
    private float InputAcceleration;
    private float InputSteering;
    private float CurrentSteering;

    private readonly float GroundJumpLockout = 0.5f; // Seconds
    private float TimeSinceJump = 0;
    public int AvailibleJumps { get; private set; } = 0;

    /// Values to be scaled via <see cref="StatModifier"/>: Acceleration, SpeedCap, Jumps respectively
    public float MotorTorque { get; private set; } = 0;
    public float SoftMaxSpeed { get; private set; } = 0;
    public int JumpCount { get; private set; } = Constants.BaseJumps;

    public Vector3 CurrentSpeed => rb.linearVelocity * 3.6f;
    public float SpeedKmh => CurrentSpeed.magnitude;
    public float ForwardSpeed => Vector3.Dot(CurrentSpeed, transform.forward);
    public float SteerAngle => Wheels.Where(static w => w.Steer).ToList()[0].Collider.steerAngle;
    public bool IsBraking =>
        (InputAcceleration < 0f && ForwardSpeed > 0.5f)
        || (InputAcceleration > 0f && ForwardSpeed < -0.5f);

    public bool IsGrounded
    {
        get
        {
            foreach (var w in Wheels)
                if (w.Collider.isGrounded) return true;
            return false;
        }
    }

    void Awake()
    {
        if (rb == null) Debug.Log($"No rigidbody attached {this}");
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

        TimeSinceJump += Time.deltaTime;
        if (IsGrounded && TimeSinceJump >= GroundJumpLockout) AvailibleJumps = JumpCount;
    }

    void LateUpdate() => UpdateWheelVisuals();

    private void ApplyAccelerate()
    {
        float brake = IsBraking ? Mathf.Abs(InputAcceleration) * BrakeTorque : 0f;
        foreach (Wheel w in Wheels)
        {
            // Drive
            float motor = 0f; // To prevent input stickiness
            if (CurrentSpeed.magnitude <= SoftMaxSpeed && w.Drive)
                motor = InputAcceleration * MotorTorque;
            w.Collider.motorTorque = motor;

            // Brake
            w.Collider.brakeTorque = brake;
        }
    }

    private void ApplySteering()
    {
        float steeringRate = 1f;
        float target = InputSteering;
        float rate = Mathf.Approximately(target, 0f) ? ReturnFrames : SteerFrames;

        if (target != 0f && CurrentSteering != 0f && Mathf.Sign(target) != Mathf.Sign(CurrentSteering))
            steeringRate = Constants.SteeringSnapThroughRate;

        CurrentSteering = Mathf.MoveTowards(CurrentSteering, target, steeringRate * rate * Time.deltaTime);

        foreach (Wheel w in Wheels)
            if (w.Steer) w.Collider.steerAngle = CurrentSteering * MaxSteerAngle;
    }

    private void UpdateWheelVisuals()
    {
        foreach (Wheel w in Wheels)
        {
            w.Collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            w.Mesh.SetPositionAndRotation(pos, rot);
        }
    }

    private void Jump()
    {
        AvailibleJumps--;
        TimeSinceJump = 0f;
        rb.AddForce(JumpForce, ForceMode.Impulse);
    }

    // Range -1 to 1 inputs (1D Axis) : Accelerate and Steer

    private void OnEnable()
    {
        controls.Driving.Accelerate.performed += OnAccelerate;
        controls.Driving.Accelerate.canceled  += OnAccelerate;
        controls.Driving.Steer.performed      += OnSteer;
        controls.Driving.Steer.canceled       += OnSteer;
        controls.Actions.Jump.performed       += OnJump;

        controls.Driving.Enable();
        controls.Actions.Enable();
    }

    private void OnDisable()
    {
        controls.Driving.Accelerate.performed -= OnAccelerate;
        controls.Driving.Accelerate.canceled  -= OnAccelerate;
        controls.Driving.Steer.performed      -= OnSteer;
        controls.Driving.Steer.canceled       -= OnSteer;
        controls.Actions.Jump.performed       -= OnJump;

        controls.Driving.Disable();
        controls.Actions.Disable();
    }

    private void OnDestroy() => controls.Dispose();

    private void OnAccelerate(InputAction.CallbackContext ctx) => InputAcceleration = ctx.ReadValue<float>();
    private void OnSteer(InputAction.CallbackContext ctx) => InputSteering = ctx.ReadValue<float>();
    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && AvailibleJumps > 0) Jump();
    }
}