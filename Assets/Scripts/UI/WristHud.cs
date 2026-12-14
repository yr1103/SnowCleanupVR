using TMPro;
using UnityEngine;

/// <summary>
/// 왼손 HUD에 보유 골드 표시
/// </summary>
public class WristHud : MonoBehaviour
{
    private const string GOLD_FORMAT = "Gold {0}";

    [SerializeField] private GoldWallet _goldWallet;
    [SerializeField] private TMP_Text _goldText;

    private void OnEnable()
    {
        _goldWallet.GoldChanged += OnGoldChanged;
    }

    private void OnDisable()
    {
        _goldWallet.GoldChanged -= OnGoldChanged;
    }

    private void Start()
    {
        OnGoldChanged(_goldWallet.Gold);
    }

    private void OnGoldChanged(int gold)
    {
        _goldText.text = string.Format(GOLD_FORMAT, gold);
    }
}
