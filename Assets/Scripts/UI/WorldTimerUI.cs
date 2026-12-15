using TMPro;
using UnityEngine;

/// <summary>
/// World Space 안내 Canvas에 남은 시간 표시
/// </summary>
public class WorldTimerUI : MonoBehaviour
{
    [SerializeField] private GameTimer _gameTimer;
    [SerializeField] private TextMeshProUGUI _timeText;

    private void OnEnable()
    {
        _gameTimer.TimeChanged += OnTimeChanged;
    }

    private void OnDisable()
    {
        _gameTimer.TimeChanged -= OnTimeChanged;
    }

    private void Start()
    {
        OnTimeChanged(_gameTimer.RemainingSeconds);
    }

    private void OnTimeChanged(int seconds)
    {
        _timeText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }
}
