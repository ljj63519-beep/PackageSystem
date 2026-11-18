using UnityEngine;
using UnityEngine.Events;

public class ChestInventory : InventoryHolder, IInteractable
{
    public UnityAction<IInteractable> OnInteracionComplete { get; set; }
    public void Interact(Interactor interactor, out bool interactSuccessful)
    {
        Debug.Log("ê∂ê¨îwïÔ");
        OnDynamicInventoryDisplayRequested?.Invoke(inventorySystem);
        interactSuccessful = true;
    }
    public void EndInteraction()
    {

    }
}
