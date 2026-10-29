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
        public Object[] CameraPlayer;
        public Object Graphics;
        public GameObject ThisFrom;
        private void Start()
        {
            GetData();
            Tip();
        }
        void GetData()
        {
            Race.sprite = raceBluePrint.RacePicture;
            PageName.text = $"Loading Race - {raceBluePrint.NameRace}";
 
            Lap.text = raceBluePrint.Lap.ToString();
            var Driver = raceBluePrint.Drivers.Length - 1;
            Drivers.text = Driver.ToString();
            Length.text = raceBluePrint.Length.ToString();
            BuildVersion.text = $"Build {Application.version}";
            if(raceBluePrint.Sparse == true)
            {
                Weather.text = "Sparse";
            }
            if (raceBluePrint.Cloudy == true)
            {
                Weather.text = "Cloudy";
            }
            if (raceBluePrint.Overcast == true)
            {
                Weather.text = "Overcast";
            }
            if (raceBluePrint.Stormy == true)
            {
                Weather.text = "Stormy";
            }
        }
        public void Tip()
        {
            string[] ContentTip = new string[]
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

            var RandomData = Random.Range(0, ContentTip.Length);
            TitleTip.text = $"Tip {RandomData}";
            this.ContentTip.text = ContentTip[RandomData].ToString();
            GetRespwan();
        }
        private void Update()
        {
            var Space = Input.GetKey(KeyCode.Space);
            if (Space)
            {
                Tip();
            }
            GetBarValue();
        }
        void GetRespwan()
        {
            var Graphic = Instantiate(Graphics) as GameObject;
            Graphics.name = Graphics.name;
            LoadingContent.text = "5%";
            LoadingText.text = $"Loading Graphics {Graphics.name}";
            int a;
            int b = CameraPlayer.Length;
            for(a= 0; a < b; a++)
            {
                var camera = Instantiate(CameraPlayer[a]) as GameObject;
                camera.name = CameraPlayer[a].name;
                LoadingContent.text = "10%";
                LoadingText.text = $"Loading Camera {camera.name}";
            }
            GetRace();
        }
        void GetRace()
        {
            foreach(var RaceMap in raceBluePrint.Race)
            {
                var obj = Instantiate(RaceMap) as GameObject;
                obj.name = RaceMap.name;
                LoadingContent.text = "20%";
                LoadingText.text = $"Loading Race {obj.name}";
            }
            foreach(var Car in raceBluePrint.Drivers)
            {
                foreach(var PositionCar in raceBluePrint.RespwanCar)
                {
                    var obj = Instantiate(Car) as GameObject;
                    obj.name = Car.name;
                    obj.transform.position = PositionCar.transform.position;
                    obj.transform.rotation = PositionCar.transform.rotation;
                    obj.transform.localScale = PositionCar.transform.localScale;
                    LoadingContent.text = "30%";
                    LoadingText.text = $"Loading Drivers {obj.name}";
                }

            }
            Clouds();
        }
        void Clouds()
        {
          
            var Source = GameObject.FindObjectOfType<ObjectRespwanOnWorld>().Graphics as GameObject;
            VolumetricClouds cloud;
            var Scripts = Source.GetComponent<Volume>().sharedProfile.TryGet<VolumetricClouds>(out cloud);
            if(raceBluePrint.Sparse == true)
            {
                cloud.cloudPreset = VolumetricClouds.CloudPresets.Sparse;

            }
            if (raceBluePrint.Cloudy == true)
            {
                cloud.cloudPreset = VolumetricClouds.CloudPresets.Cloudy;
            }
            if (raceBluePrint.Overcast == true)
            {
                cloud.cloudPreset = VolumetricClouds.CloudPresets.Overcast;
            }
            if (raceBluePrint.Stormy == true)
            {
                cloud.cloudPreset = VolumetricClouds.CloudPresets.Stormy;
            }
            LoadingContent.text = "50%";
            LoadingText.text = $"Loading Import  Cloud {Weather.text}";
            SetValueCar();
        }
        void SetValueCar()
        {
            var Source = GameObject.FindObjectOfType<HUD.HUD>();
            Source.AddLapText.text = Lap.text;
            Source.AddPositionText.text = Drivers.text;
            LoadingContent.text = "100%";
            LoadingText.text = $"Loading   Set Data Lap and Drivers";
        }
        void GetBarValue()
        {
            var op = int.Parse(LoadingContent.text.Replace("%",string.Empty)) * 2280 / 100;
            if(op == 2280)
            {
                Destroy(ThisFrom);
            }
            else
            {
                LoadingBar.rectTransform.sizeDelta = new Vector2(op, 14.47266f);
            }
        }
    }
}