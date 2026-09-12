using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Bike
{
    public class Bike_Paint : MonoBehaviour
    {

        public Material[] Bike_Paints;
        public string[] Tags = new string[] { "_Color_Bike_Paint", "_Color_1", "_Color_2", "_Color_3", "_Color_4", "_USE_GRADIENT", "_APPLY_COLOR_ON_TEXTURE" };
        public bool UseGradient;
        public bool ApplyColorOnTexture;
        public Color32 ColorCar, Color1, Color2, Color3, Color4;
        private void Update()
        {
            int a;
            int b = Bike_Paints.Length;
            for (a = 0; a < b; a++)
            {
                Bike_Paints[a].SetColor(Tags[0], ColorCar);
                Bike_Paints[a].SetColor(Tags[1], Color1);
                Bike_Paints[a].SetColor(Tags[2], Color2);
                Bike_Paints[a].SetColor(Tags[3], Color3);
                Bike_Paints[a].SetColor(Tags[4], Color4);
                if (UseGradient)
                {
                    Bike_Paints[a].EnableKeyword(Tags[5]);
                }
                else
                {
                    Bike_Paints[a].DisableKeyword(Tags[5]);
                }
                if (ApplyColorOnTexture)
                {
                    Bike_Paints[a].EnableKeyword(Tags[6]);
                }
                else
                {
                    Bike_Paints[a].DisableKeyword(Tags[6]);
                }
            }
        }
    }
}