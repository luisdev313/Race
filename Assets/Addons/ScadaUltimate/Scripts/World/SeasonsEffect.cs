using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.ScadaUltimate.Scripts.World
{
    public class SeasonsEffect : MonoBehaviour
    {
        public VolumetricClouds.CloudPresets[] Spring = new VolumetricClouds.CloudPresets[]
        {
            VolumetricClouds.CloudPresets.Sparse,
            VolumetricClouds.CloudPresets.Cloudy
        };
        // NOTE: Summer preset array added — it was missing before, so Summer had
        // no clouds to switch to even if the season-detection logic worked.
        // CORRECTION: "Fair" was not a real VolumetricClouds.CloudPresets value —
        // that was my mistake in the previous pass. Replaced with Custom, which is
        // the preset that actually exposes manual parameters (like Density
        // Multiplier below) instead of using one of the four canned looks.
        public VolumetricClouds.CloudPresets[] Summer = new VolumetricClouds.CloudPresets[]
        {
            VolumetricClouds.CloudPresets.Sparse,
            VolumetricClouds.CloudPresets.Custom
        };
        // NOTE: Autumn converted from a single value to an array so all four
        // seasons share the same pattern and CloudsSeasons can treat them uniformly.
        public VolumetricClouds.CloudPresets[] Autumn = new VolumetricClouds.CloudPresets[]
        {
            VolumetricClouds.CloudPresets.Cloudy,
            VolumetricClouds.CloudPresets.Overcast
        };
        public VolumetricClouds.CloudPresets[] Winter = new VolumetricClouds.CloudPresets[]
        {
            VolumetricClouds.CloudPresets.Overcast,
            VolumetricClouds.CloudPresets.Stormy
        };

        [Header("Custom Preset Density")]
        [Tooltip("Density Multiplier applied when a season rolls the Custom preset. " +
                 "Matches VolumetricClouds.densityMultiplier's 0-1 range.")]
        [Range(0f, 1f)]
        public float SummerCustomDensityMultiplier = 0.4f;


    }
}