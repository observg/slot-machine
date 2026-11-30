using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReelHandler : MonoBehaviour
{
    [Header("Symbol Setup")]
    [SerializeField] private Image[] symbolImages;
    [SerializeField] private SymbolData[] symbols;
    [SerializeField] private RNGService rngService;

    [Header("Scrolling Reel Setup")]
    [SerializeField] private GameObject spinningReels;
    [SerializeField] private RectTransform[] reelStrips;
    [SerializeField] private Image reelCellPrefab;

    [Header("Grid Dimensions")]
    [SerializeField] private int columnCount = 5;
    [SerializeField] private float cellHeight = 120f;
    [SerializeField] private float cellSpacing = 12f;

    [Header("Spin Animations")]
    [SerializeField] private float firstReelStopTime = 1.25f;
    [SerializeField] private float delayBetweenReels = 0.35f;

    [Header("Travel Distance")]
    [SerializeField] private int baseTravelCells = 12;
    [SerializeField] private int additionalTravelCellsPerReel = 3;

    // Holds the actual 25 symbol result
    private int[] currentResults;

    private void Awake()
    {
        currentResults = new int[25];

        if (spinningReels != null)
        {
            spinningReels.SetActive(false);
        }
    }

    //Make sure the reel setup is valid before charing a wager
    public bool IsConfigured()
    {
        if (
            symbolImages == null ||
            symbolImages.Length != 25 ||
            symbols == null ||
            symbols.Length == 0 ||
            rngService == null ||
            spinningReels == null ||
            reelStrips == null ||
            reelStrips.Length != 5 ||
            reelCellPrefab == null ||
            columnCount != 5 ||
            cellHeight <= 0 ||
            cellSpacing < 0 ||
            baseTravelCells < 1 ||
            additionalTravelCellsPerReel < 0 ||
            firstReelStopTime <= 0 ||
            delayBetweenReels < 0
        )
        {
            return false;
        }

        for (int i = 0; i < symbolImages.Length; i++)
        {
            if (symbolImages[i] == null)
                return false;
        }

        for (int i = 0; i < symbols.Length; i++)
        {
            if (symbols[i] == null || symbols[i].sprite == null)
                return false;
        }

        return true;
    }

    // Determine every actual result
    private void GenerateResults()
    {
        for (int i = 0; i < currentResults.Length; i++)
        {
            currentResults[i] = rngService.GetRandomSymbolIndex(symbols.Length);
        }
    }

    //How far should the reel travel
    private int GetTravelCells(int column)
    {
        return baseTravelCells + column * additionalTravelCellsPerReel;
    }

    //How Long should this reel take before it stops
    private float GetStopTime(int column)
    {
        return firstReelStopTime + column * delayBetweenReels;
    }

    //Build scroll;ing strip for a single reel
    private void BuildReelStrip(int column)
    {
        RectTransform strip = reelStrips[column];

        //Hide and remove cells from the previous spin
        for (int i = strip.childCount - 1; i >= 0; i--)
        {
            GameObject oldCell = strip.GetChild(i).gameObject;
            oldCell.SetActive(false);
            Destroy(oldCell);
        }

        strip.anchoredPosition = Vector2.zero;

        int travelCells = GetTravelCells(column);
        int totalCells = travelCells + 5;

        float cellStep = cellHeight + cellSpacing;

        for (int i = 0; i < totalCells; i++)
        {
            int symbolIndex;

            if (i < travelCells)
            {
                symbolIndex = (i + column * 2) % symbols.Length;
            }
            else
            {
                //Final five symbols come from the real result
                int row = i - travelCells;

                int resultIndex = row * columnCount + column;

                symbolIndex = currentResults[resultIndex];
            }

            //Create a new Image from the prefab
            Image cell = Instantiate(reelCellPrefab, strip, false);

            cell.gameObject.name = "Reel Cell_" + i;

            cell.sprite = symbols[symbolIndex].sprite;
            cell.raycastTarget = false;

            RectTransform rect = cell.rectTransform;

            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);

            rect.sizeDelta = new Vector2(250f, cellHeight);

            rect.anchoredPosition = new Vector2(0f, -i * cellStep);
        }
    }

    //Run reel animation
    public IEnumerator SpinAnimated()
    {
        if (!IsConfigured())
        {
            Debug.LogError("ReelHandler is not configured!");
            yield break;
        }

        //Determine final outcome
        GenerateResults();

        //Create the five long symbol strips
        for (int column = 0; column < columnCount; column++)
        {
            BuildReelStrip(column);
        }

        //Display the scrolling layer
        spinningReels.SetActive(true);

        float elapsedTime = 0f;

        float totalDuration = GetStopTime(columnCount - 1);

        //Animate until final reel has stopped
        while (elapsedTime < totalDuration)
        {
            for (int column = 0; column < columnCount; column++)
            {
                float duration = GetStopTime(column);

                //progress from 0 to 1
                float progress = Mathf.Clamp01(elapsedTime / duration);

                //Slow down near the end
                float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

                float finalDistance = GetTravelCells(column) * (cellHeight + cellSpacing);

                float newY = Mathf.Lerp(0f, finalDistance, easedProgress);

                reelStrips[column].anchoredPosition = new Vector2(0f, newY);
            }
            //Continue to next rendered frame
            yield return null;

            elapsedTime += Time.deltaTime;
        }

        //Set every reel to its exact final position
        for (int column = 0; column < columnCount; column++)
        {
            float finalDistance = GetTravelCells(column) * (cellHeight + cellSpacing);

            reelStrips[column].anchoredPosition = new Vector2(0f, finalDistance);
        }
        //Update the original 25 image grid
        ShowFinalResults();

        //Hide the animation layer
        spinningReels.SetActive(false);
    }
    //Reveal the actual result for stopped column
    private void ShowFinalResults()
    {
        for (int i = 0; i < symbolImages.Length; i++)
        {
            int symbolIndex = currentResults[i];

            symbolImages[i].sprite = symbols[symbolIndex].sprite;
        }
    }

    //Used by GameService script to check paylines
    public int GetSymbolIndexAt(int slotIndex)
    {
        return currentResults[slotIndex];
    }

    //Return the correct multiplier based on match count
    public int GetMultiplier(int symbolIndex, int matchingCount)
    {
        SymbolData symbol = symbols[symbolIndex];

        switch (matchingCount)
        {
            case 3:
                return symbol.threeOfAKindMultiplier;

            case 4:
                return symbol.fourOfAKindMultiplier;
            
            case 5:
                return symbol.fiveOfAKindMultiplier;

            default:
                return 0;
        }
    }

    public string GetSymbolName(int symbolIndex)
    {
        return symbols[symbolIndex].symbolName;
    }
}
