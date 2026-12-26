using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerUI : MonoBehaviour
{
    [Header("UI - Images")]
    [SerializeField] Image[] HealthIcons;
    [SerializeField] Image[] StaminaIcons;

    public void ValidateUIRefs()
    {
        if (HealthIcons == null || HealthIcons.Length == 0)
            Debug.LogError("[PlayerUI] HealthIcons가 비어있습니다. 인스펙터에서 Image 배열을 지정하세요.");
        else
        {
            for (int i = 0; i < HealthIcons.Length; i++)
                if (HealthIcons[i] == null)
                    Debug.LogError($"[PlayerUI] HealthIcons[{i}]가 null입니다. 인스펙터에서 Image를 지정하세요.");
        }

        if (StaminaIcons == null || StaminaIcons.Length == 0)
            Debug.LogError("[PlayerUI] StaminaIcons가 비어있습니다. 인스펙터에서 Image 배열을 지정하세요.");
        else
        {
            for (int i = 0; i < StaminaIcons.Length; i++)
                if (StaminaIcons[i] == null)
                    Debug.LogError($"[PlayerUI] StaminaIcons[{i}]가 null입니다. 인스펙터에서 Image를 지정하세요.");
        }
    }

    public void UpdateHealthUI(int health, int maxHealth)
    {
        if (HealthIcons == null || HealthIcons.Length == 0) return;

        int showCount = Mathf.Clamp(maxHealth, 0, HealthIcons.Length);
        for (int i = 0; i < HealthIcons.Length; i++)
        {
            var img = HealthIcons[i];
            if (img == null) continue;

            img.gameObject.SetActive(i < showCount);

            var c = img.color;
            c.a = (i < health) ? 1f : 0f;
            img.color = c;
        }
        Canvas.ForceUpdateCanvases();
    }

    public void UpdateStaminaUI(int stamina, int maxStamina)
    {
        if (StaminaIcons == null || StaminaIcons.Length == 0) return;

        int showCount = Mathf.Clamp(maxStamina, 0, StaminaIcons.Length);
        for (int i = 0; i < StaminaIcons.Length; i++)
        {
            var img = StaminaIcons[i];
            if (img == null) continue;

            img.gameObject.SetActive(i < showCount);

            var c = img.color;
            c.a = (i < stamina) ? 1f : 0f;
            img.color = c;
        }

        Canvas.ForceUpdateCanvases();
    }
}