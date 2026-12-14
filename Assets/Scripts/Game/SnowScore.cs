using UnityEngine;

/// <summary>
/// 하차한 눈 양 누적
/// </summary>
public class SnowScore : MonoBehaviour
{
    [SerializeField] private DumpSocket _dumpSocket;

    public int TotalSnow { get; private set; } // 지금까지 하차한 눈 양 합계

    private void OnEnable()
    {
        _dumpSocket.SnowDumped += OnSnowDumped;
    }

    private void OnDisable()
    {
        _dumpSocket.SnowDumped -= OnSnowDumped;
    }

    private void OnSnowDumped(int amount)
    {
        TotalSnow += amount;
    }
}
