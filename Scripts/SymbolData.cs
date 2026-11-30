using UnityEngine;

[CreateAssetMenu(fileName = "New Symbol", menuName = "Slot Game/Symbol")]
public class SymbolData : ScriptableObject
{
    public string symbolName;
    public Sprite sprite;
    public int threeOfAKindMultiplier = 2;
    public int fourOfAKindMultiplier = 5;
    public int fiveOfAKindMultiplier = 10;
}