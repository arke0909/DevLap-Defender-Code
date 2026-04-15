using System;
using Chipmunk.Library.Utility;
using DevlabDefence;
using UnityEngine;
using Works.EJY._01.Scripts.Enemies;

namespace Works.EJY._01.Scripts.UI
{
    public class EnemyHpViewer : MonoBehaviour
    {
        [SerializeField] private LayerMask whatIsEnemy;
        [SerializeField] private PlayerInputs playerInput;

        private Camera _cam;
        private NotifyValue<Enemy> _enemy = new NotifyValue<Enemy>(null);

        private void Awake()
        {
            _cam = Camera.main;
            _enemy.OnvalueChanged += HandleEnemyChanged;
        }


        private void FixedUpdate()
        {
            Ray ray = _cam.ScreenPointToRay(playerInput.ScreenPosition);
            Physics.Raycast(ray, out RaycastHit hit, _cam.farClipPlane, whatIsEnemy);
            _enemy.Value = hit.collider?.GetComponent<Enemy>();
        }

        private void HandleEnemyChanged(Enemy prev, Enemy next)
        {
            prev?.GetCompo<EnemyHealthUI>().SetActive(false);
            next?.GetCompo<EnemyHealthUI>().SetActive(true);
        }
    }
}