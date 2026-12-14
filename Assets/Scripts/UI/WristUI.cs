using TMPro;
using UnityEngine;

/// <summary>
/// 왼손 UI에 보유 골드/남은 시간 표시
/// </summary>
public class WristHud : MonoBehaviour
{
    [SerializeField] private GoldWallet _goldWallet;
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private GameTimer _gameTimer;
    [SerializeField] private TextMeshProUGUI _timeText;

    private void OnEnable()
    {
        _goldWallet.GoldChanged += OnGoldChanged;
        _gameTimer.TimeChanged += OnTimeChanged;
    }

    private void OnDisable()
    {
        _goldWallet.GoldChanged -= OnGoldChanged;
        _gameTimer.TimeChanged -= OnTimeChanged;
    }

    private void Start()
    {
        OnGoldChanged(_goldWallet.Gold);
        OnTimeChanged(_gameTimer.RemainingSeconds);
    }

    private void OnGoldChanged(int gold)
    {
        _goldText.text = $"Gold {gold}";
    }

    private void OnTimeChanged(int seconds)
    {
        _timeText.text = $"Time {seconds / 60}:{seconds % 60:00}";
    }
}
