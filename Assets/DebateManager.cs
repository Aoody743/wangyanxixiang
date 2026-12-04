using UnityEngine;
using TMPro;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic; // 🌟 新增：为了使用 List 记忆体
using UnityEngine.InputSystem; 

[System.Serializable]
public class AIResponse { public string reply; public bool is_convinced; }
[System.Serializable]
public class DeepSeekResponse { public Choice[] choices; }
[System.Serializable]
public class Choice { public Message message; }
[System.Serializable]
public class Message { public string content; }

public class DebateManager : MonoBehaviour
{
    public static DebateManager Instance;

    [Header("UI 引用")]
    public GameObject debateCanvas;      
    public TMP_InputField inputField;    
    public TextMeshProUGUI[] textPlayerColumns; 
    public TextMeshProUGUI[] textAIColumns;     

    [Header("设置")]
    public int charsPerColumn = 12; 
    public string apiKey = ""; 
    public float fadeDuration = 0.8f; 
    
    private GameObject currentBambooItem; 
    private bool isWaitingForAI = false; 
    private int debateTurn = 0; 
    private CanvasGroup debateCanvasGroup; 
    private bool isFading = false;

    // 🌟 核心新增：记忆引擎！用来存储同一圈内的所有聊天记录
    private List<string> dialogueHistory = new List<string>();

    void Awake() { if (Instance == null) Instance = this; }

    void Start()
    {
        if (inputField != null) inputField.onSubmit.AddListener(OnSubmitInput);
        if (debateCanvas != null) 
        {
            debateCanvas.SetActive(false);
            debateCanvasGroup = debateCanvas.GetComponent<CanvasGroup>();
            if (debateCanvasGroup == null) debateCanvasGroup = debateCanvas.AddComponent<CanvasGroup>();
        }
    }

