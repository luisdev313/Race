using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat
{
    public class WavesBoat : MonoBehaviour
    {
        [Header("Wave Settings")]
        [SerializeField] private float waveHeight = 0.15f;   // Amplitude of the bob
        [SerializeField] private float waveFrequency = 1.2f; // How fast it bobs
        [SerializeField] private float rollAmount = 2.5f;    // Side-to-side tilt in degrees
        [SerializeField] private float rollFrequency = 0.8f; // How fast it rolls

        private Vector3 _startPosition;
        private Quaternion _startRotation;

        void Start()
        {
            _startPosition = transform.position;
            _startRotation = transform.rotation;
        }

        void Update()
        {
            float time = Time.time;

            // Vertical bob: move up and down using a sine wave
            float newY = _startPosition.y + Mathf.Sin(time * waveFrequency) * waveHeight;
            transform.position = new Vector3(
               transform.position.x,
                newY,
                transform.position.z
            );

            // Gentle rolling: tilt the boat side-to-side on a slightly offset sine wave
            float roll = Mathf.Sin(time * rollFrequency + 1f) * rollAmount;
            transform.rotation = _startRotation * Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, roll);
        }
    }
}