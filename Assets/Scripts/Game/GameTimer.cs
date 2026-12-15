using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 제한 시간을 1초 단위로 감소시키고 남은 시간/시간 종료 통지
/// </summary>
public class GameTimer : MonoBehaviour
{
    [SerializeField] private int _timeLimitSeconds = 300;

    private int _remainingSeconds; // 남은 시간

    public int RemainingSeconds => _remainingSeconds;
    public event Action<int> TimeChanged; // 1초 감소마다 남은 시간과 함께 발행
    public event Action TimeUp; // 남은 시간이 0이 되면 1회 발행

    private void Awake()
    {
        _remainingSeconds = _timeLimitSeconds;
    }

    /// <summary>
    /// 제한 시간 감소 시작. 중복 호출 방지는 GameFlow.StartGame 담당
    /// </summary>
    public void StartCountDown()
    {
        StartCoroutine(CountDown());
    }

    private IEnumerator CountDown()
    {
        while (_remainingSeconds > 0)
        {
            yield return new WaitForSeconds(1f);
            _remainingSeconds--;
            TimeChanged?.Invoke(_remainingSeconds);
        }

        TimeUp?.Invoke();
    }
}
