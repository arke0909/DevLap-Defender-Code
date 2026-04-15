using System;
using Code.Entities;
using Devlab.Dependencies;
using DevlabDefender.Chipmunk.Wave;
using GondrLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Splines;
using Works.EJY._01.Scripts.Core;
using Works.EJY._01.Scripts.UI;
using Works.JES._01.Scripts.Core.EventSystems;

namespace Works.EJY._01.Scripts.Enemies
{
    [Serializable]
    public enum EnemyType
    {
        NONE = -1,
        GROUND = 0,
        AIR = 1
    }

    public abstract class Enemy : Entity, IPoolable
    {
        [SerializeField] private EnemyType type;
        
        [field: SerializeField] public PoolManagerSO PoolManager { get; private set; }
        
        private WavePoint _path;
        private Vector3 _beforePosition;
        private float _movedDistance;
        private Pool _pool;

        public float SpawnIndex { get; private set; }
        public float RemainDistance { get; private set; }
        [FormerlySerializedAs("enemyChannel")] public GameEventChannelSO waveChannel;

        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        public GameObject GameObject => gameObject;

        public void SetUpPool(Pool pool)
        {
            _pool = pool;
        }

        public void ResetItem()
        {
            _movedDistance = 0;
            IsDead = false;
            GetCompo<EntityHealth>().ResetHealth();
            GetCompo<EnemyHealthUI>().HealthTextChanged();
        }

        public void Spawn(WavePoint path, int currentIdx)
        {
            _path = path;
            SpawnIndex = currentIdx;
            GetCompo<EnemyBuffLoader>().StatBuff();
            GetCompo<EnemyMovement>().SetInit(path);
            _beforePosition = transform.position;
        }

        private void FixedUpdate()
        {
            _movedDistance += Vector3.Distance(transform.position, _beforePosition);
            _beforePosition = transform.position;

            RemainDistance = _path.TotalDistance - _movedDistance;
        }


        protected override void HandleHit()
        {
            // 대미지 텍스트 띄우기
        }

        protected override void HandleDead()
        {
            waveChannel.RaiseEvent(WaveEvents.EnemyDeadEvent);
            PoolManager.Push(this);
        }
    }
}