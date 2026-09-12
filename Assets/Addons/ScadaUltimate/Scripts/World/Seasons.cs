using System.Collections;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.World
{
    public class Seasons : MonoBehaviour
    {
        public int[] Spring = new int[]
        {
            1,// DAY START
            3, // Month Start
            //To
            31, //day End
            5 // month End
        };
        public int[] Summer = new int[]
        {
            1,
            6,
            //To
            31,
            8
        };
        public int[] Autumn = new int[]
        {
            1,
            9,
            //To
            30,
            11
        };
        public int[] Winter = new int[]
        {
            1,
            12,
            //To
            28,
            2
        };
    }
}