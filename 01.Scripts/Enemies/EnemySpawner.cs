using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using Works.EJY._01.Scripts.Core;
using Works.JES._01.Scripts.Core.EventSystems;

namespace Works.EJY._01.Scripts.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private SplineContainer[] paths;
        [SerializeField] private SpawnDataSO spawnData;
        [SerializeField] private GameEventChannelSO spawnChannel;

        private int _enemyCnt;
        private int _currentWaveIdx;
        private float _spawnTerm;
        private WaveData _currentWaveData;
        
        private void Awake()
        {
            spawnChannel.AddListener<WaveChangeEvent>(HandleWaveChange);
        }

        private void OnDestroy()
        {
            spawnChannel.RemoveListener<WaveChangeEvent>(HandleWaveChange);
        }

        private void Update()
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                HandleWaveChange(WaveEvents.WaveChangeEvent);
            }
        }

        private void HandleWaveChange(WaveChangeEvent evt)
        {
            _currentWaveData = spawnData.waveData[evt.waveIdx];
            _currentWaveIdx = evt.waveIdx;
            _spawnTerm = _currentWaveData.spawnTerm;
            _enemyCnt = _currentWaveData.data.Length;

            StartCoroutine(SpawnCoroutine());
        }

        private IEnumerator SpawnCoroutine()
        {
            for (int i = 0; i < _enemyCnt; ++i)
            {
                Spawn(i);
                yield return new WaitForSeconds(_spawnTerm);
            }
        }

        private void Spawn(int idx)
        {
            int pathIdx = _currentWaveData.data[idx].pathIdx % paths.Length;
            //enemiesData = Tuple<Enemy(스폰할 적), int(어느 패스에서 소환할지)> 
            Enemy enemy = Instantiate(_currentWaveData.data[idx].enemy,
                paths[pathIdx].EvaluateUpVector(0), Quaternion.identity);
            //enemy.Spawn(paths[pathIdx]);
        }
    }
}