using System;
using Code.Entities;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Works.EJY._01.Scripts.UI
{
    public class EnemyHealthUI : HealthUI,IEntityComponent
    {
        [SerializeField] private CanvasGroup canvasGroup;

        public bool IsActive { get; private set; }
        
        public override void Initialize(Entity entity)
        {
            base.Initialize(entity);
            SetActive(false);
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
            canvasGroup.alpha = isActive ? 1 : 0;
        }
    }
}