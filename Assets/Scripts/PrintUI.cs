using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class PrintUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image promptImage;
    [SerializeField] private Canvas promptCanvas;

    [Header("Player Detection")]
    [SerializeField] private string playerTag = "Player";

    [Header("Auto Hide By Distance (선택)")]
    [SerializeField] private float hideDistance = 0f;

    private Transform player; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        SetPromptVisible(false);

        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {

        if (hideDistance > 0f && player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist > hideDistance)
            {
                player = null;
                SetPromptVisible(false);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            player = other.transform;
            SetPromptVisible(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            player = null;
            SetPromptVisible(false);
        }
    }

    private void SetPromptVisible(bool visible)
    {
        if (promptCanvas != null)
        {
            
            promptCanvas.enabled = visible;
            promptCanvas.gameObject.SetActive(visible);
        }

        if (promptImage != null)
        {
            promptImage.enabled = visible;
        }
    }
}