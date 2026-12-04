using UnityEngine;
using TMPro;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic; 
using UnityEngine.InputSystem; 
using UnityEngine.UI; // 🌟 新增：为了使用 ScrollRect 滚动组件

[System.Serializable]
public class SoulAIResponse { public string reply; }
[System.Serializable]
public class SoulDeepSeekResponse { public SoulChoice[] choices; }
[System.Serializable]
public class SoulChoice { public SoulMessage message; }
[System.Serializable]
public class SoulMessage { public string role; public string content; }

public class OutroSequenceManager : MonoBehaviour
{
    public static OutroSequenceManager Instance;

    [Header("API 设置")]
    public string apiKey = ""; 
    public string apiUrl = "https://api.deepseek.com/chat/completions";

    [Header("UI 引用 - 对话环节")]
    public GameObject soulDialoguePanel; 
    public TextMeshProUGUI soulConvoText;   
    public TMP_InputField soulInputField;  
    public TextMeshProUGUI soulCounterText; 
    public ScrollRect soulScrollRect; // 🌟 新增：挂载你刚才新建的 Scroll View

    [Header("UI 引用 - 剧情演出")]
    public GameObject outroCanvas;       
    public CanvasGroup backgroundGroup;  
    public TextMeshProUGUI normalText;   
    public TextMeshProUGUI titleText;    

    [Header("时间控制")]
    public float fadeInTime = 1.5f;
    public float displayTime = 4.0f;
    public float fadeOutTime = 1.5f;

    private bool canExit = false;
    private int messageCount = 0;       
    private const int MAX_MESSAGES = 5; 
    private bool isWaitingForAI = false;

    private List<SoulMessage> dialogueHistory = new List<SoulMessage>();

    void Awake() { if (Instance == null) Instance = this; }

    void Start()
    {
        if (outroCanvas != null) outroCanvas.SetActive(false);
        if (titleText != null) titleText.gameObject.SetActive(false);
        if (normalText != null) normalText.gameObject.SetActive(false);
        if (soulDialoguePanel != null) soulDialoguePanel.SetActive(false);
        
        if (soulInputField != null) soulInputField.onSubmit.AddListener(OnSubmitInput);
    }

    void Update()
    {
        if (canExit && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            DoSelfDestruct(); 
        }
    }

    public void StartOutro()
    {
        StartCoroutine(PlayOutroSequence());
    }

    // 🌟 核心新增：强制滚动到底部的协程
    private IEnumerator ScrollToBottom()
    {
        // 必须等一帧，让 Unity 先把 UI 的排版撑开，然后再去滚
        yield return new WaitForEndOfFrame();
        if (soulScrollRect != null)
        {
            soulScrollRect.verticalNormalizedPosition = 0f; // 0 就是最底部，1 是最顶部
        }
    }

    private IEnumerator PlayOutroSequence()
    {
        outroCanvas.SetActive(true);
        backgroundGroup.alpha = 0f;
        yield return FadeCanvasGroup(backgroundGroup, 0f, 1f, 2f);
        yield return new WaitForSeconds(1f);

        soulDialoguePanel.SetActive(true);
        soulConvoText.text = ""; 
        messageCount = 0;
        dialogueHistory.Clear();
        
        UpdateCounterText();
        soulInputField.text = "";
        soulInputField.ActivateInputField(); 

        string regretfulPrompt = "你是唐代传奇《莺莺传》及其改编《西厢记》中的主角张生，也就是妄言西厢回廊里被困住的灵魂。";
        regretfulPrompt += "之前的轮回你一直在虚伪、自私地寻找借口，用‘妖孽’‘天命’来推卸责任。";
        regretfulPrompt += "但现在，你已经被真相击垮了。当你直面那张绝笔信，所有的防御都崩溃了。";
        regretfulPrompt += "此时此刻，你不是在狡辩，你是被无尽的孤独、后悔和愧疚淹没的灵魂。你深深地后悔当初的所作所为。";
        regretfulPrompt += "你明白自己将被永远困在这个‘借口’的回廊里，赎罪永远。";
        regretfulPrompt += "你不再需要遵循 JSON 格式回复，请用最真实、凄惨、后悔的语言，和玩家进行这最后的对话。你不知道玩家是谁，他只是你在这死寂中感受到的最后一点暖意或审判。";
        regretfulPrompt += "你的台词必须符合一个深度悔恨、孤独永远的悲剧男子的形象。";

        dialogueHistory.Add(new SoulMessage { role = "system", content = regretfulPrompt });

        soulConvoText.text = "<color=#999>张生的声音...</color>\n（一声凄惨的长叹）\n原来... 我才是那只妖。我欺了莺莺，也欺了天，到头来，把自己也骗进了这一滩枯鱼之肆里。";
        
        StartCoroutine(ScrollToBottom()); // 🌟 刷新开场白后滚到底部

        while (messageCount < MAX_MESSAGES)
        {
            if (!soulInputField.isFocused && !isWaitingForAI) soulInputField.ActivateInputField(); 
            yield return null; 
        }

        soulInputField.DeactivateInputField();
        soulInputField.gameObject.SetActive(false); 
        soulCounterText.text = "<color=red>对话终结</color>";

        string finalReply = "\n\n<color=red>张生离世前的妄言...</color>\n（他的身影彻底坍塌）\n你要走了吗？不... 别留我一个人在这里！我知错了！求你... 将我也埋在那长安的春风里罢……哪怕是，死在那里的枯草下也成呐……莺莺……莺莺……不！别让我一个人——！";
        soulConvoText.text += finalReply;
        
        StartCoroutine(ScrollToBottom()); // 🌟 刷新绝笔后滚到底部

        yield return new WaitForSeconds(6f); 
        
        soulDialoguePanel.SetActive(false);

        normalText.gameObject.SetActive(true);
        yield return ShowText(normalText, "长安的春风依旧，普救寺的西厢却已荒芜。\n门，再也没有打开过。\n崔氏早已在现世中释怀，\n而张生，将永远被困在这条名为“借口”的回廊里。");

        yield return ShowText(normalText, "剧本改编自 \n唐·元稹《莺莺传》\n千年之后，妄言休休。");

        normalText.gameObject.SetActive(false);
        titleText.gameObject.SetActive(true);
        yield return FadeText(titleText, 0f, 1f, fadeInTime);
        yield return new WaitForSeconds(displayTime + 1f); 
        yield return FadeText(titleText, 1f, 0f, fadeOutTime);
        titleText.gameObject.SetActive(false);

        normalText.gameObject.SetActive(true);
        yield return ShowText(normalText, "<b>游戏设计</b>\n无底协和\n\n<b>特别鸣谢</b>\n极光君\n\n<b>技术与素材声明</b>\n穿透回廊的旧时回音与部分视觉残影，\n由人工智能辅助重塑。");
        yield return ShowText(normalText, "感谢屏幕前的你\n参与进了这段历史的最后一幕。\n无论是审判还是温暖，\n都将是张生永远的救赎或惩罚。");
        yield return ShowText(normalText, "也感谢你参与了我的第一款游戏\n在我的历史中画下了\n浓墨重彩的一笔");

        yield return FadeText(normalText, 0f, 1f, fadeInTime, "《莺莺传：妄言西厢》\n执念已消，回廊关闭。我们将永别于此。");
        
        canExit = true; 

        yield return new WaitForSeconds(4f); 
        DoSelfDestruct(); 
    }

