using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Scripts.Race
{
    public class SnowRace : MonoBehaviour
    {
        Fog Fog;
        // Use this for initialization
        void Start()
        {
            GameObject.FindObjectOfType<Volume>().sharedProfile.TryGet<Fog>(out Fog);
        }
        private void Update()
        {
            var Source = GameObject.FindObjectsOfType<Terrain>();
            int a;
            int b = Source.Length;
            for(a = 0; a < b; a++)
            {
                if (Source[a].name == "Snow")
                {
                    Fog.baseHeight.value = 1000;
                }
                else
                {
                    Fog.baseHeight.value = 0;
                }
            }
            
        }

    }
}