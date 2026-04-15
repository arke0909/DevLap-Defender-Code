using System;
using UnityEngine;

namespace Works.EJY._01.Scripts.Enemies
{
    [Serializable]
    public struct SpawnEnemyData
    {
        public int pathIdx;
        public Enemy enemy;
    }
    
    [Serializable]
    public struct WaveData
    {
        public float spawnTerm;
        public SpawnEnemyData[] data;
    }
    
    [CreateAssetMenu(fileName = "SpawnData", menuName = "SO/Enemy/SpawnData", order = 0)]
    public class SpawnDataSO : ScriptableObject
    {
        public WaveData[] waveData;
    }
}