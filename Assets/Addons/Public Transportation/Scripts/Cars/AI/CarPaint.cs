using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class CarPaint : MonoBehaviour
    {

        public Material[] Car_Paints;
          string[] Tags = new string[] { "_Color_Car_Paint", "_Color_1", "_Color_2", "_Color_3", "_Color_4", "_USE_GRADIENT" };
          bool UseGradient;
          Color32 ColorCar, Color1, Color2, Color3, Color4;
        private void Start()
        {
            var UseGradientrandom =   Random.Range(0,1);
            if(UseGradientrandom == 0)
            {
                UseGradient = true;
            }
            else
            {
                if(UseGradientrandom == 1)
                {
                    UseGradient = false;
                }
            }
            ColorCar = new Color32((byte)Random.Range(0, 256), (byte)Random.Range(0, 256), (byte)Random.Range(0, 256), 255);
            Color1 = new Color32((byte)Random.Range(0, 256), (byte)Random.Range(0, 256), (byte)Random.Range(0, 256), 255);
            Color2 = new Color32((byte)Random.Range(0, 256), (byte)Random.Range(0, 256), (byte)Random.Range(0, 256), 255);
            Color3 = new Color32((byte)Random.Range(0, 256), (byte)Random.Range(0, 256), (byte)Random.Range(0, 256), 255);
            Color4 = new Color32((byte)Random.Range(0, 256), (byte)Random.Range(0, 256), (byte)Random.Range(0, 256), 255);
            int a;
            int b = Car_Paints.Length;
            for (a = 0; a < b; a++)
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
            }
        }
    }
}