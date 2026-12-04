using UnityEngine;
using TMPro;
using System.Collections;

public class PostUIPlaybackManager : MonoBehaviour
{
    public static PostUIPlaybackManager Instance;

    [Header("底部字幕组件")]
    public TextMeshProUGUI subtitleText; 
    
    [Header("动画设置")]
    public float fadeDuration = 0.5f; 

    private string queuedSubtitle = ""; 
    private bool playIntroVoiceNext = false; 
    private Coroutine currentSubtitleCoroutine; 

    void Awake() { if (Instance == null) Instance = this; }

    void Start() 
    { 
        if (subtitleText != null) 
        {
            Color c = subtitleText.color;
            c.a = 0f;
            subtitleText.color = c;
            subtitleText.enabled = false; 
        }
    }

    public void PrepareFeedback(string subtitle, bool isIntroVoice)
    {
        queuedSubtitle = subtitle;
        playIntroVoiceNext = isIntroVoice;
    }

    public void TriggerFeedbackNow()
    {
        int currentLoop = GameManager.Instance.currentLoop;
        
        // 🌟 核心判断修复：只要是第 5 圈（最后一圈），且读的不是开场书，就是大结局！
        // （假设你的 allLoops 长度是 6，最后一圈的 index 就是 5）
        bool isGameEnding = (!playIntroVoiceNext) && (currentLoop == 5);
        
        AudioClip playedClip = null;

        if (AudioManager.Instance != null) 
        {
            if (playIntroVoiceNext) playedClip = AudioManager.Instance.PlayLoopStartVoice(currentLoop);
            else playedClip = AudioManager.Instance.PlayPostUIVoice(currentLoop);
        }

        ShowSubtitle(queuedSubtitle, ResolveSubtitleDuration(playedClip, queuedSubtitle), isGameEnding);
        
        queuedSubtitle = ""; 
        playIntroVoiceNext = false; 
    }

    public void ShowSubtitle(string text, float duration = 5f, bool isGameEnding = false)
    {
        if (subtitleText == null || string.IsNullOrEmpty(text)) 
        {
            // 如果连字幕文本都没有，但又是大结局，那就直接触发结局！
            if (isGameEnding && OutroSequenceManager.Instance != null)
            {
                OutroSequenceManager.Instance.StartOutro();
            }
            return;
        }

        if (currentSubtitleCoroutine != null) StopCoroutine(currentSubtitleCoroutine);
        currentSubtitleCoroutine = StartCoroutine(SubtitleRoutine(text, duration, isGameEnding));
    }

    private float ResolveSubtitleDuration(AudioClip clip, string text)
    {
        if (clip != null && clip.length > 0.05f)
        {
            return clip.length;
        }

        return string.IsNullOrEmpty(text) ? 0f : 5f;
    }

    private IEnumerator SubtitleRoutine(string text, float totalDuration, bool isGameEnding)
    {
        subtitleText.text = text;
        subtitleText.enabled = true;
        Color c = subtitleText.color;

        float safeDuration = Mathf.Max(totalDuration, 0.1f);
        float fadeInLength = Mathf.Min(fadeDuration, safeDuration * 0.5f);
        float fadeOutLength = Mathf.Min(fadeDuration, safeDuration - fadeInLength);
        float holdLength = Mathf.Max(0f, safeDuration - fadeInLength - fadeOutLength);

        float timer = 0f;
        while (timer < fadeInLength) { timer += Time.deltaTime; c.a = Mathf.Lerp(0f, 1f, timer / fadeInLength); subtitleText.color = c; yield return null; }
        c.a = 1f; subtitleText.color = c;

        if (holdLength > 0f)
        {
            yield return new WaitForSeconds(holdLength);
        }

        timer = 0f;
        while (timer < fadeOutLength) { timer += Time.deltaTime; c.a = Mathf.Lerp(1f, 0f, timer / fadeOutLength); subtitleText.color = c; yield return null; }
        c.a = 0f; subtitleText.color = c;
        
        subtitleText.enabled = false;
        subtitleText.text = "";

        // 🌟 终极使命：字幕彻底消失后，如果这是大结局，立刻召唤闭幕导演！
        if (isGameEnding && OutroSequenceManager.Instance != null)
        {
            OutroSequenceManager.Instance.StartOutro();
        }
    }
}
