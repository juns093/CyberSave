using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TalkNPC : MonoBehaviour
{
    [Header("설정")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private KeyCode interactKey = KeyCode.E;         // 대화 시작/종료
    [SerializeField] private KeyCode advanceKey = KeyCode.Return;     // 다음 대사(Enter)
    [SerializeField] private DialogueUI dialogueUI;

    [Header("대사")]
    [TextArea] public string[] lines; // 인스펙터에서 순서대로 입력

    [Header("사운드")]
    public AudioSource AudioSource;       // 비워두면 자동으로 GetComponent 시도
    public AudioClip AdvanceSfx;          // 엔터로 대사 넘길 때 재생할 사운드
    [Range(0f, 1f)] public float AdvanceVolume = 1f;

    private Transform player;
    private bool isTalking;
    private int lineIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
        isTalking = false;
        lineIndex = 0;
        if (dialogueUI != null) dialogueUI.Hide();

        if (AudioSource == null) TryGetComponent(out AudioSource);
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null || dialogueUI == null) return;

        // 대화 시작/종료 토글 (E)
        if (Input.GetKeyDown(interactKey))
        {
            if (!isTalking) StartTalk();
            else EndTalk();
            return;
        }

        // 대화 중일 때 Enter로 다음 대사
        if (isTalking && (Input.GetKeyDown(advanceKey) || Input.GetKeyDown(KeyCode.KeypadEnter)))
        {
            // 사운드 재생
            if (AudioSource != null && AdvanceSfx != null)
                AudioSource.PlayOneShot(AdvanceSfx, AdvanceVolume);

            lineIndex++;
            if (lines != null && lineIndex < lines.Length)
            {
                dialogueUI.Show(lines[lineIndex]);
            }
            else
            {
                EndTalk();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            player = other.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            player = null;
            EndTalk();
        }
    }

    private void StartTalk()
    {
        isTalking = true;
        lineIndex = 0;
        string first = (lines != null && lines.Length > 0) ? lines[0] : string.Empty;
        dialogueUI.Show(first);
    }

    private void EndTalk()
    {
        if (!isTalking) return;
        isTalking = false;
        if (dialogueUI != null && dialogueUI.IsOpen) dialogueUI.Hide();
    }
}