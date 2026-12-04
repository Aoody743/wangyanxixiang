using UnityEngine;

public class InteractableItem : MonoBehaviour, IPlayerInteractTarget
{
    [Header("证物信息")]
    public string itemName;
    [TextArea(3, 10)] public string truthText;

    [Header("设定")]
    public bool isKeyEvidence = true;
    public bool isIntroBook = false; 

    [Header("关闭UI后触发的反馈")]
    [TextArea(2, 5)] public string postUISubtitle; 

    [Header("🌟 自动生成的灵异微光")]
    public float minGlow = 0.5f;   
    public float maxGlow = 1.5f;   
    public float glowSpeed = 2.0f; 
    public float lightRange = 1.5f; 
    public Color glowColor = new Color(0.83f, 0.92f, 1f); 

    private Vector3 originalScale;
    private Light itemLight;

    public GameObject TargetObject => gameObject;

    void Start()
    {
        originalScale = transform.localScale;
        itemLight = GetComponent<Light>();
        if (itemLight == null) itemLight = GetComponentInChildren<Light>();
        if (itemLight == null)
        {
            GameObject lightObj = new GameObject("AutoGhostLight");
            lightObj.transform.SetParent(this.transform);
            lightObj.transform.localPosition = new Vector3(0, 0.2f, 0); 
            itemLight = lightObj.AddComponent<Light>();
            itemLight.type = LightType.Point;
            itemLight.range = lightRange;
            itemLight.color = glowColor;
            itemLight.intensity = minGlow;
        }
    }

    void Update()
    {
        if (itemLight != null)
        {
            float pingPong = Mathf.PingPong(Time.time * glowSpeed, 1f);
            itemLight.intensity = Mathf.Lerp(minGlow, maxGlow, pingPong);
        }
    }

    public void OnHoverEnter() { transform.localScale = originalScale * 1.1f; }
    public void OnHoverExit() { transform.localScale = originalScale; }

    public void OnInteract()
    {
        Debug.Log($"【交互成功】你点击了：{itemName}");
        
        // 🌟 补全：播放纸条开启音效
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPaperOpen();

        if (UIManager.Instance != null) UIManager.Instance.ShowEvidenceUI(truthText, isKeyEvidence);
        if (PostUIPlaybackManager.Instance != null) PostUIPlaybackManager.Instance.PrepareFeedback(postUISubtitle, isIntroBook);

        OnHoverExit();
    }
}