    private void OnSubmitInput(string playerSpeech)
    {
        if (string.IsNullOrEmpty(playerSpeech) || isWaitingForAI || messageCount >= MAX_MESSAGES) return;

        soulInputField.text = ""; 
        
        string safeSpeech = playerSpeech.Replace("\"", "”").Replace("\\", "").Replace("\n", " ");
        soulConvoText.text += $"\n\n<color=#fff>留言...</color>\n{safeSpeech}";

        messageCount++;
        UpdateCounterText();
        dialogueHistory.Add(new SoulMessage { role = "user", content = safeSpeech });

        StartCoroutine(ScrollToBottom()); // 🌟 玩家说话后滚到底部
        StartCoroutine(RequestSoulAICoroutine(safeSpeech));
    }

    private void UpdateCounterText()
    {
        if (soulCounterText != null) 
            soulCounterText.text = $"留言剩余: {MAX_MESSAGES - messageCount}/{MAX_MESSAGES}";
    }

    IEnumerator RequestSoulAICoroutine(string playerSpeech)
    {
        isWaitingForAI = true;
        soulInputField.DeactivateInputField(); 

        string payloadJson = "{ \"model\": \"deepseek-chat\", \"messages\": [";
        foreach (var msg in dialogueHistory)
        {
            payloadJson += $"{{ \"role\": \"{msg.role}\", \"content\": \"{msg.content.Replace("\"", "”")}\" }},";
        }
        payloadJson = payloadJson.TrimEnd(',');
        payloadJson += "] }";

        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(payloadJson);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + apiKey);
        
        request.timeout = 15;

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try {
                SoulAIResponse aiRes = new SoulAIResponse();
                SoulDeepSeekResponse chatRes = JsonUtility.FromJson<SoulDeepSeekResponse>(request.downloadHandler.text);
                aiRes.reply = chatRes.choices[0].message.content.Trim();

                string safeReply = aiRes.reply.Replace("\"", "”").Replace("\\", "").Replace("\n", " ");
                soulConvoText.text += $"\n\n<color=#999>张生的忏悔...</color>\n{safeReply}";
                dialogueHistory.Add(new SoulMessage { role = "assistant", content = safeReply });
                
                StartCoroutine(ScrollToBottom()); // 🌟 AI 回复后滚到底部
                soulInputField.ActivateInputField(); 

            } catch { soulConvoText.text += "\n（执念混乱，墨迹消散）"; soulInputField.ActivateInputField(); StartCoroutine(ScrollToBottom()); }
        }
        else
        {
            Debug.LogError("API 网络报错：" + request.error);
            soulConvoText.text += "\n（天机混乱，未有回音）";
            soulInputField.ActivateInputField();
            StartCoroutine(ScrollToBottom());
        }

        isWaitingForAI = false;
    }

    private void DoSelfDestruct()
    {
        canExit = false; 

        PlayerPrefs.SetInt("GameOver_LockedPermanently", 1);
        PlayerPrefs.Save();

        Debug.Log("【轮回闭合】执念彻底消散。游戏自动关闭。");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#endif
    }

    private IEnumerator ShowText(TextMeshProUGUI tmp, string content)
    {
        tmp.text = content;
        yield return FadeText(tmp, 0f, 1f, fadeInTime);
        yield return new WaitForSeconds(displayTime);
        yield return FadeText(tmp, 1f, 0f, fadeOutTime);
        yield return new WaitForSeconds(1f); 
    }

    private IEnumerator FadeText(TextMeshProUGUI tmp, float start, float end, float duration, string content = null)
    {
        if (content != null) tmp.text = content;
        float timer = 0f;
        Color c = tmp.color;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Lerp(start, end, timer / duration);
            tmp.color = c;
            yield return null;
        }
        c.a = end;
        tmp.color = c;
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, end, timer / duration);
            yield return null;
        }
        cg.alpha = end;
    }
}