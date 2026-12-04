using UnityEngine;
using TMPro; 
using UnityEngine.UI; 
using UnityEngine.InputSystem; 
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("证物显示 UI Panel")]
    public GameObject evidenceUIPanel; 
    public CanvasGroup uiCanvasGroup; 

    [Header("UI 文本组件")]
    public TextMeshProUGUI truthTextTMP; 
    public TextMeshProUGUI closeGuideText; 
    public GameObject keyEvidenceHint; 

    [Header("通关提示 UI")]
    public GameObject allClearHint; 

    [Header("动画设置")]
    public float fadeDuration = 0.5f;
    private bool isFading = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        ResponsiveUILayout.ApplySceneLayout();

        if (evidenceUIPanel != null) evidenceUIPanel.SetActive(false);
        if (keyEvidenceHint != null) keyEvidenceHint.SetActive(false);
        if (allClearHint != null) allClearHint.SetActive(false);
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (evidenceUIPanel != null && evidenceUIPanel.activeSelf && !isFading)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StartCoroutine(FadeOutUI());
            }
        }
    }

    public void ShowEvidenceUI(string truthText, bool isKeyEvidence)
    {
        if (isFading || evidenceUIPanel == null) return;

        if (truthTextTMP != null) truthTextTMP.text = truthText;
        if (keyEvidenceHint != null) keyEvidenceHint.SetActive(isKeyEvidence);
        if (closeGuideText != null) closeGuideText.text = "按 [空格键] 收起";

        if (GameManager.Instance != null) GameManager.Instance.isReadingEvidence = true;

        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true; 

        StartCoroutine(FadeInUI()); 
    }

    private IEnumerator FadeInUI()
    {
        isFading = true;
        evidenceUIPanel.SetActive(true);

        if (uiCanvasGroup != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                uiCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
                yield return null;
            }
            uiCanvasGroup.alpha = 1f;
        }
        
        isFading = false;
    }

    private IEnumerator FadeOutUI()
    {
        isFading = true;

        if (uiCanvasGroup != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                uiCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
                yield return null;
            }
            uiCanvasGroup.alpha = 0f;
        }

        evidenceUIPanel.SetActive(false); 
        
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false; 
        
        isFading = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.isReadingEvidence = false;

            // 🌟🌟🌟 核心修改：无论哪一圈，关掉纸条后统一交给播放管理器！
            // 绝不在 UI 层面抢答大结局！
            if (PostUIPlaybackManager.Instance != null)
            {
                PostUIPlaybackManager.Instance.TriggerFeedbackNow();
            }
        }
    }
    
    public void CloseEvidenceUI()
    {
        if (evidenceUIPanel != null && evidenceUIPanel.activeSelf && !isFading)
        {
            StartCoroutine(FadeOutUI());
        }
    }
}
