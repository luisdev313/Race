using Assets.Scripts.Race;
using Assets.Scripts.Scene;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Challenge_Series
{
    public class ChallengeSeriesButtonTimer : MonoBehaviour
    {
        public RaceBluePrint Race;
        public Object Loading;
        public GameObject Form;
        public void ApplyRace()
        {
            var obj = Instantiate(Race.gameObject) as GameObject;
            obj.name = Race.name;
            var LoadingObj = Instantiate(Loading) as GameObject;
            LoadingObj.name = Loading.name;
            var Scripts = LoadingObj.GetComponent<Loading>();
            Scripts.raceBluePrint = Race;
            Destroy(Form);
        }
    }
}