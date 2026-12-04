using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [Header("幽冥闪烁设置")]
    public float minIntensity = 0.3f;  // 呼吸的最暗亮度
    public float maxIntensity = 1.0f;  // 呼吸的最亮亮度
    public float flickerSpeed = 1.5f;  // 闪烁频率（越大越神经质）

    private Light flickerLight;
    private float randomOffset;

    void Start()
    {
        flickerLight = GetComponent<Light>();
        // 随机一个偏移量，这样如果有多个灯，它们的闪烁频率不会完全同步
        randomOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        // 🌟 核心引擎：使用柏林噪声(Perlin Noise)生成平滑又诡异的随机数值
        // 它比纯 Random 看起来更像真实的火焰或鬼火抖动
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, randomOffset);
        flickerLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
    }
}