using UnityEngine;

public class RNGService : MonoBehaviour
{
    public int GetRandomSymbolIndex(int symbolCount)
    {
        if (symbolCount <= 0)
        {
            return -1;
        }

        return Random.Range(0, symbolCount);
    }
}
