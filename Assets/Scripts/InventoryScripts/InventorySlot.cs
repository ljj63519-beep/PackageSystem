using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class InventorySlot //: MonoBehaviour
{
    [SerializeField] private InventoryItemData itemData;
    [SerializeField] private int stackSize;

    public InventoryItemData ItemData => itemData;
    public int StackSize => stackSize;

    //每一个背包格子
    public InventorySlot(InventoryItemData scource, int amount)
    {
        this.itemData = scource;
        this.stackSize = amount;
    }
    public InventorySlot()//init
    {
        ClearSlot();
    }
    public void AssignItem(InventorySlot invSlot)
    {
        if (itemData == invSlot.ItemData) AddToStack(invSlot.stackSize);
        else
        {
            itemData= invSlot.ItemData;
            stackSize = 0;
            AddToStack(invSlot.stackSize);
        }
    }
    public void ClearSlot()
    {
        itemData = null;
        stackSize = -1;
    }
    public void UpdateInventorySlot(InventoryItemData data,int amount)
    {
        itemData = data;
        stackSize = amount;
    }
    /// <summary>
    /// 堆?
    /// </summary>
    /// <param name="amountToAdd"></param>
    /// <param name="amountRemaining"></param>
    /// <returns></returns>
    public bool RoomLeftInStack(int amountToAdd, out int amountRemaining)
    {
        amountRemaining = ItemData.MaxStackSize - stackSize;
        return RoomLeftInStack(amountToAdd);
    }
    public bool RoomLeftInStack(int amountToAdd)
    {
        if (stackSize + amountToAdd <= itemData.MaxStackSize) return true; else return false;
    }
    public void AddToStack(int amount)
    {
        stackSize += amount;
    }
    public void RemoveFromStack(int amount)
    {
        stackSize -= amount;
        if (stackSize <= 0) ClearSlot();
    }

}
