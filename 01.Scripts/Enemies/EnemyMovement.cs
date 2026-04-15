using System;
using System.Collections;
using Code.Entities;
using DevlabDefender.Chipmunk.Wave;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
using Works.EJY._01.Scripts.Core;
using Works.JES._01.Scripts.Core.StatSystem;

namespace Works.EJY._01.Scripts.Enemies
{
    public class EnemyMovement : MonoBehaviour, IEntityComponent, IAfterInit
    {
        [SerializeField] private StatSo speedStatSo;
        private Enemy _enemy;
        private float _moveSpeed;

        private WavePoint wavePoint;
        private float _distance;
        private float _totalTime;
        private float _currentTime = 0f;
        private float _percent = 0;

        public void Initialize(Entity entity)
        {
            _currentTime = 0;
            _enemy = entity as Enemy;
        }

        public void AfterInit()
        {
            _moveSpeed = _enemy.GetCompo<EntityStat>().GetStat(speedStatSo).Value;
        }

        public void SetInit(WavePoint path)
        {
            wavePoint = path;
            _distance = path.TotalDistance;
            _totalTime = _distance / _moveSpeed;
            _currentTime = 0;
        }

        private void FixedUpdate()
        {
            _currentTime += Time.fixedDeltaTime;
            _percent = _currentTime / _totalTime;
            if (_percent <= 1)
            {
                Vector3 targetPos = wavePoint.EvaluatePosition(_percent);
                Vector3 tangent = wavePoint.EvaluateTangent(_percent);

                if (tangent.magnitude > 0.1f)
                {
                    Quaternion rotation = Quaternion.LookRotation(tangent);
                    _enemy.transform.rotation = rotation;
                }

                _enemy.transform.position = targetPos;
            }
            else
            {
                EntityHealth healthCompo = _enemy.GetCompo<EntityHealth>();
                _enemy.waveChannel.RaiseEvent(WaveEvents.AttackEvent.Initializer(healthCompo.CurrentHealth));
                _enemy.PoolManager.Push(_enemy);
            }
        }
    }
}