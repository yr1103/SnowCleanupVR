using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 게임 종료 시 플레이어 정면에 결과 패널 표시, 재시작 버튼 처리
/// </summary>
public class ResultUI : MonoBehaviour
{
    [SerializeField] private GameFlow _gameFlow;
    [SerializeField] private SnowScore _snowScore;
    [SerializeField] private GoldWallet _goldWallet;
    [SerializeField] private GameObject _panel; // 시작 시 비활성인 결과 Canvas
    [SerializeField] private TextMeshProUGUI _snowText;
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Transform _viewer; // Main Camera
    [SerializeField] private float _showDistance = 1f; // viewer 정면 표시 거리
    [SerializeField] private float _belowEyeHeight = 0.2f; // 눈높이보다 내릴 거리

    private void OnEnable()
    {
        _gameFlow.GameEnded += OnGameEnded;
        BindButtonEvents();
    }

    private void OnDisable()
    {
        _gameFlow.GameEnded -= OnGameEnded;
        UnbindButtonEvents();
    }

    private void BindButtonEvents()
    {
        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    private void UnbindButtonEvents()
    {
        _restartButton.onClick.RemoveListener(OnRestartClicked);
    }

    private void OnGameEnded()
    {
        _snowText.text = $"Snow {_snowScore.TotalSnow}";
        _goldText.text = $"Gold {_goldWallet.Gold}";

        PlaceInFrontOfViewer();
        _panel.SetActive(true);
    }

    private void PlaceInFrontOfViewer()
    {
        // 고개 숙임/젖힘과 무관하게 정면에 두도록 수평 방향만 사용
        Vector3 forward = Vector3.ProjectOnPlane(_viewer.forward, Vector3.up).normalized;

        _panel.transform.position = _viewer.position + forward * _showDistance + Vector3.down * _belowEyeHeight;
        // 캔버스 앞면은 로컬 -Z라 패널 forward를 viewer→패널 방향과 맞춰야 viewer를 향함
        _panel.transform.rotation = Quaternion.LookRotation(forward);
    }

    private void OnRestartClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
