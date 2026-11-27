using UnityEngine;
using System;

// Holds the player's money. There is only ONE GameManager in the scene.
public class GameManager : MonoBehaviour
{
    // Any script can reach it with GameManager.Instance
    public static GameManager Instance;

    public int money = 0;

    // Other scripts "listen" to this to know when money changes
    public event Action<int> OnMoneyChanged;

    void Awake()
    {
        // If a second GameManager appears, remove it
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        OnMoneyChanged?.Invoke(money);
    }

    // Returns true if the player could afford it
    public bool SpendMoney(int amount)
    {
        if (money < amount) return false;
        money -= amount;
        OnMoneyChanged?.Invoke(money);
        return true;
    }
}
