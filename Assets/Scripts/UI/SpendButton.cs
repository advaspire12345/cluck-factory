using System.Collections;
using UnityEngine;
using TMPro;

// Spends money. If there is not enough, the money text flashes red.
public class SpendButton : MonoBehaviour
{
    public int cost = 10;
    public TMP_Text moneyText;

    public void Spend()
    {
        if (!GameManager.Instance.SpendMoney(cost))
            StartCoroutine(FlashRed());
    }

    IEnumerator FlashRed()
    {
        moneyText.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        moneyText.color = Color.white;
    }
}
