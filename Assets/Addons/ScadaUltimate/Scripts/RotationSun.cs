using Assets.Scripts.Sources;
using System.Collections;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
 
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.ScadaUltimate.Scripts
{
    public class RotationSun : MonoBehaviour
    {
        [Header("Rotation Sun")]
        public float SpeedRotation;
        public float Rotation;
        [Header("Week System")]
        public bool Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday;
        [Header("World System")]
        public float Hour;
        public float Minute;
        public float Seconds;
        public int Day;
        public int Month;
        [Header("Yours System")]
        public float Years;
        [Header("Object Light")]
        public Object Sun, Moon;
        [Header("Fact System")]
        public int MaxHour = 24;
        public int MaxMin = 60;
        public int MaxSec = 60;
        public int MaxDay = 30;
        public int MaxMonth = 12;
        public int MaxYear = 3000;
        public float MaxRotation = 360;
        //Valid Is Respwan;
        [Header("Valid Item Is Respwan")]
        public bool IsRespwan;
        [Header("Sun On World")]
        public GameObject LightWorld;
        public Exposure Exposure;
        public VolumeProfile Volume;
        [Header("File Save Data Rotation")]
        public string Files;
        //Create Logic World
        private void Start()
        {
            var Source = new SourceFile();
            Files = $@"{Source.Folder}\RotationWORLD.json";
            Import();
        }
        private void Update()
        {
            Getexposure();
            _RotationSun();
            _DaySystem();
            _MonthSystem();
            _YearsSystem();
            RespwanItemWorld();
            _Rotation();
            Save();
        }
        void Getexposure()
        {
            Volume.TryGet<Exposure>(out Exposure);
        }
        void _RotationSun()
        {
            if(Rotation == MaxRotation || Rotation > MaxRotation)
            {
                if (Monday == true)
                {
                    Tuesday = true;
                    Rotation = 0;
                    Monday = false;
                }
                else
                {
                    if (Tuesday == true)
                    {
                        Wednesday = true;
                        Rotation = 0;
                        Tuesday = false;
                    }
                    else
                    {
                        if (Wednesday == true)
                        {
                            Thursday = true;
                            Rotation = 0;
                            Wednesday = false;
                        }
                        else
                        {
                            if (Thursday == true)
                            {
                                Friday = true;
                                Rotation = 0;
                                Thursday = false;
                            }
                            else
                            {
                                if (Friday == true)
                                {
                                    Saturday = true;
                                    Rotation = 0;
                                    Friday = false;
                                }
                                else
                                {
                                    if (Saturday == true)
                                    {
                                        Monday = true;
                                        Rotation = 0;
                                        Saturday = false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                Rotation += SpeedRotation;
            }
        }
        void _DaySystem()
        {
            if(Hour == MaxHour || Hour > MaxHour)
            {
                Day += 1;
                Hour = 0;
            }
            else
            {
                if (Minute == MaxMin || Minute > MaxMin)
                {
                    Hour += 1;
                    Minute = 0;
                }
                else
                {
                    if (Seconds == MaxSec || Seconds > MaxSec)
                    {
                        Minute += 1;
                        Seconds = 0;
                    }
                    else
                    {
                        if(Day == MaxDay || Day > MaxDay)
                        {
                            Month += 1;
                            Day = 1;
                        }
                        else
                        {
                            Seconds += 1;
                        }
                    }
                }
            }
        }
        void _MonthSystem()
        {
            if(Month == MaxMonth || Month > MaxMonth)
            {
                Years += 1;
            }

        }
        void _YearsSystem()
        {
            if(Years == MaxYear || Years>MaxYear)
            {
                var Source = GameObject.FindObjectsOfType<GameObject>();
                int a;
                int b = Source.Length;
                for(a = 0; a < b; a++)
                {
                    Destroy(Source[a]);
                }
                Years = 1000;
            }
        }
        //Create Object
        void RespwanItemWorld()
        {
                // Night time (after 6 PM or before 8 AM)
                if (Hour > 18 || Hour < 8)
                {
                    if (!IsRespwan) // Only spawn moon if not already spawned
                    {
                        // Destroy sun if it exists
                        GameObject sunObj = GameObject.Find(Sun.name);
                        if (sunObj != null)
                            Destroy(sunObj);
                    Exposure.active = true;
                    Exposure.fixedExposure = new FloatParameter(-5, true);

                        // Spawn moon
                        GameObject obj = Instantiate(Moon) as GameObject;
                        obj.name = Moon.name;
                        LightWorld = obj;
                        IsRespwan = true;
                    }
                }
                // Day time (8 AM or later, but before 6 PM)
                else if (Hour >= 8 && Hour <= 18)
                {
                    if (IsRespwan) // Only spawn sun if moon is currently active
                    {
                        // Destroy moon if it exists
                        GameObject moonObj = GameObject.Find(Moon.name);
                        if (moonObj != null)
                            Destroy(moonObj);

                    Exposure.active = false;

                        // Spawn sun
                        GameObject obj = Instantiate(Sun) as GameObject;
                        obj.name = Sun.name;
                        LightWorld = obj;
                        IsRespwan = false;
                    }
               }
        }
        //Rotation object
        void _Rotation()
        {
            LightWorld.transform.rotation = Quaternion.Euler(0,Rotation,0);
        }
        void Save()
        {
            var Data = new Sun();
            Data.Rotation = Rotation;
            Data.Monday = Monday;
            Data.Thursday = Thursday;
            Data.Wednesday = Wednesday;
            Data.Thursday = Thursday;
            Data.Friday = Friday;
            Data.Saturday = Saturday;
            Data.Sunday = Sunday;
            Data.Hour=Hour;
            Data.Minute = Minute;
            Data.Seconds = Seconds;
            Data.Day = Day;
            Data.Month = Month;
            Data.Years = Years;
            var JsonData = JsonUtility.ToJson(Data);
            File.WriteAllText(Files, JsonData);
        }
        void Import()
        {
            if (File.Exists(Files))
            {
                var read = File.ReadAllText(Files);
                var ReadData = JsonUtility.FromJson<Sun>(read);
                Rotation = ReadData.Rotation;
                Monday = ReadData.Monday;
                Tuesday = ReadData.Thursday;
                Wednesday = ReadData.Wednesday;
                Thursday = ReadData.Thursday;
                Friday = ReadData.Friday;
                Saturday = ReadData.Saturday;
                Sunday = ReadData.Sunday;
                Hour = ReadData.Hour;
                Minute = ReadData.Minute;
                Seconds = ReadData.Seconds;
                Day = ReadData.Day;
                Month = ReadData.Month;
                Years = ReadData.Years;
            }
        }
    }
}
public class Sun
{
    public float Rotation;
    public bool Monday , 
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday;
    public float Hour;
    public float Minute;
    public float Seconds;
    public int Day;
    public int Month;
    public float Years;
}