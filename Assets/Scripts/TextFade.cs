using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TextFade : MonoBehaviour
{
    public Text tmpText;
    public float fadeSpeed = 2f;
    public float visibleAlpha = 1f;
    public float hiddenAlpha = 0f;

    private bool playerInRange = false;

    private void Start()
    {
        if (tmpText == null)
            tmpText = GetComponent<Text>();

        SetAlpha(hiddenAlpha);
    }

    private void Update()
    { 
       float targetAlpha = playerInRange ? visibleAlpha : hiddenAlpha;
        Color currentColor = tmpText.color;
        float newAlpha = Mathf.Lerp(currentColor.a, targetAlpha, Time.unscaledDeltaTime * fadeSpeed);
        tmpText.color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void SetAlpha(float alpha)
    {
        Color c = tmpText.color;
        tmpText.color = new Color(c.r, c.g, c.b, alpha);
    }
}   
