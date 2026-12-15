using System;
using UnityEngine;

/// <summary>
/// 체온을 시간에 따라 감소, 모닥불 반경 안에서는 회복. 체온 0 도달 시 게임 종료
/// </summary>
public class ColdSystem : MonoBehaviour
{
    [SerializeField] private GameFlow _gameFlow;
    [SerializeField] private Transform _viewer; // Main Camera
    [SerializeField] private Transform _heatPoint;
    [SerializeField] private float _maxTemperature = 100f;
    [SerializeField] private float _coolingPerSecond = 1.5f; // 모닥불 밖 초당 감소량
    [SerializeField] private float _warmingPerSecond = 10f; // 모닥불 안 초당 회복량
    [SerializeField] private float _heatRadius = 2.5f; // 모닥불 판정 수평 반경

    private float _temperature; // 현재 체온

    public float Temperature => _temperature;
    public event Action<float> TemperatureChanged; // 매 프레임 갱신된 체온과 함께 발행

    private void Awake()
    {
        _temperature = _maxTemperature;
    }

    private void Update()
    {
        if (!_gameFlow.IsStarted || _gameFlow.IsEnded)
        {
            return;
        }

        if (IsNearHeat())
        {
            _temperature = Mathf.Min(_maxTemperature, _temperature + _warmingPerSecond * Time.deltaTime);
        }
        else
        {
            _temperature = Mathf.Max(0f, _temperature - _coolingPerSecond * Time.deltaTime);
        }

        TemperatureChanged?.Invoke(_temperature);

        if (_temperature <= 0f)
        {
            _gameFlow.EndGame();
        }
    }

    private bool IsNearHeat()
    {
        // 키 차이와 무관하게 판정하도록 높이 제외
        Vector3 offset = _viewer.position - _heatPoint.position;
        offset.y = 0f;

        return offset.magnitude <= _heatRadius;
    }
}
