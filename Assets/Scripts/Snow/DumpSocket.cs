using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// 하차 소켓에 들어온 눈덩이의 양을 통지하고 눈덩이 제거
/// </summary>
public class DumpSocket : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor _socket;

    /// <summary>눈덩이 하차 시 해당 눈 양과 함께 발행</summary>
    public event Action<int> SnowDumped;

    private void OnEnable()
    {
        BindInteractorEvents();
    }

    private void OnDisable()
    {
        UnbindInteractorEvents();
    }

    private void BindInteractorEvents()
    {
        _socket.selectEntered.AddListener(OnSelectEntered);
    }

    private void UnbindInteractorEvents()
    {
        _socket.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (!args.interactableObject.transform.TryGetComponent(out SnowLoad snowLoad))
        {
            return;
        }

        SnowDumped?.Invoke(snowLoad.Amount);

        // 선택 중인 채로 Destroy 하면 소켓 상태와 충돌할 수 있어 먼저 소켓에서 뺌
        _socket.interactionManager.SelectExit(_socket, args.interactableObject);
        Destroy(snowLoad.gameObject);
    }
}
