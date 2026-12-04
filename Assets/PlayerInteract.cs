using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    public float interactRange = 3f;

    private IPlayerInteractTarget currentTarget;

    void Update()
    {
        // 如果 UI 正在显示，停止一切物理射线探测
        if (GameManager.Instance != null && GameManager.Instance.isReadingEvidence)
        {
            ClearTarget();
            return;
        }

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange))
        {
            IPlayerInteractTarget target = GetInteractTarget(hit.collider);

            if (target != null)
            {
                if (currentTarget != target)
                {
                    if (currentTarget != null) currentTarget.OnHoverExit();
                    currentTarget = target;
                    currentTarget.OnHoverEnter();
                }

                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    IPlayerInteractTarget interactedTarget = currentTarget;
                    currentTarget = null;
                    interactedTarget.OnHoverExit();
                    interactedTarget.OnInteract();
                }
            }
            else
            {
                ClearTarget();
            }
        }
        else
        {
            ClearTarget();
        }
    }

    private IPlayerInteractTarget GetInteractTarget(Collider hitCollider)
    {
        InteractableItem[] paperTargets = hitCollider.GetComponents<InteractableItem>();
        if (paperTargets != null && paperTargets.Length > 0)
        {
            return SelectBestInteractable(paperTargets);
        }

        DebateTrigger bambooTarget = hitCollider.GetComponent<DebateTrigger>();
        if (bambooTarget != null)
        {
            return bambooTarget;
        }

        return null;
    }

    private InteractableItem SelectBestInteractable(InteractableItem[] interactables)
    {
        InteractableItem bestTarget = null;
        int bestScore = int.MinValue;

        foreach (InteractableItem interactable in interactables)
        {
            if (interactable == null)
            {
                continue;
            }

            int score = 0;
            if (!string.IsNullOrWhiteSpace(interactable.itemName)) score += 4;
            if (!string.IsNullOrWhiteSpace(interactable.truthText)) score += 4;
            if (!string.IsNullOrWhiteSpace(interactable.postUISubtitle)) score += 2;
            if (interactable.isIntroBook) score += 2;
            if (interactable.isKeyEvidence) score += 1;

            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = interactable;
            }
        }

        return bestTarget;
    }

    void ClearTarget()
    {
        if (currentTarget != null)
        {
            currentTarget.OnHoverExit();
            currentTarget = null;
        }
    }
}
