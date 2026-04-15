using System;
using UnityEngine;

namespace Works.EJY._01.Scripts.Enemies.StageBuff
{
    public class EnemyStageBuff : MonoBehaviour
    {
        [SerializeField] private float buffValue;
        [SerializeField] private EnemyStageBuffSO buffSO;

        private void Awake()
        {
            buffSO.stageBuffValue = buffValue;
        }
    }
}