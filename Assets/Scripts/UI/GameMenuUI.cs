using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 게임 메뉴 Canvas. 시작 카운트다운 후 게임 시작, 시작 후 재시작/종료 처리
/// </summary>
public class GameMenuUI : MonoBehaviour
{
    [SerializeField] private GameFlow _gameFlow;
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private TextMeshProUGUI _countdownText;
    [SerializeField] private GameObject _playingPanel;
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _startQuitButton; // 시작 패널의 게임 종료
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _playingQuitButton; // 시작 후 패널의 게임 종료
    [SerializeField] private int _startDelaySeconds = 5; // 시작 클릭 후 게임 시작까지 대기

    private void OnEnable()
    {
        BindButtonEvents();
    }

    private void OnDisable()
    {
        UnbindButtonEvents();
    }

    private void Start()
    {
        _startPanel.SetActive(true);
        _countdownText.gameObject.SetActive(false);
        _playingPanel.SetActive(false);
    }

    private void BindButtonEvents()
    {
        _startButton.onClick.AddListener(OnStartClicked);
        _startQuitButton.onClick.AddListener(OnQuitClicked);
        _restartButton.onClick.AddListener(OnRestartClicked);
        _playingQuitButton.onClick.AddListener(OnQuitClicked);
    }

    private void UnbindButtonEvents()
    {
        _startButton.onClick.RemoveListener(OnStartClicked);
        _startQuitButton.onClick.RemoveListener(OnQuitClicked);
        _restartButton.onClick.RemoveListener(OnRestartClicked);
        _playingQuitButton.onClick.RemoveListener(OnQuitClicked);
    }

    private void OnStartClicked()
    {
        // 시작 패널을 바로 꺼서 카운트다운 중복 시작 방지
        _startPanel.SetActive(false);
        _countdownText.gameObject.SetActive(true);
        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        for (int seconds = _startDelaySeconds; seconds > 0; seconds--)
        {
            _countdownText.text = $"{seconds}초 뒤 시작합니다";
            yield return new WaitForSeconds(1f);
        }

        _countdownText.gameObject.SetActive(false);
        _gameFlow.StartGame();
        _playingPanel.SetActive(true);
    }

    private void OnRestartClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }
}
