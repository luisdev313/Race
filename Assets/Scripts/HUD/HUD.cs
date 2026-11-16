using Assets.Public_Transportation.Scripts.Bike;
using Assets.PublicTransportation.Scripts.Cars;
using Assets.PublicTransportation.Scripts.Info;
using Assets.Scripts.Nitro;
using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.HUD
{
    public class HUD : MonoBehaviour
    {
        [Header("HUD Settings")]
        [Range(0, 600)]
        public int TopSpeed;
        public TMPro.TextMeshProUGUI SpeedText;
        public Image SpeedBar;
        Info info;
        [Header("Nitro Settings")]
        public Image NitroBar;
        Nitro.Nitro _Nitro;
        public float NitroDeleteValue = 0.005f;
        [Range(0f, 1f)]
        [Tooltip("After the bar runs empty, nitro is locked until the bar refills to this level.")]
        public float NitroReadyAt = 1f;
        [Header("Timer Settings")]
        public GameObject[] ObjectsTimer;
        public bool RespwanTimerObject;
        public TMPro.TextMeshProUGUI TimeText;
        public TMPro.TextMeshProUGUI AddTimeText;
        [Header("Lap Settings")]
        public TMPro.TextMeshProUGUI LapText;
        public TMPro.TextMeshProUGUI AddLapText;
        [Header("Position Settings")]
        public TMPro.TextMeshProUGUI PositionText;
        public TMPro.TextMeshProUGUI AddPositionText;
        

        private void Start()
        {
            info = GameObject.FindObjectOfType<Info>();
            this._Nitro = GameObject.FindObjectOfType<Nitro.Nitro>();
            GetSpeed();
            _RespwanTimerObject();
            SpeedBar.fillAmount = 0f;
            Destroy(GameObject.Find("CameraHud"));
            if (_Nitro != null && NitroBar != null)
                _Nitro.NitroFull = NitroBar.fillAmount >= NitroReadyAt;
      
        }
        private void Update()
        {
            Speed();
            UpdateNitro();
            TimerMove();
        }
        void Speed()
        {
            if (info.EngineOn == true)
            {
                info.KeysHeld[0] = Input.GetKey(info.Keys[0]);
                info.KeysHeld[1] = Input.GetKey(info.Keys[1]);
                if (info.KeysHeld[0])
                {
                    TopSpeed += 1;
                    GetSpeed(); AddSpeedBar();
                }
                else
                {
                    if (info.KeysHeld[1])
                    {
                        TopSpeed -= 1;
                        GetSpeed(); DeleteSpeedBar();
                    }
                    else
                    {
                        var Z = Input.GetKey(KeyCode.Z); var S = Input.GetKey(KeyCode.S);
                        if (Z)
                        {
                            TopSpeed += 1;
                            GetSpeed(); AddSpeedBar();
                        }
                        else
                        {
                            if (S)
                            {
                                TopSpeed -= 1;
                                GetSpeed(); DeleteSpeedBar();
                            }
                            else
                            {
                                if (TopSpeed > 0)
                                {
                                    TopSpeed -= 1;
                                    GetSpeed(); DeleteSpeedBar();
                                }

                            }
                        }
                    }
                }
            }

        }
        void GetSpeed()
        {
            if (TopSpeed > -1 && TopSpeed < 600)
            {
                var op = TopSpeed * 1 / 600;
                SpeedText.text = $"{TopSpeed}";
            }

        }
        void AddSpeedBar()
        {
            SpeedBar.fillAmount += 0.005f;
        }
        void DeleteSpeedBar()
        {
            SpeedBar.fillAmount -= 0.005f;
        }

        // NitroFull means "nitro is ready". Drain the bar only while nitro is
        // really firing, otherwise recharge it.
        void UpdateNitro()
        {
            if (_Nitro == null || NitroBar == null) return;

            bool firing = _Nitro.NitroFull && _Nitro.IsNitroKeyHeld;

            if (firing)
            {
                NitroBar.fillAmount -= NitroDeleteValue;

                if (NitroBar.fillAmount <= 0f)
                    _Nitro.NitroFull = false;      // empty: locked until refilled
            }
            else
            {
                NitroBar.fillAmount += NitroDeleteValue;

                if (!_Nitro.NitroFull && NitroBar.fillAmount >= NitroReadyAt)
                    _Nitro.NitroFull = true;       // refilled: ready again
            }
        }
        void _RespwanTimerObject()
        {
            if(RespwanTimerObject== true)
            {
                foreach (var item in ObjectsTimer)
                {
                    item.SetActive(true);
                }
               
            }
        }
        void TimerMove()
        {
            int Hour = int.Parse(TimeText.text.Split(':')[0]);
            int Minute = int.Parse(TimeText.text.Split(':')[1]);
            int Second = int.Parse(TimeText.text.Split(':')[2]);
            if (Hour == 0 && Minute == 0 && Second == 0 && Hour < 0 && Minute < 0 && Second  < 0)
            {
                Debug.Log("We are Failed On Race");
                Destroy(GameObject.FindObjectOfType<CarPlayer>());
                Destroy(GameObject.FindObjectOfType<CinemachineCamera>());
            }
            else
            {
                if (Second < 0)
                {
                    Minute -= 1;
                    Second = 60;
                }
                else
                {
                    if (Minute <  0)
                    {
                        Hour -= 1;
                        Minute = 60;
                    }
                    else
                    {
                        Second -= 1;
                        
                    }
                }
                TimeText.text = $"{Hour}:{Minute}:{Second}";
            }
        
        }
        public void TimeAdd(int Hours, int Minutes, int Seconds)
        {
            AddTimeText.GetComponent<Animator>().Play("ADD Time");
            if (Hours == 0)
            {
                TimeText.text = $"0:{Minutes}:{Seconds}";
                AddTimeText.text = $"+0:{Minutes}:{Seconds}";
                AddTimeText.color = Color.darkGreen;
            }
            else
            {
                if (Minutes == 0)
                {
                    TimeText.text = $"0:0:{Seconds}";
                    AddTimeText.text = $"+0:0:{Seconds}";
                    AddTimeText.color = Color.darkGreen;
                }
                else
                {
                    if (Seconds == 0)
                    {
                        TimeText.text = $"0:0:0";
                        AddTimeText.text = $"+0:0:0";
                        AddTimeText.color = Color.darkGreen;
                    }
                    else
                    {
                        TimeText.text = $"{Hours}:{Minutes}:{Seconds}";
                        AddTimeText.text = $"+{Hours}:{Minutes}:{Seconds}";
                        AddTimeText.color = Color.darkGreen;
                    }
                }
            }
        }
        public void TimeDelete(int Hours, int Minutes, int Seconds)
        {
            TimeText.text = $"{Hours}:{Minutes}:{Seconds}";
            AddTimeText.text = $"-{Hours}:{Minutes}:{Seconds}";
            AddTimeText.color = Color.darkRed;
        }
 
        public void LapTextAdd(int Lap,int maxLaps)
        {
            LapText.text = $"{Lap}";
            AddLapText.text = $"{maxLaps}";
        }
        public void LapTextDelete(int Lap, int maxLaps)
        {
            LapText.text = $"{Lap}";
            AddLapText.text = $"{maxLaps}";
        }
 
        public void PositionAdd(int Position, int maxPosition)
        {
            PositionText.text = $"{Position}";
            AddPositionText.text = $"{maxPosition}";
        }   
        public void PositionDelete(int Position, int maxPosition)
        {
            PositionText.text = $"{Position}";
            AddPositionText.text = $"{maxPosition}";
        }
    }
}