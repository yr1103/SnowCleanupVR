using UnityEngine;

/// <summary>
/// 운반 중인 눈덩이 하나의 눈 양
/// </summary>
public class SnowLoad : MonoBehaviour
{
    [SerializeField] private int _amount = 1; // 하차 시 집계되는 눈 양

    public int Amount => _amount;
}
