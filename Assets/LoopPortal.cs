using UnityEngine;

public class LoopPortal : MonoBehaviour
{
    public Transform teleportTarget; 
    public CharacterController playerController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerController.enabled = false;
            
            // 🌟 核心修改：检查是否通过了 AI 辩论！
            if (GameManager.Instance.canAdvanceLoop)
            {
                Debug.Log("【传送门】执念已消！世界发生改变，进入下一圈！");
                GameManager.Instance.AdvanceToNextLoop(); 
            }
            else
            {
                Debug.Log("【传送门】执念未散，AI 尚未被说服！遭遇鬼打墙，重置本圈！");
            }

            other.transform.position = teleportTarget.position;
            other.transform.rotation = teleportTarget.rotation;
            
            playerController.enabled = true;
        }
    }
}