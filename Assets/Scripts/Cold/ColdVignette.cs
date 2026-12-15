using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

/// <summary>
/// 체온이 시작 임계 이하이면 체온이 낮을수록 시야를 좁히는 비네팅 적용, 임계 초과 시 해제
/// </summary>
public class ColdVignette : MonoBehaviour, ITunnelingVignetteProvider
{
    private const float MAX_APERTURE = 1f; // 비네팅 효과 없음.

    [SerializeField] private TunnelingVignetteController _controller;
    [SerializeField] private ColdSystem _coldSystem;
    [SerializeField] private GameFlow _gameFlow;
    [SerializeField] private float _startTemperature = 50f; // 비네팅 시작 체온
    [SerializeField] private float _minAperture = 0.3f; // 체온 0 기준
    [SerializeField] private VignetteParameters _parameters = new VignetteParameters(); // apertureSize는 체온으로 런타임 갱신

    public VignetteParameters vignetteParameters => _parameters;

    private void OnEnable()
    {
        _coldSystem.TemperatureChanged += OnTemperatureChanged;
        _gameFlow.GameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        _coldSystem.TemperatureChanged -= OnTemperatureChanged;
        _gameFlow.GameEnded -= OnGameEnded;
    }

    // 같은 provider 중복 Begin은 기록 하나로 유지됨
    private void OnTemperatureChanged(float temperature)
    {
        if (temperature > _startTemperature)
        {
            _controller.EndTunnelingVignette(this);
            return;
        }

        _parameters.apertureSize = Mathf.Lerp(_minAperture, MAX_APERTURE, temperature / _startTemperature);
        _controller.BeginTunnelingVignette(this);
    }

    // 결과 화면을 가리지 않도록 해제. 종료 후 체온 이벤트가 없어 다시 Begin되지 않음
    private void OnGameEnded()
    {
        _controller.EndTunnelingVignette(this);
    }
}
