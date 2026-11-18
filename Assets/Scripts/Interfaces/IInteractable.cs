using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Events;
public interface IInteractable 
{
    public UnityAction<IInteractable> OnInteracionComplete { get; set; }
    public void Interact(Interactor interactor, out bool interactSuccessful);
    public void EndInteraction();
}
