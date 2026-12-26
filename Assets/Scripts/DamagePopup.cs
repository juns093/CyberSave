using UnityEngine;
using UnityEngine.UI;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] Text text;
    [SerializeField] float lifetime = 0.7f;
    [SerializeField] float floatUpSpeed = 1.5f;
    [SerializeField] Color startColor;
    [SerializeField] Color endColor;

    float t;

    void Awake()
    {
        if (text == null) text = GetComponentInChildren<Text>(true);
        if (text != null)
        {
            text.enabled = true;
            text.text = string.Empty; 
            text.color = startColor;
        }
        t = 0f;
    }

    public void Show(int damage)
    {
        if (text == null) text = GetComponentInChildren<Text>(true);
        if (text != null)
        {
            text.text = damage.ToString();
            text.color = startColor;
            text.enabled = true;
        }
        t = 0f;
        gameObject.SetActive(true);
    }

    void Update()
    {
        
        t += Time.unscaledDeltaTime;
        transform.position += Vector3.up * floatUpSpeed * Time.unscaledDeltaTime;
        if (text != null) text.color = Color.Lerp(startColor, endColor, t / lifetime);
        if (t >= lifetime)
        {
            Destroy(transform.root.gameObject); 
        }

    }
}