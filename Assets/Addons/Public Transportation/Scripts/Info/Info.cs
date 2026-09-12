using UnityEngine;

namespace Assets.PublicTransportation.Scripts.Info
{
    /// <summary>
    /// Holds all runtime data for a player-controlled car.
    /// Attach this alongside CarPlayer on the vehicle GameObject.
    /// </summary>
    public class Info : MonoBehaviour
    {
        // ── Engine ────────────────────────────────────────────────────────────
        [Header("Engine")]
        [Tooltip("Whether the engine is currently running.")]
        public bool EngineOn;

        [Tooltip("Current fuel level (0–100). Engine stops at 0.")]
        [Range(0f, 100f)] public float Fuel = 100f;

        [Tooltip("Fuel consumed per fixed update while engine is on.")]
        [Min(0f)] public float FuelConsumptionRate = 0.001f;

        [Tooltip("Current oil level (0–100). Engine stops at 0.")]
        [Range(0f, 100f)] public float Oil = 100f;

        [Tooltip("Oil consumed per fixed update while engine is on.")]
        [Min(0f)] public float OilConsumptionRate = 0.001f;

        // ── Driving ───────────────────────────────────────────────────────────
        [Header("Driving")]
        [Tooltip("Base movement speed (units/frame).")]
        [Range(0f, 100f)] public float Speed = 0.05f;

        [Tooltip("Multiplier applied on top of Speed when boosting.")]
        [Range(1f, 5f)] public float BoostMultiplier = 2f;

        [Tooltip("How quickly momentum decays when no key is pressed.")]
        [Min(0f)] public float MomentumDecay = 1f;

        /// <summary>Accumulated forward/backward momentum (positive = forward).</summary>
        [HideInInspector] public float Momentum;

        // ── Steering ──────────────────────────────────────────────────────────
        [Header("Steering")]
        [Tooltip("Degrees per frame the front wheels can steer.")]
        [Range(0f, 5f)] public float SteerStep = 1f;

        [Tooltip("Maximum steering angle in degrees.")]
        [Range(0f, 90f)] public float MaxSteerAngle = 50f;

        /// <summary>Current front-wheel steering angle (clamped to ±MaxSteerAngle).</summary>
        [HideInInspector] public float SteerAngle;

        // ── Lights ────────────────────────────────────────────────────────────
        [Header("Lights")]
        public bool LightsOn;

        // ── Controls ──────────────────────────────────────────────────────────
        [Header("Controls")]
        [Tooltip("Path to a JSON file overriding the default keybindings. Leave empty to use defaults.")]
        public string ControlsFilePath;

        [Tooltip("Active keybindings (populated at runtime).")]
        public KeyCode[] Keys;

        /// <summary>Per-frame state of each key in <see cref="Keys"/>.</summary>
        [HideInInspector] public bool[] KeysHeld;

        // ── Wheels ────────────────────────────────────────────────────────────
        [Header("Wheels")]
        [Tooltip("Rear wheel transforms — rotated on drive.")]
        public Transform[] WheelsRear;

        [Tooltip("Front wheel transforms — rotated on drive and steered.")]
        public Transform[] WheelsFront;
    }
}
