using UnityEngine;

public interface IPlayerInteractTarget
{
    GameObject TargetObject { get; }

    void OnHoverEnter();
    void OnHoverExit();
    void OnInteract();
}
