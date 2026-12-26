using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("대화 UI 참조")]
    [SerializeField] private GameObject panel;   
    [SerializeField] private Text messageText;   

    public bool IsOpen => panel != null && panel.activeSelf;

    public void Show(string message)
    {
        if (messageText != null) messageText.text = message;
        if (panel != null && !panel.activeSelf) panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null && panel.activeSelf) panel.SetActive(false);
    }
}
