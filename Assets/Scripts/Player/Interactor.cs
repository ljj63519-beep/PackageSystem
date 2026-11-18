using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class Interactor : MonoBehaviour
{
    public Transform InteractionPoint;
    public LayerMask InteractionLayer;
    public float InteractionPointRadius = 1f;
    public bool IsInteracting { get; private set; }
    private void Update()
    {
        var colliders = Physics.OverlapSphere(InteractionPoint.position, InteractionPointRadius, InteractionLayer);
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log($"接触到了{colliders.Length}的东西");
            for (int i = 0; i < colliders.Length; i++)
            {
                var interactable = colliders[i].GetComponent<IInteractable>();
                if (interactable != null) StartInteraction(interactable);
            }
        }
    }
    void StartInteraction(IInteractable interactable)
    {
        Debug.Log("接触到了");
        interactable.Interact(this, out bool interactSuccessful);
        IsInteracting = true;
    }
    void EndInteraction(IInteractable interactable)
    {
        IsInteracting = false;
    }
}
