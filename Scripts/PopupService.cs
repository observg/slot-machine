using TMPro;
using UnityEngine;

public class PopupService : MonoBehaviour
{
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TMP_Text popupText;

    public void Show(string message)
    {
        popupText.text = message;
        popupPanel.SetActive(true);

        CancelInvoke(nameof(Hide));
        Invoke(nameof(Hide), 1.5f);
    }

    public void Hide()
    {
        popupPanel.SetActive(false);
    }
}
