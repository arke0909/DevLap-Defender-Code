using Devlab.Dependencies;
using UnityEngine;
using UnityEngine.Serialization;

namespace Works.EJY._01.Scripts.Enemies.StageBuff
{
    [CreateAssetMenu(menuName = "SO/Enemy/StageBuff")]
    public class EnemyStageBuffSO : ScriptableObject
    {
        public float stageBuffValue = 15f;
        public float waveBuffValue = 10f;
    }
}