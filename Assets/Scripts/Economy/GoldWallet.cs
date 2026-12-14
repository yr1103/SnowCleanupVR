using System;
using UnityEngine;

/// <summary>
/// 눈 하차량에 비례해 골드 적립
/// </summary>
public class GoldWallet : MonoBehaviour
{
    [SerializeField] private DumpSocket _dumpSocket;
    [SerializeField] private int _goldPerSnow = 10; // 눈 양 1당 지급 골드

    /// <summary>현재 보유 골드. 눈 하차 시에만 증가</summary>
    public int Gold { get; private set; }

    /// <summary>골드 변경 시 변경 후 보유 골드와 함께 발행</summary>
    public event Action<int> GoldChanged;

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
        Gold += amount * _goldPerSnow;
        GoldChanged?.Invoke(Gold);
    }
}
