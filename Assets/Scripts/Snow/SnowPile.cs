using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// 눈 더미 Hover 강조, Select 시 눈덩이를 생성해 선택한 손에 쥐여줌
/// </summary>
public class SnowPile : MonoBehaviour
{
    [SerializeField] private XRSimpleInteractable _interactable;
    [SerializeField] private Renderer _targetRenderer;
    [SerializeField] private Color _hoverColor = Color.yellow;
    [FormerlySerializedAs("_snowLoadPrefab")]
    [SerializeField] private XRGrabInteractable _snowBallPrefab;
    [SerializeField] private Transform _spawnParent; // 런타임 생성 눈덩이를 모아둘 부모

    private Color _originalColor;

    private void Awake()
    {
        CacheOriginalColor();
    }

    private void OnEnable()
    {
        BindInteractableEvents();
    }

    private void OnDisable()
    {
        UnbindInteractableEvents();
    }

    private void BindInteractableEvents()
    {
        _interactable.firstHoverEntered.AddListener(OnFirstHoverEntered);
        _interactable.lastHoverExited.AddListener(OnLastHoverExited);
        _interactable.selectEntered.AddListener(OnSelectEntered);
    }

    private void UnbindInteractableEvents()
    {
        _interactable.firstHoverEntered.RemoveListener(OnFirstHoverEntered);
        _interactable.lastHoverExited.RemoveListener(OnLastHoverExited);
        _interactable.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void OnFirstHoverEntered(HoverEnterEventArgs args)
    {
        SetColor(_hoverColor);
    }

    private void OnLastHoverExited(HoverExitEventArgs args)
    {
        if (_interactable.isSelected)
        {
            return;
        }

        SetColor(_originalColor);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        IXRSelectInteractor interactor = args.interactorObject;
        Transform attachTransform = interactor.GetAttachTransform(_interactable);

        // 더미는 쥔 상태로 남지 않게 선택을 끊고, 같은 손에 새 눈덩이 선택을 넘김
        _interactable.interactionManager.SelectExit(interactor, _interactable);
        XRGrabInteractable snowBall = Instantiate(_snowBallPrefab, attachTransform.position, attachTransform.rotation, _spawnParent);
        _interactable.interactionManager.SelectEnter(interactor, snowBall);
    }

    private void SetColor(Color color)
    {
        _targetRenderer.material.color = color;
    }

    private void CacheOriginalColor()
    {
        _originalColor = _targetRenderer.material.color;
    }
}
