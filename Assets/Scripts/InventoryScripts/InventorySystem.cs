using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Events;
using System.Linq;

[System.Serializable]
public class InventorySystem
{
    /// <summary>
    /// safety
    /// </summary>
    [SerializeField] private List<InventorySlot> inventorySlots;
    public List<InventorySlot> InventorySlots => inventorySlots;
    public int InventorySize => InventorySlots.Count;
    public UnityAction<InventorySlot> OnInventorySlotChanged;

    //成员属性
    public InventorySystem(int size)
    {
        inventorySlots = new List<InventorySlot>(size);
        for (int i = 0; i < size; i++)
        {
            inventorySlots.Add(new InventorySlot());
        }
    }
    //添加
    public bool AddToInventory(InventoryItemData itemToAdd, int amountToAdd)
    {
        Debug.Log($"{itemToAdd.name}");
        if (ContainsItem(itemToAdd, out List<InventorySlot> invSlot))//查看是否还有空余
        {
            foreach (var slot in invSlot)
            {
                if (slot.RoomLeftInStack(amountToAdd)) {
                    slot.AddToStack(amountToAdd);
                    OnInventorySlotChanged?.Invoke(slot);
                    return true;
                }
            }
        }
        if (HasFreeSlot(out InventorySlot freeSlot))//得到可行的唯一一个地方
        {
            freeSlot.UpdateInventorySlot(itemToAdd, amountToAdd);
            OnInventorySlotChanged?.Invoke(freeSlot);
            return true;
        }
        return false;
    }
    //查看剩余
    public bool ContainsItem(InventoryItemData itemToAdd, out List<InventorySlot> invSlot)
    {
        Debug.Log($"开始查看剩余");
        invSlot = InventorySlots.Where(i=> i != null && i.ItemData==itemToAdd).ToList();
        Debug.Log(invSlot.Count);
        return invSlot.Count > 0? true:false;
    }
    //查看空余位置
    public bool HasFreeSlot(out InventorySlot freeSlot)
    { 
        freeSlot = InventorySlots.FirstOrDefault(i => i != null && i.ItemData == null);
        return freeSlot != null;
    }
}
