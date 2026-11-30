using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainGame : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private GameService gameService;
    [SerializeField] private BettingHandler bettingHandler;
    [SerializeField] private BalanceHandler balanceHandler;

    [Header ("Text References")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winText;

    [Header ("Winning Payline Highlights")]
    [SerializeField] private GameObject[] paylineHighlights;

    [Header ("Button References")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button betUpButton;
    [SerializeField] private Button betDownButton;

    //Connect to the spin-finished event (Subscribe)
    private void OnEnable()
    {
        if (gameService != null)
        {
            gameService.SpinFinished += RefreshUI;
        }
    }

    //Disconnect when this script is disabled (Unsubscribe)
    private void OnDisable()
    {
        if (gameService != null)
        {
            gameService.SpinFinished -= RefreshUI;
        }
    }

    private void Start()
    {
        RefreshUI();
    }

    public void SpinButtonPressed()
    {
        if (!gameService.CanSpin)
            return;
        gameService.Spin();
        RefreshUI();
    }

    public void BetUpButtonPressed()
    {
        if (!gameService.CanSpin)
            return;

        bettingHandler.IncreaseBet();
        RefreshUI();
    }

    public void BetDownButtonPressed()
    {
        if (!gameService.CanSpin)
            return;

        bettingHandler.DecreaseBet();
        RefreshUI();
    }

    private void RefreshUI()
    {
        balanceText.text =
        "Credits: " + balanceHandler.CurrentBalance;

        betText.text =
        "Bet/Line: " + bettingHandler.CurrentBet + " | Total: " + gameService.TotalWager;

        winText.text =
        "Win: " + gameService.LastWinAmount;

        //Update the winning line highlights
        for (int i = 0; i < paylineHighlights.Length; i++)
        {
            if (paylineHighlights[i] != null)
            {
                paylineHighlights[i].SetActive(gameService.WasLineWinner(i));
            }
        }

        //Enable or disable betting and spin controls
        bool ready = gameService.CanSpin;

        if (spinButton != null)
            spinButton.interactable = ready;

        if (betUpButton != null)
            betUpButton.interactable = ready;

        if (betDownButton != null)
            betDownButton.interactable = ready;
    }
    //Added personally so I don't have to click the button every time.
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (!gameService.CanSpin)
            return;
            gameService.Spin();
            RefreshUI();
        }
    }
}
