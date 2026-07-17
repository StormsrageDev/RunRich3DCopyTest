using Player;
using UnityEngine;
using DG.Tweening;

namespace Objects
{
    [RequireComponent(typeof(Collider))]
    public class PickUp: MonoBehaviour
    {
        [SerializeField] private bool isNegative;
        [SerializeField] private int value = 1;
        [SerializeField] private Transform transform;
        private void Awake()
        {
            transform.DORotate(new Vector3(0, 360, 0).normalized, 3.5f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Yoyo);
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<PlayerMoneyComponent>(out var player)) return;
            if (isNegative) player.TakeMoney(value);
            else player.AddMoney(value);
            Destroy(gameObject);
        }
    }
}