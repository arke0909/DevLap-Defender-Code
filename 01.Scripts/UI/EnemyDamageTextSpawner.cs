using Code.Entities;
using Devlab.Dependencies;
using GondrLib.ObjectPool.Runtime;
using UnityEngine;
using Works.EJY._01.Scripts.Enemies;

namespace Works.EJY._01.Scripts.UI
{
    public class EnemyDamageTextSpawner : MonoBehaviour, IEntityComponent, IAfterInit
    {
        [Range(0.2f, 1.5f), SerializeField] private float randomRange = 0.6f;
        [SerializeField] private float moveRange = 1f;
        [SerializeField] private float duration = 0.8f;
        [SerializeField] private PoolingItemSO damageTextItem;
        [SerializeField] private PoolManagerSO poolManagerSO;
        private Enemy _enemy;

        public void Initialize(Entity entity) 
        {
            _enemy = entity as Enemy;
        }

        public void AfterInit()
        {
            _enemy.OnDamage += HandleDamageTextSpawn;
        }

        private void OnDestroy()
        {
            _enemy.OnDamage -= HandleDamageTextSpawn;
        }

        private void HandleDamageTextSpawn(float damage)
        {
            DamageText damageText = poolManagerSO.Pop(damageTextItem) as DamageText;
            damageText.SetDamageText(_enemy.transform.position, damage, duration, randomRange, moveRange);
        }
    }
}