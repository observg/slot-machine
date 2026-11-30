using System.ComponentModel;
using UnityEngine;
using System;
using System.Collections;

public class GameService : MonoBehaviour
{
    [SerializeField] private ReelHandler reelHandler;
    [SerializeField] private BettingHandler bettingHandler;
    [SerializeField] private BalanceHandler balanceHandler;
    [SerializeField] private GameStateHandler gameStateHandler;
    [SerializeField] private PopupService popupService;

    //5 horizontal paylines
    private readonly int[][] paylines =
    {
        new int[] {0, 1, 2, 3, 4},
        new int[] {5, 6, 7, 8, 9},
        new int[] {10, 11, 12, 13, 14},
        new int[] {15, 16, 17, 18, 19},
        new int[] {20, 21, 22, 23, 24}
    };

    private bool[] lastWinningLines = new bool[5];
    public int LastWinAmount { get; private set; }

    //Announce when the spin finishes
    public event Action SpinFinished;

    public int PaylineCount
    {
        get { return paylines.Length; }
    }

    public int TotalWager
    {
        get {return bettingHandler.CurrentBet * PaylineCount; }
    }

    public bool CanSpin
    {
        get { return gameStateHandler.CanSpin; }
    }

    public bool WasLineWinner(int lineIndex)
    {
        if (lineIndex <0 || lineIndex >= lastWinningLines.Length)
        {
            return false;
        }

        return lastWinningLines[lineIndex];
    }

    public void Spin()
    {
        if (!gameStateHandler.CanSpin)
        {
            return;
        }

        if (!reelHandler.IsConfigured())
        {
            popupService.Show("Reels are not configured!");
            return;
        }

        //Save the bet before the animation
        int betPerLine = bettingHandler.CurrentBet;
        int totalWager = TotalWager;

        if (!balanceHandler.TrySpend(totalWager))
        {
            popupService.Show("Not enough Credits!");
            return;
        }

        LastWinAmount = 0;

        //Clear the previous winning lines
        for (int i = 0; i < lastWinningLines.Length; i++)
        {
            lastWinningLines[i] = false;
        }

        //Lock game while spinning
        gameStateHandler.SetState(GameStateHandler.GameState.Spinning);

        //Start animated spin
        StartCoroutine(SpinSequence(betPerLine));
    }

    //Wait for the reels, then evaluate result
    private IEnumerator SpinSequence(int betPerLine)
    {
        //Wait until all five reels stop
        yield return StartCoroutine(reelHandler.SpinAnimated());
    
        //Now evaluate the 5 paylines    
        LastWinAmount = CalculateTotalPayout(betPerLine);

        if (LastWinAmount > 0)
        {
            balanceHandler.AddCredits(LastWinAmount);

            popupService.Show(
                "WIN! " + LastWinAmount + " credits"
            );
        }
        else
        {
            popupService.Show("No win");
        }

        //Another spin can now start
        gameStateHandler.SetState(GameStateHandler.GameState.Ready);

        //Tell any listening scripts that the spin is complete
        SpinFinished?.Invoke();
    }

    private int CalculateTotalPayout(int betPerLine)
    {
        int totalPayout = 0;
        // Check all five paylines
        for (int line = 0; line < paylines.Length; line++)
        {
            int[] currentPayline = paylines[line];

            int firstSymbol = reelHandler.GetSymbolIndexAt(currentPayline[0]);

            int matchingCount = 1;

            //count consecutive matches from the left
            for (int position = 1; position < currentPayline.Length; position++)
            {
                int symbolIndex = reelHandler.GetSymbolIndexAt(currentPayline[position]);

                if (symbolIndex == firstSymbol)
                {
                    matchingCount++;
                }
                else
                {
                    break;
                }
            }

            // A line wins if 3, 4, or 5 match
            if (matchingCount >= 3)
            {
                int multiplier = reelHandler.GetMultiplier(firstSymbol,matchingCount);

                int linePayout = betPerLine * multiplier;

                totalPayout += linePayout;

                lastWinningLines[line] = true;

                Debug.Log("Payline " + (line + 1) + " won " + linePayout + " credits!");
            }
        }

        return totalPayout;
    }
}
