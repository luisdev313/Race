using Assets.Scripts.Challenge_Series;
using Assets.Scripts.Race;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Scene
{
    public class ChallengeSeriesPage : MonoBehaviour
    {
        [Header("Challenge Series Race")]
        public RaceBluePrint[] RaceTimer;
        [Header("Challenge Series Race Button")]
        public ChallengeSeriesButtonTimer[] buttonTimers;
        private void Start()
        {
            GetTimerRace();
        }
        void GetTimerRace()
        {
            foreach (var ButtonTimerRace in buttonTimers)
            {
                foreach(var RaceTime in RaceTimer)
                {
                    ButtonTimerRace.Race = RaceTime;
                }
            }
        }

    }
}