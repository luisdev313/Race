using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat
{
    public class Boat_Paint : MonoBehaviour
    {
        public Material[] Boat_Paints;
        public string[] Tags = new string[] { "_Color_Boat_Paint", "_Color_1", "_Color_2", "_Color_3", "_Color_4", "_USE_GRADIENT", "_APPLY_COLOR_ON_TEXTURE" };
        public bool UseGradient;
        public bool ApplyColorOnTexture;
        public Color32 ColorCar, Color1, Color2, Color3, Color4;
        private void Update()
        {
            int a;
            int b = Boat_Paints.Length;
            for (a = 0; a < b; a++)
            {
                Boat_Paints[a].SetColor(Tags[0], ColorCar);
                Boat_Paints[a].SetColor(Tags[1], Color1);
                Boat_Paints[a].SetColor(Tags[2], Color2);
                Boat_Paints[a].SetColor(Tags[3], Color3);
                Boat_Paints[a].SetColor(Tags[4], Color4);
                if (UseGradient)
                {
                    Boat_Paints[a].EnableKeyword(Tags[5]);
                }
                else
                {
                    Boat_Paints[a].DisableKeyword(Tags[5]);
                }
                if (ApplyColorOnTexture)
                {
                    Boat_Paints[a].EnableKeyword(Tags[6]);
                }
                else
                {
                    Boat_Paints[a].DisableKeyword(Tags[6]);
                }
            }
        }
    }
}