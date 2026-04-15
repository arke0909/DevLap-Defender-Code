using Code.Entities;
using UnityEngine;
using UnityEngine.Serialization;
using Works.EJY._01.Scripts.Core;
using Works.JES._01.Scripts.Core.EventSystems;

namespace Works.EJY._01.Scripts.Bases
{
    public class Base : Entity
    {
        [FormerlySerializedAs("enemyChannel")] [SerializeField] private GameEventChannelSO waveChannel;

        protected override void Awake()
        {
            base.Awake();
            waveChannel.AddListener<AttackEvent>(HandleApplyDamage);
        }

        protected override void OnDestroy()
        {
            waveChannel.RemoveListener<AttackEvent>(HandleApplyDamage);
            base.OnDestroy();
        }

        private void HandleApplyDamage(AttackEvent evt)
           => ApplyDamage(evt.damage);

        protected override void HandleHit()
        {
        }

        protected override void HandleDead()
        {
        }
    }
}