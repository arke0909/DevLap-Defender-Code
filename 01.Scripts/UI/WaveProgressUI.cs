using System;
using TMPro;
using UnityEngine;
using Works.EJY._01.Scripts.Core;
using Works.JES._01.Scripts.Core.EventSystems;

namespace Works.EJY._01.Scripts.UI
{
    public class WaveProgressUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO waveChannel;
        [SerializeField] TextMeshProUGUI progressText;
        [SerializeField] private bool isInfinity;

        private void Awake()
        {
            waveChannel.AddListener<WaveProgressEvent>(HandleWaveProgress);
        }

        private void HandleWaveProgress(WaveProgressEvent evt)
        {
            if (isInfinity)
            {
                progressText.text = $"{evt.currentWave} 웨이브";
            }
            else
            {
                progressText.text = $"{evt.currentWave} / {evt.totalWave} 웨이브";
            }
        }
    }
}