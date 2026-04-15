using Code.Entities;
using UnityEngine;
using Works.EJY._01.Scripts.Enemies.StageBuff;
using Works.JES._01.Scripts.Core.StatSystem;

namespace Works.EJY._01.Scripts.Enemies
{
    public class EnemyBuffLoader : MonoBehaviour, IEntityComponent
    {
        [field: SerializeField] public EnemyStageBuffSO StageBuffSo { get; private set; }
        [SerializeField] private StatSo _hpStat;
        [SerializeField] private float multiply = 1f;
        private Enemy _enemy;

        public void Initialize(Entity entity)
        {
            _enemy = entity as Enemy;
        }

        public void StatBuff()
        {
            EntityStat statCompo = _enemy.GetCompo<EntityStat>();
            statCompo.CleanAllModifier();
            StatSo targetSO = statCompo.GetStat(_hpStat);
            targetSO.AddModifier(StageBuffSo, StageBuffSo.stageBuffValue);
            float waveBuffValue = _enemy.SpawnIndex * StageBuffSo.waveBuffValue * multiply;
            targetSO.AddModifier(this, waveBuffValue);
        }
    }
}