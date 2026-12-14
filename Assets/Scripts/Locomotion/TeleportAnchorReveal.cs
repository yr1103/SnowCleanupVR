using UnityEngine;

/// <summary>
/// 플레이어 머리가 수평 반경 안에 있을 때만 텔레포트 앵커 활성화
/// </summary>
public class TeleportAnchorReveal : MonoBehaviour
{
    [SerializeField] private Transform _player; 
    [SerializeField] private GameObject _anchor; // 표시·숨김 대상 텔레포트 앵커
    [SerializeField] private float _revealRadius = 1.5f; // 앵커 표시 반경

    private void Update()
    {
        // 키 / 자세 차이로 판정이 달라지지 않게 높이 제외
        Vector3 offset = _player.position - transform.position;
        float sqrDistance = offset.x * offset.x + offset.z * offset.z;
        bool isInRange = sqrDistance <= _revealRadius * _revealRadius;

        // 상태가 바뀔 때만 호출해 매 프레임 SetActive 호출 방지
        if (isInRange != _anchor.activeSelf)
        {
            _anchor.SetActive(isInRange);
        }
    }
}
