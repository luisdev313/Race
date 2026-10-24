using System.IO;
using Assets.Public_Transportation.Scripts.Cars;
using Assets.PublicTransportation.Scripts.Info;
using UnityEngine;

namespace Assets.PublicTransportation.Scripts.Cars
{
    /// <summary>
    /// Drives a vehicle using data from <see cref="CarInfo"/>.
    /// Reads optional JSON keybindings from <see cref="CarInfo.ControlsFilePath"/>.
    /// </summary>
    [RequireComponent(typeof(Info.Info))]
    public class CarPlayer : MonoBehaviour
    {
        // ── Indices into CarInfo.Keys / KeysHeld ──────────────────────────────
        private const int KEY_FORWARD = 0;
        private const int KEY_BACK    = 1;
        private const int KEY_RIGHT   = 2;
        private const int KEY_LEFT    = 3;
        private const int KEY_BOOST   = 4;
        private const int KEY_LIGHTS  = 5;

        private Info.Info _info;
        AudioCar audio;
        // ─────────────────────────────────────────────────────────────────────
        #region Unity lifecycle

        private void Awake()
        {
            _info = GetComponent<Info.Info>();
            audio = GetComponent<AudioCar>();
            InitialiseKeys();
        }

        private void Update()
        {
            PollInput();

            // Toggle lights with a single press
            if (Input.GetKeyDown(_info.Keys[KEY_LIGHTS]))
                _info.LightsOn = !_info.LightsOn;

            if (!_info.EngineOn) return;

            ConsumeResources();

            if (_info.Fuel > 0f && _info.Oil > 0f)
                Drive();
            else
                _info.EngineOn = false;

            ApplyMomentum();
        }

        #endregion

        // ─────────────────────────────────────────────────────────────────────
        #region Initialisation

        private void InitialiseKeys()
        {
            // Default keybindings
            _info.Keys = new KeyCode[]
            {
                KeyCode.Z,     // forward
                KeyCode.S,     // back
                KeyCode.D,     // right
                KeyCode.Q,     // left
                KeyCode.LeftShift, // boost
                KeyCode.L,     // lights
            };

            // Try to override from JSON file
            if (!string.IsNullOrEmpty(_info.ControlsFilePath) &&
                File.Exists(_info.ControlsFilePath))
            {
                try
                {
                    var saved = JsonUtility.FromJson<SavedControls>(
                        File.ReadAllText(_info.ControlsFilePath));

                    if (saved?.Keys != null && saved.Keys.Length == _info.Keys.Length)
                        _info.Keys = saved.Keys;
                    else
                        Debug.LogWarning("[CarPlayer] Controls file found but key count mismatch — using defaults.");
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[CarPlayer] Failed to parse controls file: {ex.Message}");
                }
            }

            _info.KeysHeld = new bool[_info.Keys.Length];
        }

        #endregion

        // ─────────────────────────────────────────────────────────────────────
        #region Input

        private void PollInput()
        {
            for (int i = 0; i < _info.Keys.Length; i++)
                _info.KeysHeld[i] = Input.GetKey(_info.Keys[i]);
        }

        #endregion

        // ─────────────────────────────────────────────────────────────────────
        #region Engine resources

        private void ConsumeResources()
        {
            _info.Fuel = Mathf.Max(0f, _info.Fuel - _info.FuelConsumptionRate * Time.deltaTime);
            _info.Oil  = Mathf.Max(0f, _info.Oil  - _info.OilConsumptionRate  * Time.deltaTime);
        }

        #endregion

        // ─────────────────────────────────────────────────────────────────────
        #region Movement

        private void Drive()
        {
            bool forward  = _info.KeysHeld[KEY_FORWARD];
            bool backward = _info.KeysHeld[KEY_BACK];
            bool right    = _info.KeysHeld[KEY_RIGHT];
            bool left     = _info.KeysHeld[KEY_LEFT];
            bool boosting = _info.KeysHeld[KEY_BOOST];

            float speed = _info.Speed * Time.deltaTime;
            if (boosting) speed *= _info.BoostMultiplier;

            // ── Forward / Backward ──────────────────────────────────────────
            if (forward)
            {
                transform.Translate(Vector3.forward * Time.deltaTime* speed, Space.Self);
                _info.Momentum += Time.deltaTime * speed;
                SpinWheels(1f);
                audio.RunEngine();
            }

            if (backward)
            {
                transform.Translate(Vector3.back * Time.deltaTime * speed, Space.Self);
                _info.Momentum -= Time.deltaTime * speed;
                SpinWheels(-1f); audio.RunEngine();
            }

            // ── Steering ────────────────────────────────────────────────────
            if (right)
            {
                _info.SteerAngle = Mathf.Max(-_info.MaxSteerAngle,
                    _info.SteerAngle - _info.SteerStep);

                // Rotate body only when moving (momentum ≠ 0) or pressing drive
                if (forward || backward || Mathf.Abs(_info.Momentum) > 0.001f)
                    transform.Rotate(Vector3.up * _info.SteerStep, Space.Self);

                SteerFrontWheels();
            }
            else if (left)
            {
                _info.SteerAngle = Mathf.Min(_info.MaxSteerAngle,
                    _info.SteerAngle + _info.SteerStep);
                audio.RunEngine();
                if (forward || backward || Mathf.Abs(_info.Momentum) > 0.001f)
                    transform.Rotate(Vector3.down * _info.SteerStep, Space.Self);
                audio.RunEngine();
                SteerFrontWheels();
            }
            else
            {
                // Auto-centre the steering when no key held
                _info.SteerAngle = Mathf.MoveTowards(
                    _info.SteerAngle, 0f, _info.SteerStep * Time.deltaTime * 60f);
                SteerFrontWheels();
                if (audio.EngineSound.isPlaying == false)
                {
                    audio.RunEngine();
                }
            }
        }

        private void ApplyMomentum()
        {
            if (Mathf.Abs(_info.Momentum) < 0.0001f)
            {
                _info.Momentum = 0f;
                return;
            }

            float drift = _info.Momentum * Time.deltaTime;
            transform.Translate(
                (_info.Momentum > 0 ? Vector3.forward : Vector3.back) * Mathf.Abs(drift),
                Space.Self);

            // Decay toward zero
            _info.Momentum = Mathf.MoveTowards(
                _info.Momentum, 0f, _info.MomentumDecay * Time.deltaTime);
        }

        #endregion

        // ─────────────────────────────────────────────────────────────────────
        #region Wheel animation

        /// <summary>Rolls all wheels forward (direction = 1) or backward (–1).</summary>
        private void SpinWheels(float direction)
        {
            float angle = _info.Speed * direction;

            foreach (var w in _info.WheelsRear)
                w.Rotate(Vector3.right * angle, Space.Self);

            foreach (var w in _info.WheelsFront)
                w.Rotate(Vector3.right * angle, Space.Self);
        }

        /// <summary>Applies the current steer angle to front wheels (Y-axis only).</summary>
        private void SteerFrontWheels()
        {
            var euler = new Vector3(0f, _info.SteerAngle, 0f);
            foreach (var w in _info.WheelsFront)
            {
                var r = w.localEulerAngles;
                w.localEulerAngles = new Vector3(r.x, _info.SteerAngle, r.z);
            }
        }

        #endregion
    }

    // ── Serialisable keybinding save format ───────────────────────────────────
    [System.Serializable]
    internal class SavedControls
    {
        public KeyCode[] Keys;
    }
}
