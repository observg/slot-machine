using UnityEngine;

public class BettingHandler : MonoBehaviour
{
    [SerializeField] private int[] betOptions = {1, 2, 5, 10 , 20};

    private int currentBetIndex = 0;

    public int CurrentBet
    {
        get
        {
            return betOptions[currentBetIndex];
        }
    }

    public void IncreaseBet()
    {
        if (currentBetIndex < betOptions.Length - 1)
        {
            currentBetIndex++;
        }
    }

    public void DecreaseBet()
    {
        if (currentBetIndex > 0)
        {
            currentBetIndex--;
        }
    }
}
