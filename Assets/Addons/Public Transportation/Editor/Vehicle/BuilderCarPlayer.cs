using UnityEditor;
using UnityEngine;
using Assets.PublicTransportation.Scripts.Info;
using Assets.PublicTransportation.Scripts.Cars;

namespace Assets.Public_Transportation.Editor.Vehicle
{
    /// <summary>
    /// Custom editor window for attaching and configuring a CarPlayer on a vehicle GameObject.
    /// Open via  Engine ▸ Public Transportation ▸ Vehicle ▸ Builder Car Player
    /// </summary>
    public class BuilderCarPlayer : EditorWindow
    {
        // ── Fields ────────────────────────────────────────────────────────────
        private GameObject _vehicle;

        // Engine
        private bool  _engineOn;
        private float _fuel                = 100f;
        private float _fuelConsumptionRate = 0.001f;
        private float _oil                 = 100f;
        private float _oilConsumptionRate  = 0.001f;

        // Driving
        private float _speed           = 5F;
        private float _boostMultiplier = 2f;
        private float _momentumDecay   = 1f;

        // Steering
        private float _steerStep      = 1f;
        private float _maxSteerAngle  = 50f;

        // Lights
        private bool _lightsOn;

        // Controls
        private string      _controlsFilePath = string.Empty;

        // Wheels — stored as arrays for display in the custom editor
        private Transform[] _wheelsRear  = System.Array.Empty<Transform>();
        private Transform[] _wheelsFront = System.Array.Empty<Transform>();

        // Scroll position for the whole window
        private Vector2 _scroll;

 
        private static void Open() =>
            GetWindow<BuilderCarPlayer>("Builder Car Player");

        // ── GUI ───────────────────────────────────────────────────────────────
        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawVehicleField();
            EditorGUILayout.Space(4);
            DrawEngineSection();
            DrawDrivingSection();
            DrawSteeringSection();
            DrawLightsSection();
            DrawControlsSection();
            DrawWheelsSection();

            EditorGUILayout.Space(8);
            DrawCreateButton();

            EditorGUILayout.EndScrollView();
        }

        // ── Sections ──────────────────────────────────────────────────────────

        private void DrawVehicleField()
        {
            EditorGUILayout.LabelField("Target", EditorStyles.boldLabel);
            _vehicle = (GameObject)EditorGUILayout.ObjectField(
                "Vehicle", _vehicle, typeof(GameObject), allowSceneObjects: true);

            if (_vehicle == null)
                EditorGUILayout.HelpBox("Assign a Vehicle GameObject to continue.", MessageType.Info);
        }

        private void DrawEngineSection()
        {
            EditorGUILayout.LabelField("Engine", EditorStyles.boldLabel);
            _engineOn            = EditorGUILayout.Toggle("Engine On",              _engineOn);
            _fuel                = EditorGUILayout.Slider("Fuel",                   _fuel, 0f, 100f);
            _fuelConsumptionRate = EditorGUILayout.FloatField("Fuel Consumption Rate", _fuelConsumptionRate);
            _oil                 = EditorGUILayout.Slider("Oil",                    _oil, 0f, 100f);
            _oilConsumptionRate  = EditorGUILayout.FloatField("Oil Consumption Rate",  _oilConsumptionRate);
            EditorGUILayout.Space(4);
        }

        private void DrawDrivingSection()
        {
            EditorGUILayout.LabelField("Driving", EditorStyles.boldLabel);
            _speed           = EditorGUILayout.Slider("Speed",            _speed,           0f, 100f);
            _boostMultiplier = EditorGUILayout.Slider("Boost Multiplier", _boostMultiplier, 1f, 5f);
            _momentumDecay   = EditorGUILayout.FloatField("Momentum Decay", _momentumDecay);
            EditorGUILayout.Space(4);
        }

        private void DrawSteeringSection()
        {
            EditorGUILayout.LabelField("Steering", EditorStyles.boldLabel);
            _steerStep     = EditorGUILayout.Slider("Steer Step",       _steerStep,     0f, 5f);
            _maxSteerAngle = EditorGUILayout.Slider("Max Steer Angle",  _maxSteerAngle, 0f, 90f);
            EditorGUILayout.Space(4);
        }

        private void DrawLightsSection()
        {
            EditorGUILayout.LabelField("Lights", EditorStyles.boldLabel);
            _lightsOn = EditorGUILayout.Toggle("Lights On", _lightsOn);
            EditorGUILayout.Space(4);
        }

        private void DrawControlsSection()
        {
            EditorGUILayout.LabelField("Controls", EditorStyles.boldLabel);
            _controlsFilePath = EditorGUILayout.TextField("Controls File Path", _controlsFilePath);
            EditorGUILayout.HelpBox(
                "Leave blank to use default keybindings (Z/S/D/Q/Space/L).",
                MessageType.None);
            EditorGUILayout.Space(4);
        }

        private void DrawWheelsSection()
        {
            EditorGUILayout.LabelField("Wheels", EditorStyles.boldLabel);
            DrawTransformArray("Rear Wheels",  ref _wheelsRear);
            DrawTransformArray("Front Wheels", ref _wheelsFront);
            EditorGUILayout.Space(4);
        }

        /// <summary>Draws a resizable array of Transform fields.</summary>
        private void DrawTransformArray(string label, ref Transform[] array)
        {
            int count = EditorGUILayout.IntField(label + " Count", array.Length);
            count = Mathf.Max(0, count);

            if (count != array.Length)
                System.Array.Resize(ref array, count);

            EditorGUI.indentLevel++;
            for (int i = 0; i < array.Length; i++)
                array[i] = (Transform)EditorGUILayout.ObjectField(
                    $"  [{i}]", array[i], typeof(Transform), allowSceneObjects: true);
            EditorGUI.indentLevel--;
        }

        private void DrawCreateButton()
        {
            GUI.enabled = _vehicle != null;

            if (GUILayout.Button("Create / Update Car Player", GUILayout.Height(32)))
                CreateOrUpdateComponents();

            GUI.enabled = true;
        }

        // ── Component creation ────────────────────────────────────────────────

        private void CreateOrUpdateComponents()
        {
            Undo.RegisterFullObjectHierarchyUndo(_vehicle, "Build Car Player");

            // CarInfo
            var info = _vehicle.GetComponent<Info>()
                    ?? Undo.AddComponent<Info>(_vehicle);

            info.EngineOn            = _engineOn;
            info.Fuel                = _fuel;
            info.FuelConsumptionRate = _fuelConsumptionRate;
            info.Oil                 = _oil;
            info.OilConsumptionRate  = _oilConsumptionRate;
            info.Speed               = _speed;
            info.BoostMultiplier     = _boostMultiplier;
            info.MomentumDecay       = _momentumDecay;
            info.SteerStep           = _steerStep;
            info.MaxSteerAngle       = _maxSteerAngle;
            info.LightsOn            = _lightsOn;
            info.ControlsFilePath    = _controlsFilePath;
            info.WheelsRear          = _wheelsRear;
            info.WheelsFront         = _wheelsFront;

            // CarPlayer
            if (_vehicle.GetComponent<CarPlayer>() == null)
                Undo.AddComponent<CarPlayer>(_vehicle);

            EditorUtility.SetDirty(_vehicle);
            Debug.Log($"[BuilderCarPlayer] Components applied to '{_vehicle.name}'.");
        }
    }
}
