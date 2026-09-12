using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Paint
{
    public class Paint : EditorWindow
    {
        [Header("Paint Options")]
        public bool Cars;
        public bool AirPlane;
        public bool Bike;
        public bool Boat;
        public bool UseGradient;
        public bool ApplyColorOnTexture;
        [Header("Material Options")]
        public static Shader[] Shaders;
        public Material[] materials;
        [Header("Texture Options")]
        public Texture[] MainTexture;
        [Header("Tags")]
        public string Main_Texture = "_main_Texture";
        [Header("Colors Options")]
        public Color32 Color;
        public Color32 Color1;
        public Color32 Color2;
        public Color32 Color3;
        public Color32 Color4;
        [Header("Object Options")]
        public GameObject _Car;
        public GameObject _AirPlane;
        public GameObject _Bike;
        public GameObject _Boat;
        [MenuItem("Engine/Public Transportation/Paint")]
        static void DoIt()
        {
            GetWindow<Paint>("Paint Public Transportation").Show();
            GetShader();
        }
        static void GetShader()
        {
            string[] Name = new string[]
            {
                "CarPaint","PlaneAirPaint","BikePaint","BoatPaint"
            };
            var Source = "Public Transportation/";
            int a;
            int b = Name.Length;
            Shaders = new Shader[b];
            for (a = 0; a < b; a++)
            {
                Shaders[a] = Shader.Find($"{Source}{Name[a]}");
            }
        }
        private void OnGUI()
        {
            GUI();
        }
        void GUI()
        {
            Color= new Color32(255, 255, 255, 255);
            Color1 = new Color32(255, 255, 255, 255);
            Color2 = new Color32(255, 255, 255, 255);
            Color3 = new Color32(255, 255, 255, 255);
            Color4 = new Color32(255, 255, 255, 255);
            string[] Name = new string[] { "Cars", "AirPlane", "Bike", "Boat" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            GetUI();
        }
        void GetUI()
        {
            string[] Name;
            if(Cars == true)
            {
                Name = new string[]
                {
                    "_Car","materials","Color","Color1","Color2","Color3","Color4","UseGradient","ApplyColorOnTexture"
                };
                new Class_For_All.AddOptions().AddOption(Name, this);
                var GetTexture = GUILayout.Button("Get Texture");
                var SetTexture = GUILayout.Button("Set Texture");
                var Paint = GUILayout.Button("Set Paint");
                if (GetTexture)
                {
                    GetTextures();
                }
                if (SetTexture)
                {
                    SetTextures();
                }
                if (Paint)
                {
                    SetPaint();
                }
            }
            if (AirPlane == true)
            {
                Name = new string[]
                {
                    "_AirPlane","materials","Color","Color1","Color2","Color3","Color4","UseGradient","ApplyColorOnTexture"
                };
                new Class_For_All.AddOptions().AddOption(Name, this);
                var GetTexture = GUILayout.Button("Get Texture");
                var SetTexture = GUILayout.Button("Set Texture");
                var Paint = GUILayout.Button("Set Paint");
                if (GetTexture)
                {
                    GetTextures();
                }
                if (SetTexture)
                {
                    SetTextures();
                }
                if (Paint)
                {
                    SetPaint();
                }
            }
            if (Bike == true)
            {
                Name = new string[]
                {
                    "_Bike","materials","Color","Color1","Color2","Color3","Color4","UseGradient","ApplyColorOnTexture"
                };
                new Class_For_All.AddOptions().AddOption(Name, this);
                var GetTexture = GUILayout.Button("Get Texture");
                var SetTexture = GUILayout.Button("Set Texture");
                var Paint = GUILayout.Button("Set Paint");
                if (GetTexture)
                {
                    GetTextures();
                }
                if (SetTexture)
                {
                    SetTextures();
                }
                if (Paint)
                {
                    SetPaint();
                }
            }
            if (Boat == true)
            {
                Name = new string[]
                {
                    "_Boat","materials","Color","Color1","Color2","Color3","Color4","UseGradient","ApplyColorOnTexture"
                };
                new Class_For_All.AddOptions().AddOption(Name, this);
                var GetTexture = GUILayout.Button("Get Texture");
                var SetTexture = GUILayout.Button("Set Texture");
                var Paint = GUILayout.Button("Set Paint");
                if (GetTexture)
                {
                    GetTextures();
                }
                if (SetTexture)
                {
                    SetTextures();
                }
                if (Paint)
                {
                    SetPaint();
                }
            }
        }
        void GetTextures()
        {
            int a;
            int b = materials.Length;
            MainTexture = new Texture[b];
            for (a = 0; a < b; a++)
            {
                MainTexture[a] = materials[a].mainTexture;
            }
        }
        void SetTextures()
        {
            int a;
            int b = materials.Length;
            for (a = 0; a < b; a++)
            {
                if(Cars == true)
                {
                    materials[a].shader = Shaders[0];
                    materials[a].SetTexture(Main_Texture, MainTexture[a]);
                }
                if (AirPlane == true)
                {
                    materials[a].shader = Shaders[1];
                    materials[a].SetTexture(Main_Texture, MainTexture[a]);
                }
                if (Bike == true)
                {
                    materials[a].shader = Shaders[2];
                    materials[a].SetTexture(Main_Texture, MainTexture[a]);
                }
                if (Boat == true)
                {
                    materials[a].shader = Shaders[3];
                    materials[a].SetTexture(Main_Texture, MainTexture[a]);
                }
            }
        }
        void SetPaint()
        {
            if(Cars == true)
            {
               var Paint= _Car.AddComponent<Assets.PublicTransportation.Scripts.Cars.Car_Paint>();
                Paint.Car_Paints = materials;
                Paint.ColorCar = Color;
                Paint.Color1 = Color1;
                Paint.Color2 = Color2;
                Paint.Color3 = Color3;
                Paint.Color4 = Color4;
                Paint.UseGradient = UseGradient;
                Paint.ApplyColorOnTexture = ApplyColorOnTexture;
            }
            if (AirPlane == true)
            {
                var Paint = _Car.AddComponent < Assets.Public_Transportation.Scripts.AirPlane.AirPlane_Paint>();
                Paint.AirPlane_Paints = materials;
                Paint.ColorCar = Color;
                Paint.Color1 = Color1;
                Paint.Color2 = Color2;
                Paint.Color3 = Color3;
                Paint.Color4 = Color4;
                Paint.UseGradient = UseGradient;
                Paint.ApplyColorOnTexture = ApplyColorOnTexture;
            }
            if (Bike == true)
            {
                var Paint = _Car.AddComponent < Assets.Public_Transportation.Scripts.Bike.Bike_Paint>();
                Paint.Bike_Paints = materials;
                Paint.ColorCar = Color;
                Paint.Color1 = Color1;
                Paint.Color2 = Color2;
                Paint.Color3 = Color3;
                Paint.Color4 = Color4;
                Paint.UseGradient = UseGradient;
                Paint.ApplyColorOnTexture = ApplyColorOnTexture;
            }
            if (Boat == true)
            {
                var Paint = _Car.AddComponent<Assets.Public_Transportation.Scripts.Boat.Boat_Paint>();
                Paint.Boat_Paints = materials;
                Paint.ColorCar = Color;
                Paint.Color1 = Color1;
                Paint.Color2 = Color2;
                Paint.Color3 = Color3;
                Paint.Color4 = Color4;
                Paint.UseGradient = UseGradient;
                Paint.ApplyColorOnTexture = ApplyColorOnTexture;
            }
        }
    }
}