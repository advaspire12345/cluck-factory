using UnityEngine;
using TMPro;

// Updates the money label whenever GameManager says money changed
public class MoneyUI : MonoBehaviour
{
    public TMP_Text moneyText;

    void Start()
    {
        GameManager.Instance.OnMoneyChanged += UpdateText;  // start listening
        UpdateText(GameManager.Instance.money);             // show starting value
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnMoneyChanged -= UpdateText;  // stop listening
    }

    void UpdateText(int amount)
    {
        moneyText.text = "$" + amount;
    }
}
