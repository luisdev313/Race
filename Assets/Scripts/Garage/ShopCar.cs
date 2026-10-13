
using Assets.Scripts.CarBluePrint;
using Assets.Scripts.Nitro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Garage
{
    public class ShopCar : MonoBehaviour
    {
        [Header("Car")]
        public Object[] Car;

        [Header("Material Car Choose")]
        public Material materialCarChoose;
        public Sprite UICarChoose;

        [Header("Attach Car")]
        public Transform CarAttach;

        [Header("View Car")]
        public Image ViewCar;

        [Header("Color Car")]
        public Image[] ColorCar;

        [Header("PERFORMANCE Car")]
        public float TopSpeed;
        public float Acceleration;
        public float Braking;
        public float Handling;

        [Header("Performance Car Text")]
        public TMPro.TextMeshProUGUI _TopSpeed, _Acceleration, _Braking, _Handling;

        [Header("Name Car")]
        public string ClassName;
        public string NameCar;
        public TMPro.TextMeshProUGUI _ClassName;
        public TMPro.TextMeshProUGUI _NameCar;

        [Header("Price Car")]
        public TMPro.TextMeshProUGUI PriceCar;
        public float Price;

        [Header("Class Car")]
        public bool A;
        public bool B;
        public bool C;
        public bool D;

        public TMPro.TextMeshProUGUI RatingText;

        [Header("Number Car")]
        public TMPro.TextMeshProUGUI NumberCar;

        [Header("Form")]
        public GameObject Form;

        // Instance of the ViewCar material, created once so we never modify the shared asset.
        private Material _viewCarMaterial;
        [Header("bar Info Performance")]
        public RectTransform TopSpeedBar;  
        public RectTransform AccelerationBar;
        public RectTransform BrakingBar;
        public RectTransform HandlingBar;
        [Header("Pay Car")]
        public List<string> CarHavePlayer = new List<string>();
        public GameObject MoneyPlayer;
        [Header("Money")]
        public Object Money;
        private void Start()
        {
            MoneyPlayer = GameObject.FindObjectOfType<Money>().gameObject;
            // Give ViewCar its own material instance so SetTexture doesn't
            // leak into the shared material asset (and persist in the editor).
            if (ViewCar != null && ViewCar.material != null)
            {
                _viewCarMaterial = new Material(ViewCar.material);
                ViewCar.material = _viewCarMaterial;
            }

            GetCarsChoose();
            Performance();
            ClassRATING();
            RefreshNames();
            var obj = Instantiate(Money) as GameObject;
            obj.name = Money.name;
        }
       
        private void OnDestroy()
        {
            // Avoid leaking the runtime material instance.
            if (_viewCarMaterial != null)
            {
                Destroy(_viewCarMaterial);
            }
        }

        private void Update()
        {
            // UI text is now refreshed only when data changes (see ImageViewer),
            // not every frame. Update is kept for Inspector-driven edits of the
            // class flags / stats while testing in the editor.
            Performance();
            RefreshNames(); BarProgess();
            ClassRATING();
        }

        void RefreshNames()
        {
            if (_NameCar != null) _NameCar.text = NameCar;
            if (_ClassName != null) _ClassName.text = ClassName;
        }

        void GetCarsChoose()
        {
            if (Car == null || CarAttach == null) return;

            for (int i = 0; i < Car.Length; i++)
            {
                var dataSource = Car[i] as GameObject;
                if (dataSource == null)
                {
                    Debug.LogWarning($"[ShopCar] Car[{i}] is not a GameObject (or is null) - skipped.", this);
                    continue;
                }

                var dataCar = dataSource.GetComponent<BluePrintCars>();
                if (dataCar == null)
                {
                    Debug.LogWarning($"[ShopCar] Car[{i}] '{dataSource.name}' has no BluePrintCars component - skipped.", this);
                    continue;
                }

                // Background
                var backgroundImageCar = new GameObject($"Background Image Car {dataCar.name}");
                backgroundImageCar.transform.SetParent(CarAttach, false);
                var backgroundCarImage = backgroundImageCar.AddComponent<Image>();
                backgroundCarImage.rectTransform.sizeDelta = new Vector2(200, 100);
                backgroundCarImage.material = materialCarChoose;
                backgroundCarImage.sprite = UICarChoose;

                // Car image
                var imageCar = new GameObject($"Image Car {dataCar.name}");
                imageCar.transform.SetParent(backgroundImageCar.transform, false);
                var imageCarComponent = imageCar.AddComponent<Image>();
                imageCarComponent.rectTransform.sizeDelta = new Vector2(180, 80);
                imageCarComponent.sprite = dataCar.ImageCar;
                // The child image must not swallow clicks meant for the button.
                imageCarComponent.raycastTarget = false;

                // Button
                var btn = backgroundImageCar.AddComponent<Button>();

                // IMPORTANT: capture a per-iteration copy. Capturing the loop
                // variable directly would make every button report the last index.
                int carNumber = i + 1; // 1-based for display ("1/5" ... "5/5")
                btn.onClick.AddListener(() =>
                    ImageViewer(dataCar.ImageCar, dataCar, dataCar.PriceCar, dataCar.gameObject.name, carNumber));
            }
        }

        void ImageViewer(Sprite sprite, BluePrintCars mono, float priceCar, string fullNameCar, int numberCar)
        {
            if (sprite != null && ViewCar != null)
            {
                ViewCar.material.SetTexture("_ImageCar", sprite.texture);
                ViewCar.color = new Color32(255, 255, 255, 255);
            }

            foreach (var colorImage in ColorCar)
            {
                if (colorImage != null) ColorGeneratorForCar(colorImage);
            }

            mono.SetPerformance();

            // Format the price directly. The old float.Parse(x.ToString().Replace(".", ","))
            // depended on the user's culture and could throw FormatException or
            // return a wrong number (e.g. "1,5" -> 15 on some locales).
            PriceCar.text = $"{priceCar.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)}$";

            // Name format is "Name@Class". Guard against names without '@'.
            string[] parts = fullNameCar.Split('@');
            NameCar = parts[0];
            ClassName = parts.Length > 1 ? parts[1] : string.Empty;

            NumberCar.text = $"{numberCar}/{Car.Length}";
        }

        void ColorGeneratorForCar(Image image)
        {
            // Random.Range(int, int) max is exclusive, so 0..255 never produced 255.
            // Also removed the pointless byte.Parse(ToString()) round-trip.
            byte red = (byte)Random.Range(0, 256);
            byte green = (byte)Random.Range(0, 256);
            byte blue = (byte)Random.Range(0, 256);
            image.color = new Color32(red, green, blue, 255);
        }

        void Performance()
        {
            // Top speed is a distance per time; "KM/S" was almost certainly meant to be KM/H.
            if (_TopSpeed != null) _TopSpeed.text = $"{TopSpeed} KM/H";
            if (_Acceleration != null) _Acceleration.text = $"{Acceleration}s";
            if (_Braking != null) _Braking.text = $"{Braking} / 10";
            if (_Handling != null) _Handling.text = $"{Handling} / 10";
        }

        void ClassRATING()
        {
            if (RatingText == null) return;

            // Original used four independent ifs, so if several flags were ticked
            // the last one silently won. Use else-if with a clear priority (best class first)
            // and clear the text when none is set instead of showing stale data.
            if (A) RatingText.text = "A+";
            else if (B) RatingText.text = "B+";
            else if (C) RatingText.text = "C+";
            else if (D) RatingText.text = "D+";
            else RatingText.text = string.Empty;
        }

        public void Back()
        {
            Destroy(Form);
        }
        void BarProgess()
        {
            var topSpeed = Mathf.Clamp01(this.TopSpeed / 600) * 600;
            var Acceleration = Mathf.Clamp01(this.Acceleration / 0.1f) * 600;
            var Braking = Mathf.Clamp01(this.Braking / 10)  * 600;
            var Handling = Mathf.Clamp01(this.Handling / 10) * 600;
            TopSpeedBar.sizeDelta = new Vector2(topSpeed, 20);
            AccelerationBar.sizeDelta = new Vector2(float.Parse(Acceleration.ToString()), 20); ;
            BrakingBar.sizeDelta = new Vector2(Braking, 20); ;
            HandlingBar.sizeDelta = new Vector2(Handling, 20); ;
        }
        public void _PriceCar()
        {
            if (!CarHavePlayer.Contains(NameCar))
            {
                var money = MoneyPlayer.GetComponent<Money>();
                if (money == null || money._Money < Price) return; // not enough money

                money.DeleteMoney((float)Price);
                CarHavePlayer.Add(NameCar);
            }

            SpawnCar();
        }

        void SpawnCar()
        {
            int a;
            int b = Car.Length;
            for (a = 0; a < b; a++)
            {
                var Source = GameObject.FindObjectsOfType<BluePrintCars>();
                foreach(var CarBLUEpRINT in Source)
                {
                    Destroy(CarBLUEpRINT);
                }
                if (Car[a].name == $"{NameCar}@{ClassName}")
                {
                    var obj = (GameObject)Instantiate(Car[a]);
                    obj.name = Car[a].name;
                
                    var Scripts = obj.GetComponent<BluePrintCars>();
                    byte Red = byte.Parse(Random.Range(0, 255).ToString());
                    byte Green = byte.Parse(Random.Range(0, 255).ToString());
                    byte Blue = byte.Parse(Random.Range(0, 255).ToString());
                    byte Alpha = 255;
                    Scripts.CarColor = new Color32(Red,Green,Blue,Alpha);
                    Scripts._RespwanCar = true;
                }
            }
            Destroy(GameObject.FindObjectOfType<ManagerGarage>().Car);
            Destroy(Form);
            Destroy(GameObject.Find("UI HUD"));
            Destroy(GameObject.Find(Money.name));
        }
 
    }
}