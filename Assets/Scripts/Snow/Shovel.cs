using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// 트리거를 누른 채 날을 눈 더미에 대고 일정 거리 밀면 큰 눈덩이를 날 소켓에 생성, 날을 뒤집으면 쏟음
/// </summary>
public class Shovel : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable _grabInteractable;
    [SerializeField] private XRSocketInteractor _bladeSocket;
    [SerializeField] private Transform _bladePoint; // 날 판정 위치
    [SerializeField] private Transform _playerRoot; // XR Origin
    [SerializeField] private XRGrabInteractable _bigSnowBallPrefab;
    [SerializeField] private Transform _spawnParent; // 런타임 생성 눈덩이를 모아둘 부모
    [SerializeField] private float _bladeRadius = 0.3f;
    [SerializeField] private float _scoopDistance = 0.4f; // 눈덩이 1개 생성에 필요한 누적 이동 거리

    private bool _isScooping;
    private float _scoopedDistance;
    private Vector3 _lastBladeLocalPosition;

    private void OnEnable()
    {
        BindInteractableEvents();
    }

    private void OnDisable()
    {
        UnbindInteractableEvents();
    }

    private void Update()
    {
        // 날이 아래/수평을 향하면 소켓을 비활성화해 XRI가 담긴 눈덩이 선택 해제
        _bladeSocket.socketActive = Vector3.Dot(_bladeSocket.transform.forward, Vector3.up) > 0f;

        if (!_isScooping)
        {
            return;
        }

        Vector3 bladeLocalPosition = GetBladeLocalPosition();
        float moved = Vector3.Distance(bladeLocalPosition, _lastBladeLocalPosition);
        _lastBladeLocalPosition = bladeLocalPosition;

        if (!_bladeSocket.socketActive || _bladeSocket.hasSelection || !IsTouchingSnowPile())
        {
            _scoopedDistance = 0f;
            return;
        }

        _scoopedDistance += moved;
        if (_scoopedDistance < _scoopDistance)
        {
            return;
        }

        SpawnBigSnowBall();
        _scoopedDistance = 0f;
    }

    private void BindInteractableEvents()
    {
        _grabInteractable.activated.AddListener(OnActivated);
        _grabInteractable.deactivated.AddListener(OnDeactivated);
        _grabInteractable.selectExited.AddListener(OnSelectExited);
    }

    private void UnbindInteractableEvents()
    {
        _grabInteractable.activated.RemoveListener(OnActivated);
        _grabInteractable.deactivated.RemoveListener(OnDeactivated);
        _grabInteractable.selectExited.RemoveListener(OnSelectExited);
    }

    private void OnActivated(ActivateEventArgs args)
    {
        _isScooping = true;
        _scoopedDistance = 0f;
        _lastBladeLocalPosition = GetBladeLocalPosition();
    }

    private void OnDeactivated(DeactivateEventArgs args)
    {
        StopScooping();
    }

    // 트리거를 누른 채 놓으면 XRI가 deactivated를 보내지 않아 놓을 때도 퍼기를 종료
    private void OnSelectExited(SelectExitEventArgs args)
    {
        StopScooping();
    }

    private void StopScooping()
    {
        _isScooping = false;
        _scoopedDistance = 0f;
    }

    // 리그 기준 좌표라 스틱 이동/회전으로 리그째 움직인 거리는 누적되지 않음
    private Vector3 GetBladeLocalPosition()
    {
        return _playerRoot.InverseTransformPoint(_bladePoint.position);
    }

    // 눈 더미(interactable) 콜라이더로 날 접촉을 판정
    private bool IsTouchingSnowPile()
    {
        Collider[] hits = Physics.OverlapSphere(_bladePoint.position, _bladeRadius);
        foreach (Collider hit in hits)
        {
            if (hit.GetComponentInParent<SnowPile>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private void SpawnBigSnowBall()
    {
        Transform attachTransform = _bladeSocket.attachTransform;
        XRGrabInteractable bigSnowBall = Instantiate(_bigSnowBallPrefab, attachTransform.position, attachTransform.rotation, _spawnParent);
        _bladeSocket.interactionManager.SelectEnter((IXRSelectInteractor)_bladeSocket, (IXRSelectInteractable)bigSnowBall);
    }
}