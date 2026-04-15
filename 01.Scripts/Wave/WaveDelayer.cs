using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace Works.EJY._01.Scripts.Wave
{
    public class WaveDelayer : MonoBehaviour
    {
        [SerializeField] private float delayTime;
        public float CurrentTime { get; private set; }

        public void Delays(Action nextWave)
        {
            CurrentTime = delayTime;
            StartCoroutine(DelaysCoroutine(nextWave));
        }

        private IEnumerator DelaysCoroutine(Action nextWave)
        {
            while (CurrentTime >= 0)
            {
                CurrentTime -= Time.deltaTime;

                yield return null;
            }
            
            nextWave?.Invoke();
        }
    }
}