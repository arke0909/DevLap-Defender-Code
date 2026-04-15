using DG.Tweening;
using GondrLib.ObjectPool.Runtime;
using TMPro;
using UnityEngine;

namespace Works.EJY._01.Scripts.UI
{
    public class DamageText : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI damageText;
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        public GameObject GameObject => gameObject;

        private Pool _pool;
        public void SetUpPool(Pool pool)
        {
            _pool = pool;
        }

        public void ResetItem()
        {
            damageText.alpha = 1;
        }
        
        public void SetDamageText(Vector3 spawnPos, float damage, float duration, float randomRange, float moveRange)
        {
            Sequence seq = DOTween.Sequence();
            spawnPos.y += 3;
            Quaternion uiRotation = Quaternion.Euler(transform.eulerAngles.x,transform.eulerAngles.z,transform.eulerAngles.z);
            transform.position = uiRotation * (spawnPos + Random.insideUnitSphere * randomRange);
            damageText.text = $"{damage}";
            seq.Append(transform.DOMoveY(transform.position.y + moveRange, duration))
                .Join(damageText.DOFade(0, duration)).OnComplete(() => _pool.Push(this));
        }

        
    }
}