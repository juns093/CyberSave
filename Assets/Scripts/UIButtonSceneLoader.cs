using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIButtonSceneLoader : MonoBehaviour
{
    [Header("Scene")]
    public string SceneName;

    [Header("SFX")]
    public AudioSource AudioSource;   
    public AudioClip ClickSfx;        
    public float DelayOverride = -1f;

    [Header("UI Button (선택)")]
    public Button TargetButton;       
    public Button QuitButton;         

    bool _loading;
    bool _quitting;

    void Awake()
    {
        if (AudioSource == null) TryGetComponent(out AudioSource);
        if (TargetButton != null) TargetButton.onClick.AddListener(OnButtonClicked);
        if (QuitButton != null) QuitButton.onClick.AddListener(OnQuitButtonClicked);
    }

    public void OnButtonClicked()
    {
        if (_loading || _quitting) return;
        if (string.IsNullOrWhiteSpace(SceneName))
        {
            Debug.LogError("[UIButtonSceneLoader] SceneName이 비어 있습니다.");
            return;
        }
        _loading = true;
        StartCoroutine(PlaySfxThenLoad());
    }

    public void OnQuitButtonClicked()
    {
        if (_loading || _quitting) return;
        _quitting = true;
        StartCoroutine(PlaySfxThenQuit());
    }

    System.Collections.IEnumerator PlaySfxThenLoad()
    {
        float wait = 0f;

        if (AudioSource != null && ClickSfx != null)
        {
            AudioSource.PlayOneShot(ClickSfx);
            wait = ClickSfx.length;
        }

        if (DelayOverride >= 0f) wait = DelayOverride;

        if (wait > 0f) yield return new WaitForSecondsRealtime(wait);

        SceneManager.LoadScene(SceneName);
    }

    System.Collections.IEnumerator PlaySfxThenQuit()
    {
        float wait = 0f;

        if (AudioSource != null && ClickSfx != null)
        {
            AudioSource.PlayOneShot(ClickSfx);
            wait = ClickSfx.length;
        }

        if (DelayOverride >= 0f) wait = DelayOverride;

        if (wait > 0f) yield return new WaitForSecondsRealtime(wait);

        // 애디터와 빌드에서 종료 처리 분기
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
    #else
        Application.Quit(); // 빌드에서 종료
    #endif
    }
}