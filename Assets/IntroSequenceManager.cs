using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class IntroSequenceManager : MonoBehaviour
{
    [Header("UI 组件")]
    public CanvasGroup introCanvasGroup; 
    public TextMeshProUGUI introText;    
    public TextMeshProUGUI hintText;     
    
    [Header("开场文本段落")]
    [TextArea(3, 5)]
    public string[] introSentences;      
    
    [Header("时间节奏")]
    public float fadeInTime = 1.5f;      
    public float displayTime = 3.5f;     
    public float fadeOutTime = 1.0f;     

    private int currentIndex = 0;        
    private bool isManualMode = false;   

    void Start()
    {
        if (hintText != null)
        {
            hintText.text = "自动播放中...\n按 [N] [M] 随时接管";
        }
        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        introCanvasGroup.alpha = 1f; 

        while (currentIndex < introSentences.Length)
        {
            // 1. 设置当前要显示的文本
            if (currentIndex == introSentences.Length - 1) 
            {
                introText.text = introSentences[currentIndex] + "\n\n<b><size=150%>《莺莺传：妄言西厢》</size></b>\n<size=50%>按 [M] 或 [空格键] 醒来...</size>";
            }
            else
            {
                introText.text = introSentences[currentIndex];
            }

            // 2. 文字显示：一旦开启手动模式，瞬间全亮
            if (isManualMode)
            {
                SetTextAlpha(1f);
            }
            else
            {
                yield return FadeTextAlpha(0f, 1f, fadeInTime);
            }
            
            // 3. 等待输入 or 自动倒计时
            float timer = 0f;
            int moveDirection = 0; 

            while (true)
            {
                if (Keyboard.current != null)
                {
                    // 玩家按下前进键
                    if (Keyboard.current.mKey.wasPressedThisFrame || 
                        Keyboard.current.spaceKey.wasPressedThisFrame || 
                        Keyboard.current.enterKey.wasPressedThisFrame)
                    {
                        isManualMode = true;
                        moveDirection = 1;
                        break;
                    }
                    // 玩家按下后退键
                    else if (Keyboard.current.nKey.wasPressedThisFrame)
                    {
                        isManualMode = true;
                        moveDirection = -1;
                        break;
                    }
                }

                // 如果没被接管，依然走自动倒计时
                if (!isManualMode)
                {
                    timer += Time.deltaTime;
                    if (timer >= displayTime)
                    {
                        moveDirection = 1; 
                        break;
                    }
                }

                yield return null; 
            }

            // 更新 UI 提示
            if (isManualMode && hintText != null)
            {
                hintText.text = "手动控制模式\n按 [N] [M] 翻页";
            }

            // 4. 文字消失：瞬间消失
            if (isManualMode)
            {
                SetTextAlpha(0f);
            }
            else
            {
                yield return FadeTextAlpha(1f, 0f, fadeOutTime);
                yield return new WaitForSeconds(0.2f); 
            }

            // 5. 更新阅读进度
            currentIndex += moveDirection;
            if (currentIndex < 0) currentIndex = 0;

            // 🌟 核心修复：防抖与按键状态重置！
            // 强制等待 0.1 秒，让 Unity 刷新帧状态，避免 wasPressedThisFrame 在同一帧内连续判定为真！
            // 同时也让瞬间的文字切换有一点点视觉缓冲，不会太生硬。
            if (isManualMode)
            {
                yield return new WaitForSeconds(0.1f); 
            }
        }

        // 剧情播完，关闭提示 UI，淡出黑幕进入游戏
        if (hintText != null) hintText.gameObject.SetActive(false);
        yield return FadeOutAndStartGame();
    }

    private void SetTextAlpha(float alpha)
    {
        Color color = introText.color;
        color.a = alpha;
        introText.color = color;
    }

    private IEnumerator FadeTextAlpha(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;
        Color color = introText.color;
        while (timer < duration)
        {
            if (Keyboard.current != null && (
                Keyboard.current.mKey.wasPressedThisFrame || 
                Keyboard.current.nKey.wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame || 
                Keyboard.current.enterKey.wasPressedThisFrame))
            {
                isManualMode = true;
                break;
            }

            timer += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            introText.color = color;
            yield return null;
        }
        
        color.a = endAlpha;
        introText.color = color;
    }

    private IEnumerator FadeOutAndStartGame()
    {
        float timer = 0f;
        while (timer < 2f)
        {
            timer += Time.deltaTime;
            introCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / 2f);
            yield return null;
        }
        
        introCanvasGroup.gameObject.SetActive(false);
    }
}