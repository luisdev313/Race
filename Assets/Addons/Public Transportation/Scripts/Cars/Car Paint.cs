using System.Collections;
using UnityEngine;

namespace Assets.PublicTransportation.Scripts.Cars
{
    public class Car_Paint : MonoBehaviour
    {
         public Material[] Car_Paints;
          public string[] Tags = new string[] { "_Color_Car_Paint", "_Color_1", "_Color_2", "_Color_3", "_Color_4", "_USE_GRADIENT", "_APPLY_COLOR_ON_TEXTURE" };
        public bool UseGradient;
        public bool ApplyColorOnTexture;
        public Color32 ColorCar, Color1, Color2, Color3, Color4;
        private void Update()
        {
            int a;
            int b = Car_Paints.Length;
            for(a = 0; a < b; a++)
            {
                Car_Paints[a].SetColor(Tags[0], ColorCar);
                Car_Paints[a].SetColor(Tags[1], Color1);
                Car_Paints[a].SetColor(Tags[2], Color2);
                Car_Paints[a].SetColor(Tags[3], Color3);
                Car_Paints[a].SetColor(Tags[4], Color4);
                if (UseGradient)
                {
                    Car_Paints[a].EnableKeyword(Tags[5]);
                }
                else
                {
                    Car_Paints[a].DisableKeyword(Tags[5]);
                }
                if (ApplyColorOnTexture)
                {
                    Car_Paints[a].EnableKeyword(Tags[6]);
                }
                else
                {
                    Car_Paints[a].DisableKeyword(Tags[6]);
                }
            }
        }
    }
}