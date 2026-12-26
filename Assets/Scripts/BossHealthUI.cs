using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    [Header("Bind")]
    public Boss Target;                 
    [Header("UI")]
    public Slider Slider;               
    public Image Fill;                  
    public Gradient FillColor;          
    public Canvas CanvasGroup;          
    public float SmoothSpeed = 8f;

    float _target01 = 1f;

    void OnEnable()
    {
        Bind(Target);
    }

    public void Bind(Boss boss)
    {
        if (Target != null) Target.OnHealthChanged -= OnBossHealthChanged;
        Target = boss;
        if (Target != null) Target.OnHealthChanged += OnBossHealthChanged;

        ImmediateRefresh();
        SetVisible(Target != null);
    }

    void OnDisable()
    {
        if (Target != null) Target.OnHealthChanged -= OnBossHealthChanged;
    }

    void OnBossHealthChanged(int current, int max)
    {
        _target01 = max > 0 ? (float)current / max : 0f;
    }

    void Update()
    {
        if (Slider == null) return;

        float v = Mathf.Lerp(Slider.value, _target01, Time.unscaledDeltaTime * SmoothSpeed);
        Slider.value = v;

        if (Fill != null && FillColor != null) Fill.color = FillColor.Evaluate(v);
        
        if (CanvasGroup != null)
        {
            bool visible = Target != null;
            CanvasGroup.enabled = visible;
            if (CanvasGroup.gameObject != null) CanvasGroup.gameObject.SetActive(visible);
        }
    }

    void ImmediateRefresh()
    {
        if (Target == null || Slider == null) return;
        _target01 = Target != null && Target.CurrentHealth >= 0
            ? (float)Target.CurrentHealth / Mathf.Max(1, GetMax(Target))
            : 0f;
        Slider.value = _target01;
        if (Fill != null && FillColor != null) Fill.color = FillColor.Evaluate(_target01);
    }

    int GetMax(Boss b) => (int)b.GetType().GetField("MaxHealth", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b);

    void SetVisible(bool visible)
    {
        if (CanvasGroup == null) return;
        
        CanvasGroup.enabled = visible;
        if (CanvasGroup.gameObject != null) CanvasGroup.gameObject.SetActive(visible);
    }
}