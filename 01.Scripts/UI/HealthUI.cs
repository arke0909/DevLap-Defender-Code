using System;
using Code.Entities;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Works.EJY._01.Scripts.UI
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI healthText;
        [SerializeField] protected Image hpBar;
        [SerializeField] protected float duration;
        [SerializeField] protected Entity _entity;

        protected EntityHealth _entityHealth;
        protected Tween _hpBarTween;

        public virtual void Initialize(Entity entity)
        {
            _entity = entity;
            _entityHealth = _entity.GetCompo<EntityHealth>();

            _entity.OnHit.AddListener(HealthTextChanged);
        }

        public void Start()
        {
            Initialize(_entity);
            HealthTextChanged();
        }

        public void HealthTextChanged()
        {
            string healthString = $"{_entityHealth.CurrentHealth}/{_entityHealth.maxHealth}";

            float calcHp = _entityHealth.CurrentHealth / _entityHealth.maxHealth;

            if (_hpBarTween != null)
                _hpBarTween.Kill();

            if (hpBar != null)
                _hpBarTween = DOTween.To(() => hpBar.fillAmount
                    , x => hpBar.fillAmount = x, calcHp, duration);

            healthText.text = healthString;
        }

        protected void OnDestroy()
        {
            if (_hpBarTween != null)
                _hpBarTween.Kill();
        }
    }
}