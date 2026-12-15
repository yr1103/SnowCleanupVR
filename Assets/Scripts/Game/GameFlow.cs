using System;
using UnityEngine;

/// <summary>
/// 게임 시작/종료 처리. 시작 시 지정 오브젝트를 켜고 타이머 시작, 종료 시 지정 오브젝트를 끄고 종료 통지
/// </summary>
public class GameFlow : MonoBehaviour
{
    [SerializeField] private GameTimer _gameTimer;
    [SerializeField] private GameObject[] _enableOnStart; // 시작 시 켤 오브젝트
    [SerializeField] private GameObject[] _disableOnEnd; // 종료 시 끌 오브젝트

    public bool IsStarted { get; private set; } // 게임 시작 여부
    public bool IsEnded { get; private set; } // 게임 종료 여부
    public event Action GameEnded; // 게임 종료 시 1회 발행

    private void OnEnable()
    {
        _gameTimer.TimeUp += OnTimeUp;
    }

    private void OnDisable()
    {
        _gameTimer.TimeUp -= OnTimeUp;
    }

    /// <summary>
    /// 게임 시작. 이미 시작된 경우 무시
    /// </summary>
    public void StartGame()
    {
        if (IsStarted)
        {
            return;
        }

        IsStarted = true;

        foreach (GameObject target in _enableOnStart)
        {
            target.SetActive(true);
        }

        _gameTimer.StartCountDown();
    }

    /// <summary>
    /// 게임 종료. 시간 종료/체온 0 공용 종료 지점이며 이미 종료된 경우 무시
    /// </summary>
    public void EndGame()
    {
        if (IsEnded)
        {
            return;
        }

        IsEnded = true;

        foreach (GameObject target in _disableOnEnd)
        {
            target.SetActive(false);
        }

        GameEnded?.Invoke();
    }

    private void OnTimeUp()
    {
        EndGame();
    }
}
