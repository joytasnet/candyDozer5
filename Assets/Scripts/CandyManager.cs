using System.Collections;
using UnityEngine;
using TMPro;

public class CandyManager : MonoBehaviour
{
    const int DefaultCandyAmount = 30;
    const int RecoverySeconds = 10;
    public int candy = DefaultCandyAmount;
    int counter;
    public TextMeshProUGUI amountText;

    public void ConsumeCandy()
    {
        if (candy > 0) candy--;
    }
    public int GetCandyAmount()
    {
        return candy;
    }
    public void AddCandy(int amount)
    {
        candy += amount;
    }

    
    void DrawAmout()
    {
        string label = "Candy : " + candy;
        if (counter > 0) label = label + " (" + counter + "s)";
        amountText.text = label;
    }

    void Update()
    {
        if (candy < DefaultCandyAmount && counter <= 0)
        {
            StartCoroutine(RecoverCandy());

        }
        DrawAmout();
    }
    IEnumerator RecoverCandy()
    {
        counter = RecoverySeconds;
        while (counter > 0)
        {
            yield return new WaitForSeconds(1.0f);
            counter--;
        }
        candy++;
    }
}
