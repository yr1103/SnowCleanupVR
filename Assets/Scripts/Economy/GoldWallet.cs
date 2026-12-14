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

    /// <summary>보유 골드가 가격 이상이면 차감 후 GoldChanged 발행</summary>
    /// <param name="price">차감할 골드</param>
    /// <returns>차감 성공 여부. 골드 부족 시 false이며 보유 골드는 변경되지 않음</returns>
    public bool TrySpend(int price)
    {
        if (Gold < price)
        {
            return false;
        }

        Gold -= price;
        GoldChanged?.Invoke(Gold);
        return true;
    }

    private void OnSnowDumped(int amount)
    {
        Gold += amount * _goldPerSnow;
        GoldChanged?.Invoke(Gold);
    }
}
