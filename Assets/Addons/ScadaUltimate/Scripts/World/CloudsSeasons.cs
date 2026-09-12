using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace Assets.ScadaUltimate.Scripts.World
{
    [RequireComponent(typeof(SeasonsEffect), typeof(Seasons))]
    public class CloudsSeasons : MonoBehaviour
    {
        public VolumetricClouds clouds;
        public Seasons Seasons;
        public SeasonsEffect seasonsEffect;
        public Time___Date TimeAndDate;

        // Which season is currently active, so we only re-roll the cloud
        // preset when the season actually changes rather than every frame.
        private enum Season { None, Spring, Summer, Autumn, Winter }
        private Season currentSeason = Season.None;

        private void Start()
        {
            GameObject.Find("Graphics").GetComponent<Volume>().sharedProfile.TryGet<VolumetricClouds>(out clouds);
            seasonsEffect = this.gameObject.GetComponent<SeasonsEffect>();
            Seasons = this.gameObject.GetComponent<Seasons>();
            TimeAndDate = this.gameObject.GetComponent<Time___Date>();
        }

        private void Update()
        {
            SeasonManager();
        }

        // Converts a (day, month) pair into a single "day of year" style number
        // so a range like "day 1/month 3 through day 31/month 5" can be tested
        // with one comparison instead of separately comparing Day and Month,
        // which breaks at month boundaries (that was the original bug).
        int DayOfYear(int day, int month)
        {
            return month * 31 + day;
        }

        // Checks whether the current date falls within a season range.
        // range layout matches Seasons.cs: [0]=dayStart [1]=monthStart [2]=dayEnd [3]=monthEnd
        bool IsInSeason(int[] range)
        {
            int current = DayOfYear(TimeAndDate.Day, TimeAndDate.Month);
            int start = DayOfYear(range[0], range[1]);
            int end = DayOfYear(range[2], range[3]);

            if (start <= end)
            {
                // Normal case: season doesn't wrap the year (Spring, Summer, Autumn)
                return current >= start && current <= end;
            }
            else
            {
                // Wrapping case: season crosses Dec -> Jan (Winter: month 12 -> month 2)
                return current >= start || current <= end;
            }
        }

        void SeasonManager()
        {
            Season detected = Season.None;

            if (IsInSeason(Seasons.Spring)) detected = Season.Spring;
            else if (IsInSeason(Seasons.Summer)) detected = Season.Summer;
            else if (IsInSeason(Seasons.Autumn)) detected = Season.Autumn;
            else if (IsInSeason(Seasons.Winter)) detected = Season.Winter;

            // Only re-roll the cloud preset when the season changes, not every frame.
            if (detected != Season.None && detected != currentSeason)
            {
                currentSeason = detected;
                ApplySeasonClouds(detected);
            }
        }

        void ApplySeasonClouds(Season season)
        {
            VolumetricClouds.CloudPresets[] presets = null;

            switch (season)
            {
                case Season.Spring: presets = seasonsEffect.Spring; break;
                case Season.Summer: presets = seasonsEffect.Summer; break;
                case Season.Autumn: presets = seasonsEffect.Autumn; break;
                case Season.Winter: presets = seasonsEffect.Winter; break;
            }

            if (presets == null || presets.Length == 0)
            {
                Debug.LogWarning($"CloudsSeasons: no presets configured for {season}");
                return;
            }

            var chosen = presets[Random.Range(0, presets.Length)];
            clouds.cloudPreset = chosen;

            // When the roll lands on Custom, the preset alone doesn't drive the look —
            // Custom is the mode that hands control to the manual parameters instead.
            // Without setting densityMultiplier here, Custom would render using
            // whatever value was last left on the Volume, which isn't season-driven.
            if (chosen == VolumetricClouds.CloudPresets.Custom)
            {
                clouds.densityMultiplier.value = seasonsEffect.SummerCustomDensityMultiplier;
            }

            Debug.Log($"CloudsSeasons: season changed to {season}, cloud preset set to {chosen}");
        }
    }
}