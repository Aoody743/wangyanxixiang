using UnityEngine;
using System.Collections; 
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro; // 🌟 核心修复：加上了这一句，系统就能认识 TextMeshProUGUI 了！
using StarterAssets;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("当前进度状态")]
    public int currentLoop = 0;
    public bool isReadingEvidence = false; 
    
    // 改为“是否允许进入下一圈”（由 AI 辩论系统决定）
    public bool canAdvanceLoop = false; 

    [System.Serializable]
    public class LoopData
    {
        public string loopName; 
        public List<GameObject> loopProps; 
    }

    [Header("全剧本配置")]
    public List<LoopData> allLoops;

    [Header("全局光照控制")]
    public Light mainSun;
    public float lightTransitionDuration = 2.5f; 

    [Header("窗口与鼠标")]
    public bool launchInWindowedMode = true;
    public int windowedWidth = 1600;
    public int windowedHeight = 900;

    private Coroutine lightTransitionCoroutine;  
    private StarterAssetsInputs starterAssetsInputs;
    private Vector2Int lastWindowedResolution;

    void Awake() { if (Instance == null) Instance = this; }

    void Start() 
    { 
        starterAssetsInputs = FindObjectOfType<StarterAssetsInputs>();
        ApplyWindowMode();
        LockGameplayCursor();

        // 🌟🌟🌟 核心封锁：检查游戏是否已被终极留言环节永久封锁！🌟🌟🌟
        // （叙事自我摧毁逻辑）
        if (PlayerPrefs.HasKey("GameOver_LockedPermanently"))
        {
            // 如果已经被标记为自我关停，跳过一切启动逻辑
            // 如果有 OutroSequenceManager，让它直接黑屏淡入并显示最后一句话
            if (OutroSequenceManager.Instance != null)
            {
                // 在这里我们强制切到闭幕
                GameObject outroCanvas = OutroSequenceManager.Instance.outroCanvas;
                if (outroCanvas != null)
                {
                    outroCanvas.SetActive(true);
                    CanvasGroup bg = OutroSequenceManager.Instance.backgroundGroup;
                    if (bg != null) bg.alpha = 1f; // 彻底黑屏

                    TextMeshProUGUI nt = OutroSequenceManager.Instance.normalText;
                    if (nt != null)
                    {
                        nt.gameObject.SetActive(true);
                        nt.text = "執念已消，此地永寂。\n妄言西廂已逝，無妄可言。\n我们将永别于此。";
                    }
                }
            }
            // 不要更新场景状态，让游戏就停在一块黑布里
            Debug.Log("【轮回彻底粉碎】執念已消。游戏自我摧毁封锁生效中。");
            return; 
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        UpdateSceneState(); 
    }

    void Update()
    {
        HandleWindowAndCursorShortcuts();

        // ==========================================
        // 唯一新增的一行：防打字误触！
        // 如果正在看竹简（也就是 UI 开着），直接退出 Update，不管 P 键！
        if (isReadingEvidence) return;
        // ==========================================

        // 保留的 P 键作弊跳关功能（原封不动）
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log("【作弊模式】按下 P 键，强行进入下一圈！");
            AdvanceToNextLoop(); 
        }
    }

    private void ApplyWindowMode()
    {
        if (!launchInWindowedMode)
        {
            return;
        }

        int maxWidth = Mathf.Max(960, Display.main.systemWidth - 120);
        int maxHeight = Mathf.Max(540, Display.main.systemHeight - 120);
        int targetWidth = Mathf.Clamp(windowedWidth, 960, maxWidth);
        int targetHeight = Mathf.Clamp(windowedHeight, 540, maxHeight);

        Screen.fullScreen = false;
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
        lastWindowedResolution = new Vector2Int(targetWidth, targetHeight);
    }

    private void HandleWindowAndCursorShortcuts()
    {
        if (starterAssetsInputs == null)
        {
            starterAssetsInputs = FindObjectOfType<StarterAssetsInputs>();
        }

        TrackWindowedResolution();

        if (IsFullscreenTogglePressed())
        {
            ToggleFullscreen();
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnlockGameplayCursor();
        }

        if (isReadingEvidence)
        {
            UnlockGameplayCursor();
            return;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            LockGameplayCursor();
        }
    }

    private void TrackWindowedResolution()
    {
        if (!Screen.fullScreen && Screen.fullScreenMode == FullScreenMode.Windowed)
        {
            lastWindowedResolution = new Vector2Int(Screen.width, Screen.height);
        }
    }

    private bool IsFullscreenTogglePressed()
    {
        if (Keyboard.current == null)
        {
            return false;
        }

        bool altHeld = Keyboard.current.leftAltKey.isPressed || Keyboard.current.rightAltKey.isPressed;
        bool enterPressed = Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;

        return Keyboard.current.f11Key.wasPressedThisFrame || (altHeld && enterPressed);
    }

    private void ToggleFullscreen()
    {
        if (Screen.fullScreen || Screen.fullScreenMode != FullScreenMode.Windowed)
        {
            ExitFullscreen();
            return;
        }

        EnterFullscreen();
    }

    private void EnterFullscreen()
    {
        lastWindowedResolution = new Vector2Int(Screen.width, Screen.height);
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Screen.fullScreen = true;
    }

    private void ExitFullscreen()
    {
        int maxWidth = Mathf.Max(960, Display.main.systemWidth - 120);
        int maxHeight = Mathf.Max(540, Display.main.systemHeight - 120);
        int targetWidth = Mathf.Clamp(lastWindowedResolution.x > 0 ? lastWindowedResolution.x : windowedWidth, 960, maxWidth);
        int targetHeight = Mathf.Clamp(lastWindowedResolution.y > 0 ? lastWindowedResolution.y : windowedHeight, 540, maxHeight);

        Screen.fullScreen = false;
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
    }

    private void LockGameplayCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.cursorLocked = true;
            starterAssetsInputs.cursorInputForLook = true;
            starterAssetsInputs.LookInput(Vector2.zero);
        }
    }

    private void UnlockGameplayCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.cursorLocked = false;
            starterAssetsInputs.cursorInputForLook = false;
            starterAssetsInputs.LookInput(Vector2.zero);
        }
    }

    public void UpdateSceneState()
    {
        foreach (var loop in allLoops)
        {
            foreach (var item in loop.loopProps) { if (item != null) item.SetActive(false); }
        }

        if (currentLoop >= 0 && currentLoop < allLoops.Count)
        {
            foreach (var item in allLoops[currentLoop].loopProps) { if (item != null) item.SetActive(true); }
        }

        if (mainSun != null)
        {
            Color targetSunColor = mainSun.color;
            float targetSunIntensity = mainSun.intensity;
            Color targetAmbientColor = RenderSettings.ambientLight;

            switch (currentLoop)
            {
                case 0: targetSunIntensity = 0f; targetAmbientColor = Color.black; break;
                case 1: targetSunColor = new Color(1f, 0.95f, 0.8f); targetSunIntensity = 1.2f; targetAmbientColor = new Color(0.4f, 0.4f, 0.4f); break;
                case 2: targetSunColor = new Color(0.2f, 0.4f, 0.8f); targetSunIntensity = 0.3f; targetAmbientColor = new Color(0.1f, 0.1f, 0.2f); break;
                case 3: targetSunColor = new Color(0.8f, 0.4f, 0.8f); targetSunIntensity = 0.6f; targetAmbientColor = new Color(0.2f, 0.1f, 0.2f); break;
                case 4: targetSunColor = new Color(0.4f, 0.5f, 0.5f); targetSunIntensity = 0.15f; targetAmbientColor = new Color(0.1f, 0.15f, 0.15f); break;
                case 5: targetSunColor = Color.gray; targetSunIntensity = 0.8f; targetAmbientColor = new Color(0.4f, 0.4f, 0.4f); break;
            }

            if (lightTransitionCoroutine != null) StopCoroutine(lightTransitionCoroutine);
            lightTransitionCoroutine = StartCoroutine(SmoothLightTransition(targetSunColor, targetSunIntensity, targetAmbientColor));
        }
    }

    private IEnumerator SmoothLightTransition(Color targetSunColor, float targetSunIntensity, Color targetAmbientColor)
    {
        Color startSunColor = mainSun.color;
        float startSunIntensity = mainSun.intensity;
        Color startAmbientColor = RenderSettings.ambientLight;
        float timer = 0f;
        
        while (timer < lightTransitionDuration)
        {
            timer += Time.deltaTime;
            float percent = timer / lightTransitionDuration;
            mainSun.color = Color.Lerp(startSunColor, targetSunColor, percent);
            mainSun.intensity = Mathf.Lerp(startSunIntensity, targetSunIntensity, percent);
            RenderSettings.ambientLight = Color.Lerp(startAmbientColor, targetAmbientColor, percent);
            yield return null; 
        }

        mainSun.color = targetSunColor;
        mainSun.intensity = targetSunIntensity;
        RenderSettings.ambientLight = targetAmbientColor;
    }

    public void AdvanceToNextLoop()
    {
        if (currentLoop < allLoops.Count - 1)
        {
            currentLoop++;           
            // 核心：进入下一圈时，重置通关许可！必须重新说服 AI 才能走！
            canAdvanceLoop = false; 
            UpdateSceneState();      
        }
        else
        {
            Debug.Log("【轮回终点】已经是最后一圈了，该触发黑屏结局了！门口那张纸交互后会通过纸条交互系统触发 TriggerOutro");
        }
    }

    // ==========================================
    // 方法用来接应 结尾交互指令
    // Trigger Feedback 播完字幕淡出消失后触发结局
    // ==========================================
    public void TriggerOutro()
    {
        Debug.Log("【谢幕】纸条落地，幻境破碎。进入 Outro 演出...");
        if (OutroSequenceManager.Instance != null)
        {
            OutroSequenceManager.Instance.StartOutro();
        }
    }
}