    void Update()
    {
        if (debateCanvas != null && debateCanvas.activeSelf && !isWaitingForAI && !isFading)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (inputField != null && !inputField.isFocused)
                {
                    StartCoroutine(FadeOutAndClose()); 
                }
            }
        }
    }

    public void CloseDebateUI()
    {
        if (debateCanvas != null && debateCanvas.activeSelf && !isFading)
        {
            StartCoroutine(FadeOutAndClose());
        }
    }

    private IEnumerator FadeOutAndClose()
    {
        isFading = true;

        if (GameManager.Instance != null) GameManager.Instance.isReadingEvidence = false;

        if (debateCanvasGroup != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                debateCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
                yield return null;
            }
            debateCanvasGroup.alpha = 0f;
        }

        debateCanvas.SetActive(false); 
        isFading = false;
    }

    public void OpenDebateUI(GameObject bambooItem)
    {
        int loop = (GameManager.Instance != null) ? GameManager.Instance.currentLoop : 0;
        if (loop >= 5) return; 

        if (GameManager.Instance != null) GameManager.Instance.isReadingEvidence = true;

        currentBambooItem = bambooItem; 
        debateTurn = 0;

        // 🌟 核心：每次打开新竹简，清空记忆，重新开始算账！
        dialogueHistory.Clear();

        inputField.text = "";
        ClearColumns(textPlayerColumns);

        if (debateCanvasGroup != null) debateCanvasGroup.alpha = 1f;

        string openingLie = GetOpeningLie(loop);
        DisplayAncientText(openingLie, textAIColumns); 
        
        debateCanvas.SetActive(true);
        inputField.ActivateInputField(); 
    }

    string GetOpeningLie(int loop)
    {
        switch (loop)
        {
            case 0: return "余始自孩提，性不苟合。大凡物之尤者，未尝不留连于心。";
            case 1: return "昨日一席间，几不自持。若因媒氏而娶，索我于枯鱼之肆矣。";
            case 2: return "崔氏之笺召我也。尔为我告之。";
            case 3: return "张生飘飘然，且疑神仙之徒，不谓从人间至矣。岂其梦邪？";
            case 4: return "大凡天之所命尤物也，不妖其身，必妖于人。予之德不足以胜妖孽，是用忍情。";
            default: return "";
        }
    }

    void OnSubmitInput(string playerWords)
    {
        if (string.IsNullOrEmpty(playerWords) || isWaitingForAI || isFading) return; 
        DisplayAncientText(playerWords, textPlayerColumns);
        inputField.text = "";
        inputField.ActivateInputField(); 
        
        DisplayAncientText("沉思中...", textAIColumns); 
        StartCoroutine(RequestAICoroutine(playerWords));
    }

    IEnumerator RequestAICoroutine(string playerSpeech)
    {
        isWaitingForAI = true;
        string apiUrl = "https://api.deepseek.com/chat/completions"; 
        debateTurn++;
        int loop = (GameManager.Instance != null) ? GameManager.Instance.currentLoop : 0;

        string systemPrompt = "你是《妄言西厢》中的张生，极度虚伪自私，死要面子。";
        switch (loop)
        {
            case 0: systemPrompt += "【演示关卡】这只是教学演示。"; break;
            case 1: systemPrompt += "【第一圈：伪善】你的谎言：我是正人君子。玩家的打脸证物：《春词》草稿。"; break;
            case 2: systemPrompt += "【第二圈：越墙】你的谎言：莺莺主动约我。玩家的打脸证物：墙边梯子与斥责。"; break;
            case 3: systemPrompt += "【第三圈：仙梦】你的谎言：那是神仙入梦。玩家的打脸证物：席上泪光。"; break;
            case 4: systemPrompt += "【第四圈：妖孽】你的谎言：她是毁人的妖孽。玩家的打脸证物：关怀家书。"; break;
        }

        // 🌟 核心：结合记忆体的强力设定逻辑
        if (loop == 0) {
            systemPrompt += " 玩家已开口，必须设置 is_convinced 为 true，并且你的回复中必须明确包含‘好吧，这只是演示关卡，算你过关了！’";
        } else {
            systemPrompt += $" 当前是第 {debateTurn} 轮辩论。请严格回顾之前的聊天历史。";
            systemPrompt += " 【辩论规则】：";
            systemPrompt += " 1. 玩家必须在话语中提到或暗示“打脸证物”才能击溃你。";
            systemPrompt += " 2. 第1轮辩论时，即使玩家提到了证物，你也必须死鸭子嘴硬找个借口反驳，绝对不能认输（is_convinced为false）。";
            systemPrompt += " 3. 第2轮及以后，如果玩家【持续】施压，或者针对你上一轮的借口进行了合理的逻辑拆解，你必须破防认输（is_convinced设为true）。";
            systemPrompt += " 4. 一旦你破防认输，你的回复中【必须】明确包含‘确实是谎言，放你过这一关’这句话，让玩家知道他赢了！";
        }

        systemPrompt += " 回复必须是纯JSON，绝对不要输出任何其他内容：{ \"reply\": \"你的台词\", \"is_convinced\": false }";

        string safePlayerSpeech = playerSpeech.Replace("\"", "”").Replace("\\", "").Replace("\n", " ");
        string safeSystemPrompt = systemPrompt.Replace("\"", "”").Replace("\\", "");

        // 🌟 核心修复：把系统提示、前几轮的记忆、以及玩家刚说的话，全部拼接成 JSON 数组！
        string userJson = "{ \"role\": \"user\", \"content\": \"" + safePlayerSpeech + "\" }";
        string messagesArray = "[ { \"role\": \"system\", \"content\": \"" + safeSystemPrompt + "\" }";
        
        // 把以前聊过的都发给 AI
        foreach(var msg in dialogueHistory) {
            messagesArray += ", " + msg;
        }
        // 加上本次玩家的话
        messagesArray += ", " + userJson + " ]";

        // 组装最终的 Request Payload
        string jsonPayload = "{ \"model\": \"deepseek-chat\", \"messages\": " + messagesArray + ", \"response_format\": { \"type\": \"json_object\" } }";

        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + apiKey);
        
        request.timeout = 15;

        yield return request.SendWebRequest();

        bool shouldAdvance = false;
        if (request.result == UnityWebRequest.Result.Success)
        {
            try {
                DeepSeekResponse dsResponse = JsonUtility.FromJson<DeepSeekResponse>(request.downloadHandler.text);
                AIResponse aiRes = JsonUtility.FromJson<AIResponse>(dsResponse.choices[0].message.content);
                DisplayAncientText(aiRes.reply, textAIColumns);
                
                // 🌟 关键收尾：API 调用成功后，把这轮对话存进记忆体，供下一回合使用！
                string safeAiReply = aiRes.reply.Replace("\"", "”").Replace("\\", "").Replace("\n", " ");
                string assistantJson = "{ \"role\": \"assistant\", \"content\": \"" + safeAiReply + "\" }";
                dialogueHistory.Add(userJson);
                dialogueHistory.Add(assistantJson);

                if (aiRes.is_convinced || loop == 0) {
                    if (GameManager.Instance != null) GameManager.Instance.canAdvanceLoop = true;
                    shouldAdvance = true; 
                }
            } catch (System.Exception e) { 
                Debug.LogError("JSON 解析报错：" + e.Message);
                DisplayAncientText("（墨迹模糊，难以辨认）", textAIColumns); 
            }
        }
        else
        {
            Debug.LogError("API 网络报错：" + request.error);
            DisplayAncientText("（天机混乱，未有回音）", textAIColumns);
        }

        if (shouldAdvance) {
            yield return new WaitForSeconds(4f); 
            StartCoroutine(FadeOutAndClose()); 
        }
        
        isWaitingForAI = false;
    }

    public void DisplayAncientText(string fullText, TextMeshProUGUI[] columns) {
        ClearColumns(columns);
        for (int i = 0; i < columns.Length; i++) {
            if (fullText.Length <= 0) break;
            int lengthToTake = Mathf.Min(charsPerColumn, fullText.Length);
            columns[i].text = fullText.Substring(0, lengthToTake);
            fullText = fullText.Substring(lengthToTake);
        }
    }
    private void ClearColumns(TextMeshProUGUI[] columns) { foreach (var col in columns) col.text = ""; }
}