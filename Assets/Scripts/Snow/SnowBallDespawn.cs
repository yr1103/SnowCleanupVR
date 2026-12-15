using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// 손/소켓에 잡히지 않은 눈덩이 충돌 시 제거
/// </summary>
public class SnowBallDespawn : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable _grabInteractable;

    // 놓친 눈덩이는 어디든 닿으면 제거 (하차 소켓 위에서 놓으면 소켓이 먼저 Select해 닿지 않음)
    private void OnCollisionEnter(Collision collision)
    {
        if (_grabInteractable.isSelected)
        {
            return;
        }

        Destroy(gameObject);
    }
}
