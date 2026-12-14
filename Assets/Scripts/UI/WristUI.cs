using TMPro;
using UnityEngine;

/// <summary>
/// 왼손 UI에 보유 골드/남은 시간/체온 표시
/// </summary>
public class WristUI : MonoBehaviour
{
    [SerializeField] private GoldWallet _goldWallet;
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private GameTimer _gameTimer;
    [SerializeField] private TextMeshProUGUI _timeText;
    [SerializeField] private ColdSystem _coldSystem;
    [SerializeField] private TextMeshProUGUI _temperatureText;

    private void OnEnable()
    {
        _goldWallet.GoldChanged += OnGoldChanged;
        _gameTimer.TimeChanged += OnTimeChanged;
        _coldSystem.TemperatureChanged += OnTemperatureChanged;
    }

    private void OnDisable()
    {
        _goldWallet.GoldChanged -= OnGoldChanged;
        _gameTimer.TimeChanged -= OnTimeChanged;
        _coldSystem.TemperatureChanged -= OnTemperatureChanged;
    }

    private void Start()
    {
        OnGoldChanged(_goldWallet.Gold);
        OnTimeChanged(_gameTimer.RemainingSeconds);
        OnTemperatureChanged(_coldSystem.Temperature);
    }

    private void OnGoldChanged(int gold)
    {
        _goldText.text = $"Gold {gold}";
    }

    private void OnTimeChanged(int seconds)
    {
        _timeText.text = $"Time {seconds / 60}:{seconds % 60:00}";
    }

    private void OnTemperatureChanged(float temperature)
    {
        _temperatureText.text = $"Temp {(int)temperature}";
    }
}
