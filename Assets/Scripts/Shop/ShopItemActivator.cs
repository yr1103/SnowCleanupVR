using UnityEngine;

/// <summary>
/// 지정 품목 구매 시 대상 오브젝트 활성화
/// </summary>
public class ShopItemActivator : MonoBehaviour
{
    [SerializeField] private ShopUI _shopUI;
    [SerializeField] private ShopItemType _itemType;
    [SerializeField] private GameObject _target;

    private void OnEnable()
    {
        _shopUI.ItemPurchased += OnItemPurchased;
    }

    private void OnDisable()
    {
        _shopUI.ItemPurchased -= OnItemPurchased;
    }

    private void OnItemPurchased(ShopItemType itemType)
    {
        if (itemType != _itemType)
        {
            return;
        }

        _target.SetActive(true);
    }
}
