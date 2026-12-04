using UnityEngine;
using UnityEngine.InputSystem; // 🌟 新增：必须引入新版输入系统的命名空间

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("全局通用音频")]
    public AudioClip backgroundMusic; 
    public AudioClip walkingSound;    
    public AudioClip paperOpenSound;  

    [Header("各轮回开场：张生旁白 (LoopX-1)")]
    [Tooltip("大小设为6。按顺序拖入：Loop0, Loop1-1, Loop2-1... 直到 Loop5-1")]
    public AudioClip[] loopStartVoices; 

    [Header("各轮回打脸：UI关闭后播放 (LoopX-2)")]
    [Tooltip("大小设为6。按顺序拖入：Element 0空着, Loop1-2, Loop2-2... 直到 Loop5-2")]
    public AudioClip[] postUIVoices; 

    // 后台独立喇叭
    private AudioSource bgmSource;
    private AudioSource footstepSource;
    private AudioSource sfxSource;
    private AudioSource voiceSource;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // 防止场景切换时出现多个 Manager
        
        // 动态创建喇叭
        bgmSource = gameObject.AddComponent<AudioSource>();
        footstepSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        voiceSource = gameObject.AddComponent<AudioSource>();

        // 基础设置：背景和脚步声均开启循环
        bgmSource.loop = true;
        bgmSource.volume = 0.5f; 

        footstepSource.loop = true;
        footstepSource.volume = 0.7f;
    }

    void Start()
    {
        // 播放背景音乐
        if (backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.Play();
        }
        
        // 装填脚步声
        if (walkingSound != null)
        {
            footstepSource.clip = walkingSound;
        }
    }

    void Update()
    {
        // 🌟 核心修改：使用新版 Input System 侦测 WASD 或上下左右方向键是否被按下
        bool isMoving = false;
        if (Keyboard.current != null)
        {
            isMoving = Keyboard.current.wKey.isPressed ||
                       Keyboard.current.aKey.isPressed ||
                       Keyboard.current.sKey.isPressed ||
                       Keyboard.current.dKey.isPressed ||
                       Keyboard.current.upArrowKey.isPressed ||
                       Keyboard.current.downArrowKey.isPressed ||
                       Keyboard.current.leftArrowKey.isPressed ||
                       Keyboard.current.rightArrowKey.isPressed;
        }
        
        // 防报错：侦测是否正在阅读纸条
        bool isReading = false;
        if (GameManager.Instance != null)
        {
            isReading = GameManager.Instance.isReadingEvidence;
        }

        // 核心交互逻辑：移动且没看纸条 -> 播放脚步；否则 -> 暂停脚步
        if (isMoving && !isReading)
        {
            if (!footstepSource.isPlaying && walkingSound != null)
            {
                footstepSource.Play();
            }
        }
        else
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Pause(); 
            }
        }
    }

    // ========== 供其他脚本调用的播放接口 ==========
    
    // 纸条打开音效
    public void PlayPaperOpen() 
    { 
        if (paperOpenSound != null) 
            sfxSource.PlayOneShot(paperOpenSound); 
    }

    // 播放开场旁白 (传入当前 Loop 索引)
    public AudioClip PlayLoopStartVoice(int loopIndex)
    {
        return PlayVoiceClip(GetLoopStartVoice(loopIndex));
    }

    // 播放阅读完证据后的旁白 (传入当前 Loop 索引)
    public AudioClip PlayPostUIVoice(int loopIndex)
    {
        return PlayVoiceClip(GetPostUIVoice(loopIndex));
    }

    private AudioClip GetLoopStartVoice(int loopIndex)
    {
        if (loopIndex >= 0 && loopIndex < loopStartVoices.Length)
        {
            return loopStartVoices[loopIndex];
        }

        return null;
    }

    private AudioClip GetPostUIVoice(int loopIndex)
    {
        if (loopIndex >= 0 && loopIndex < postUIVoices.Length)
        {
            return postUIVoices[loopIndex];
        }

        return null;
    }

    private AudioClip PlayVoiceClip(AudioClip clip)
    {
        if (clip == null)
        {
            return null;
        }

        voiceSource.Stop();
        voiceSource.clip = clip;
        voiceSource.Play();
        return clip;
    }
}
