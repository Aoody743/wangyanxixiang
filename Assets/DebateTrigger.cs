using UnityEngine;

public class DebateTrigger : MonoBehaviour, IPlayerInteractTarget
{
    private Vector3 originalScale;

    public GameObject TargetObject => gameObject;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnHoverEnter()
    {
        transform.localScale = originalScale * 1.1f;
    }

    public void OnHoverExit()
    {
        transform.localScale = originalScale;
    }

    public void OnInteract()
    {
        // 呼叫管家打开 UI，并把地上的 3D 竹简自己传过去
        if (DebateManager.Instance != null)
        {
            DebateManager.Instance.OpenDebateUI(this.gameObject);
        }
        
        OnHoverExit(); // 交互完恢复大小
    }
}
