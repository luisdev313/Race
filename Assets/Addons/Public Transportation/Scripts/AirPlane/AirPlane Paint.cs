using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    public class AirPlane_Paint : MonoBehaviour
    {
        public Material[] AirPlane_Paints;
        public string[] Tags = new string[] { "_Color_AirPlane_Paint", "_Color_1", "_Color_2", "_Color_3", "_Color_4", "_USE_GRADIENT", "_APPLY_COLOR_ON_TEXTURE" };
        public bool UseGradient;
        public bool ApplyColorOnTexture;
        public Color32 ColorCar, Color1, Color2, Color3, Color4;
        private void Update()
        {
            int a;
            int b = AirPlane_Paints.Length;
            for (a = 0; a < b; a++)
            {
                AirPlane_Paints[a].SetColor(Tags[0], ColorCar);
                AirPlane_Paints[a].SetColor(Tags[1], Color1);
                AirPlane_Paints[a].SetColor(Tags[2], Color2);
                AirPlane_Paints[a].SetColor(Tags[3], Color3);
                AirPlane_Paints[a].SetColor(Tags[4], Color4);
                if (UseGradient)
                {
                    AirPlane_Paints[a].EnableKeyword(Tags[5]);
                }
                else
                {
                    AirPlane_Paints[a].DisableKeyword(Tags[5]);
                }
                if (ApplyColorOnTexture)
                {
                    AirPlane_Paints[a].EnableKeyword(Tags[6]);
                }
                else
                {
                    AirPlane_Paints[a].DisableKeyword(Tags[6]);
                }
            }
        }
    }
}