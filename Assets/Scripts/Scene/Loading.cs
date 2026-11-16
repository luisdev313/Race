using System.Collections;
using Assets.ScadaUltimate.Scripts;
using Assets.ScadaUltimate.Scripts.World;
using Assets.Scripts.Race;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace Assets.Scripts.Scene
{
    public class Loading : MonoBehaviour
    {
        [Header("Data Race")]
        public RaceBluePrint raceBluePrint;

        [Header("Loading Data")]
        public Image Race;
        public TMPro.TextMeshProUGUI PageName;
        public TMPro.TextMeshProUGUI Lap;
        public TMPro.TextMeshProUGUI Drivers;
        public TMPro.TextMeshProUGUI Weather;
        public TMPro.TextMeshProUGUI Length;
        public TMPro.TextMeshProUGUI BuildVersion;
        public TMPro.TextMeshProUGUI TitleTip;
        public TMPro.TextMeshProUGUI ContentTip;
        public TMPro.TextMeshProUGUI LoadingContent;
        public TMPro.TextMeshProUGUI LoadingText;
        public Image LoadingBar;

        [Header("Data Respwan")]
        public GameObject[] CameraPlayer;
        public GameObject Graphics;
        public GameObject ThisFrom;

        private const float BarMaxWidth = 2280f;
        private const float BarHeight = 14.47266f;

        private float targetProgress;     // 0..1, set by the loading steps
        private float displayedProgress;  // 0..1, what the bar currently shows
        private bool loadFinished;
        private bool closed;

        private bool hasWeather;
        private VolumetricClouds.CloudPresets cloudPreset = VolumetricClouds.CloudPresets.Cloudy;

        private static readonly string[] Tips = new string[]
        {
            "Master braking points by testing at high speed to avoid understeer or oversteer.",
            "Use off-road shortcuts when the track allows — they save time even with some risk.",
            "Manage tire wear early; replace tires before grip drops significantly during races.",
            "Start each lap faster than others to build momentum and gain track position.",
            "Learn track limits carefully — going too wide causes penalties or spin-outs.",
            "Maintain a consistent racing line for optimal speed through corners.",
            "Use DRS (Drag Reduction System) strategically on straights after activation zones.",
            "Adjust driving style based on weather; reduce speed in wet conditions to prevent sliding.",
            "Keep your head out of the HUD when possible to better judge positions and hazards.",
            "Balance your gear shifts carefully — avoid high-rev redlining unnecessarily.",
            "Stay calm during incidents; recover quickly with clean technique and throttle control.",
            "Practice in training mode to memorize braking, apex points, and track layout.",
            "Use anti-lag mode wisely — it helps keep engine warm but increases wear.",
            "Avoid collision damage unless necessary; repairs slow you down significantly.",
            "Adjust steering sensitivity to suit your preferred cornering style for better control.",
            "Stay aware of traffic ahead and behind; anticipate braking zones early.",
            "Use boost systems only in passing or overtaking situations for maximum efficiency.",
            "Maintain momentum through corners by minimizing unnecessary throttle lifts.",
            "Keep your engine warm to prevent cold-start penalties on long races.",
            "Check fuel consumption and pit stop timing to stay competitive mid-race.",
            "Avoid aggressive driving that leads to collisions; consistency wins championships.",
            "Use telemetry data to refine lap times after each session.",
            "Learn from other racers' lines and mistakes to improve your own technique.",
            "Keep engine in optimal RPM range for power delivery and fuel efficiency.",
            "Practice smooth steering input to maintain traction during tight turns.",
            "Brake late but commit hard to the corner apex for maximum exit speed.",
            "Don't lift off throttle unnecessarily mid-corner to preserve momentum.",
            "Shift gears before revs get too high or drop too low in powerband.",
            "Use clutch control during tight shifts if available in manual transmission.",
            "Watch your tire temperature indicators carefully for degradation signs.",
            "Adjust suspension settings for different track surfaces and grip levels.",
            "Lower the rear wing in slow corners to improve cornering speed.",
            "Increase downforce on high-speed tracks for better stability at speed.",
            "Pit earlier if you are struggling with tire degradation compared to rivals.",
            "Use full tank strategy only if refueling costs are low during the race.",
            "Draft behind other cars to save fuel in long straights effectively.",
            "Leave enough space between your car and others when braking hard.",
            "Avoid the center of the track unless there is a safe shortcut option.",
            "Recognize when to overtake on inside or outside lines safely without contact.",
            "Know where the DRS activation zones are located precisely for usage.",
            "Use rain tires immediately after it starts raining to prevent aquaplaning.",
            "Avoid spinning out by easing off the throttle in wet conditions heavily.",
            "Scan the mirrors for cars approaching from behind constantly while racing.",
            "Plan your pit stop window around track position changes and fuel levels.",
            "Repair damage quickly to regain lost speed after hitting a barrier or wall.",
            "Upgrade engine power before handling packages usually first in upgrades.",
            "Prioritize weight reduction over minor horsepower gains for acceleration.",
            "Check tire compound selection for the current session time of day.",
            "Brake later in qualifying than in endurance races to save fuel usage.",
            "Save nitrous or boost for final laps when you need a final push most.",
            "Start races conservatively to avoid immediate collisions at the start line.",
            "Use handbrake turns only if grip allows without losing traction control.",
            "Look through corners, not at your speedometer constantly for reference points.",
            "Enter the corner before the apex rather than hitting it directly at impact.",
            "Exit the corner with full throttle immediately after clearing the apex line.",
            "Monitor oil temperature to prevent engine overheating issues during long stints.",
            "Change brake discs when they show excessive wear patterns in testing.",
            "Upgrade differential settings for tighter vs wide corners for better traction.",
            "Use anti-lag only if you need immediate power off the line at start.",
            "Clean your windshield and mirrors before every lap start to clear fog.",
            "Learn track shortcuts via training mode to save time later in practice.",
            "Avoid drifting unless drift mechanics help with corner exit speed specifically.",
            "Maintain a steady rhythm rather than trying to be perfect every turn alone.",
            "Adjust camera angle for better visibility of obstacles ahead before turning.",
            "Use the boost bar strategically to catch up on final laps when needed.",
            "Practice smooth clutch release to prevent stall in manual modes specifically.",
            "Remember that fuel load affects weight handling significantly during acceleration.",
            "Don't panic when behind; push hard but stay controlled while falling behind.",
            "Use radio telemetry if available to ask for setup advice from team.",
            "Keep a consistent steering input rhythm throughout the entire lap distance.",
            "Learn where grass affects traction positively or negatively on track limits.",
            "Avoid kicking it in reverse before shifting gears forward during restarts.",
            "Monitor tire wear patterns specifically on inner edges of tires for wear.",
            "Balance your pit crew's work time to minimize stop duration effectively.",
            "Understand how aerodynamic drag at different speeds and manage accordingly.",
            "Use engine braking when shifting down in tight sections carefully controlled.",
            "Keep track position by managing gaps to the car ahead of you consistently.",
            "Avoid spinning wheels during acceleration on low grip surfaces like sand.",
            "Master the art of smooth gear changes for better fuel economy always.",
            "Recognize the signs of brake fade and adjust driving style immediately.",
            "Use cold tires carefully until they reach operating temperature in warmup.",
            "Don't ignore engine knocking sounds or error indicators during race mode.",
            "Optimize tire pressure settings based on ambient track temperature changes.",
            "Avoid aggressive cornering if your car is light in weight for stability.",
            "Use the pit wall view to understand race standings clearly while driving.",
            "Practice recovery drills after hitting the wall or barrier safely before race.",
            "Understand how downforce affects high-speed stability specifically on straights.",
            "Keep a safe distance when entering traffic zones on straights for safety.",
            "Avoid using DRS unnecessarily if you are already passing safely without it.",
            "Manage your fuel map to ensure enough for the last stint of racing.",
            "Consider changing tire compounds if the session length changes drastically.",
            "Use soft suspension settings for bumpy tracks or bumps on road surface.",
            "Hard suspension settings work best on smooth concrete surfaces always.",
            "Upgrade brakes before upgrading tires for better heat management during laps.",
            "Watch out for debris left by other cars during high speed incidents ahead.",
            "Utilize the trackside fueling options if available in simulation mode games.",
            "Plan your strategy based on rival car performance levels you are facing.",
            "Adjust steering weight to suit your controller or keyboard input method best.",
            "Keep your head outside the game window occasionally for immersion breaks.",
            "Review your race replay footage to identify specific mistakes made during laps."
        };

        private void Start()
        {
            if (raceBluePrint == null)
            {
                Debug.LogError("Loading: raceBluePrint is not assigned.", this);
                return;
            }

            GetData();
            ShowTip();
            StartCoroutine(LoadRace());
        }

        private void Update()
        {
            // Only change the tip on a key PRESS. The old code used GetKey, which fired every
            // frame while Space was held and re-ran the whole loading chain (spawning
            // graphics, cameras and cars again and again).
            if (SpacePressed())
            {
                ShowTip();
            }

            UpdateBar();
        }

        private static bool SpacePressed()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            // Unity 6 projects often use the new Input System only; UnityEngine.Input throws there.
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }

        // ---------------------------------------------------------------- UI data

        private void GetData()
        {
            Race.sprite = raceBluePrint.RacePicture;
            PageName.text = $"Loading Race - {raceBluePrint.NameRace}";

            Lap.text = raceBluePrint.Lap.ToString();
            Drivers.text = (raceBluePrint.Drivers.Length - 1).ToString();
            Length.text = raceBluePrint.Length.ToString();
            BuildVersion.text = $"Build {Application.version}";

            // Same priority as before: the last flag that is true wins.
            if (raceBluePrint.Sparse) { Weather.text = "Sparse"; cloudPreset = VolumetricClouds.CloudPresets.Sparse; hasWeather = true; }
            if (raceBluePrint.Cloudy) { Weather.text = "Cloudy"; cloudPreset = VolumetricClouds.CloudPresets.Cloudy; hasWeather = true; }
            if (raceBluePrint.Overcast) { Weather.text = "Overcast"; cloudPreset = VolumetricClouds.CloudPresets.Overcast; hasWeather = true; }
            if (raceBluePrint.Stormy) { Weather.text = "Stormy"; cloudPreset = VolumetricClouds.CloudPresets.Stormy; hasWeather = true; }
        }

        public void ShowTip()
        {
            int index = Random.Range(0, Tips.Length);
            TitleTip.text = $"Tip {index + 1}";
            ContentTip.text = Tips[index];
        }

        // ---------------------------------------------------------------- loading steps

        private void SetStep(float progress, string message)
        {
            targetProgress = progress;
            LoadingText.text = message;
        }

        private IEnumerator LoadRace()
        {
            // 1. Graphics (sun / lighting / volume)
            SetStep(0.05f, $"Loading Graphics {Graphics.name}");
            var graphic = Instantiate(Graphics);
            graphic.name = Graphics.name;
            var sun = graphic.GetComponent<RotationSun>();
            if (sun != null) sun.Hour = raceBluePrint.Hours;
            else Debug.LogWarning("Loading: Graphics prefab has no RotationSun component.", this);
            yield return null;

            // 2. Cameras
            for (int i = 0; i < CameraPlayer.Length; i++)
            {
                if (CameraPlayer[i] == null) continue;
                var cam = Instantiate(CameraPlayer[i]);
                cam.name = CameraPlayer[i].name;
                SetStep(0.10f, $"Loading Camera {cam.name}");
                yield return null;
            }

            // 3. Race map
            foreach (var raceMap in raceBluePrint.Race)
            {
                if (raceMap == null) continue;
                var obj = Instantiate(raceMap) as GameObject;
                if (obj == null) continue;
                obj.name = raceMap.name;
                SetStep(0.20f, $"Loading Race {obj.name}");
                yield return null;
            }

            // 4. Drivers — ONE car per driver, each on its own spawn point.
            // (The old nested loop spawned every driver on every spawn point.)
            var drivers = raceBluePrint.Drivers;
            var spawns = raceBluePrint.RespwanCar;
            if (spawns.Length < drivers.Length)
            {
                Debug.LogWarning($"Loading: {drivers.Length} drivers but only {spawns.Length} spawn points.", this);
            }

            for (int i = 0; i < drivers.Length && i < spawns.Length; i++)
            {
                var car = Instantiate(drivers[i]) as GameObject;
                if (car == null) continue;
                var spawn = spawns[i].transform;
                car.name = drivers[i].name;
                car.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
                car.transform.localScale = spawn.localScale;

                SetStep(Mathf.Lerp(0.30f, 0.50f, (i + 1f) / drivers.Length), $"Loading Drivers {car.name}");
                yield return null;
            }

            // Let Awake/Start of everything we just spawned run before we look for it.
            yield return null;
            yield return null;

            // 5. Clouds
            ApplyClouds();
            SetStep(0.75f, $"Loading Import Cloud {Weather.text}");
            yield return null;

            // 6. HUD
            ApplyHud();
            SetStep(1f, "Loading Set Data Lap and Drivers");
            loadFinished = true;
        }

        private void ApplyClouds()
        {
            if (!hasWeather) return;

            var world = FindFirstObjectByType<ObjectRespwanOnWorld>();
            if (world == null)
            {
                Debug.LogWarning("Loading: ObjectRespwanOnWorld not found in the scene.", this);
                return;
            }

            var source = world.Graphics as GameObject;
            var volume = source != null ? source.GetComponent<Volume>() : null;
            if (volume == null || volume.profile == null)
            {
                Debug.LogWarning("Loading: no Volume/profile on ObjectRespwanOnWorld.Graphics.", this);
                return;
            }

            // volume.profile = runtime instance (sharedProfile would edit the asset on disk).
            if (!volume.profile.TryGet(out VolumetricClouds cloud))
            {
                Debug.LogWarning("Loading: Volume profile has no Volumetric Clouds override. Add it to the profile.", this);
                return;
            }

            // In this HDRP version cloudPreset is a plain enum (not a VolumeParameter), so assign it directly.
            // Presets only take effect when "Cloud Control" is set to Simple on the Volumetric Clouds override.
            cloud.cloudPreset = cloudPreset;
        }

        private void ApplyHud()
        {
            var hud = FindFirstObjectByType<HUD.HUD>();
            if (hud == null)
            {
                Debug.LogWarning("Loading: HUD not found in the scene.", this);
                return;
            }

            hud.AddLapText.text = Lap.text;
            hud.AddPositionText.text = Drivers.text;
         
        }

        // ---------------------------------------------------------------- loading bar

        private void UpdateBar()
        {
            displayedProgress = Mathf.MoveTowards(displayedProgress, targetProgress, Time.deltaTime * 0.8f);

            LoadingContent.text = $"{Mathf.RoundToInt(displayedProgress * 100f)}%";
            LoadingBar.rectTransform.sizeDelta = new Vector2(displayedProgress * BarMaxWidth, BarHeight);
        
            if (loadFinished && !closed && displayedProgress >= 1f)
            {
                closed = true;
                Cars();
                Destroy(ThisFrom);
            }
        }
        void Cars()
        {
            int a;
            int b = raceBluePrint.Drivers.Length;
            for (a = 0; a < b; a++)
            {
                var obj = Instantiate(raceBluePrint.Drivers[a]) as GameObject;
                obj.name = $"Driver_{raceBluePrint.Drivers[a].name}";
            }
        }
    }
}