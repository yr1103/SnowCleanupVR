using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 상점 버튼 구매 처리. 골드 부족/구매 완료 품목은 버튼 비활성
/// </summary>
public class ShopUI : MonoBehaviour
{
    [Serializable]
    private class ShopEntry
    {
        [SerializeField] private ShopItemType _type;
        [SerializeField] private string _displayName; // 가격 텍스트에 표시할 품목명
        [SerializeField] private int _price;
        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _priceText;

        [NonSerialized] private bool _isPurchased; // 런타임 전용 구매 여부

        public ShopItemType Type => _type;
        public string DisplayName => _displayName;
        public int Price => _price;
        public Button Button => _button;
        public TextMeshProUGUI PriceText => _priceText;
        public bool IsPurchased => _isPurchased;

        public void MarkPurchased()
        {
            _isPurchased = true;
        }
    }

    [SerializeField] private GoldWallet _goldWallet;
    [SerializeField] private ShopEntry _shovel;
    [SerializeField] private ShopEntry _cart;
    [SerializeField] private ShopEntry _teleport;

    public event Action<ShopItemType> ItemPurchased; // 구매 성공 시 품목과 함께 발행. 지급은 구독자 담당

    private void OnEnable()
    {
        BindButtonEvents();
        _goldWallet.GoldChanged += OnGoldChanged;
    }

    private void OnDisable()
    {
        UnbindButtonEvents();
        _goldWallet.GoldChanged -= OnGoldChanged;
    }

    private void Start()
    {
        ShowPrice(_shovel);
        ShowPrice(_cart);
        ShowPrice(_teleport);

        RefreshButtons(_goldWallet.Gold);
    }

    private void BindButtonEvents()
    {
        _shovel.Button.onClick.AddListener(OnShovelClicked);
        _cart.Button.onClick.AddListener(OnCartClicked);
        _teleport.Button.onClick.AddListener(OnTeleportClicked);
    }

    private void UnbindButtonEvents()
    {
        _shovel.Button.onClick.RemoveListener(OnShovelClicked);
        _cart.Button.onClick.RemoveListener(OnCartClicked);
        _teleport.Button.onClick.RemoveListener(OnTeleportClicked);
    }

    private void OnShovelClicked()
    {
        TryPurchase(_shovel);
    }

    private void OnCartClicked()
    {
        TryPurchase(_cart);
    }

    private void OnTeleportClicked()
    {
        TryPurchase(_teleport);
    }

    private void TryPurchase(ShopEntry entry)
    {
        if (entry.IsPurchased)
        {
            return;
        }

        if (!_goldWallet.TrySpend(entry.Price))
        {
            return;
        }

        entry.MarkPurchased();
        ItemPurchased?.Invoke(entry.Type);
        RefreshButtons(_goldWallet.Gold); // TrySpend의 GoldChanged 갱신 시점엔 구매 여부가 반영 전이라 다시 갱신
    }

    private void OnGoldChanged(int gold)
    {
        RefreshButtons(gold);
    }

    private void RefreshButtons(int gold)
    {
        RefreshButton(_shovel, gold);
        RefreshButton(_cart, gold);
        RefreshButton(_teleport, gold);
    }

    private void RefreshButton(ShopEntry entry, int gold)
    {
        entry.Button.interactable = !entry.IsPurchased && gold >= entry.Price;
    }

    private void ShowPrice(ShopEntry entry)
    {
        entry.PriceText.text = $"{entry.DisplayName} {entry.Price}G";
    }
}
