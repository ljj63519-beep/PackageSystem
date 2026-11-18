using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public abstract class InventoryDisplay : MonoBehaviour
{
    [SerializeField] MouseItemData mouseInventoryItem;
    protected InventorySystem inventorySystem;
    protected Dictionary<InventorySlot_UI, InventorySlot> slotDictionary;
    /*protected ItemIsUsing itemIsUsing;*/
    public InventorySystem InventorySystem => inventorySystem;
   /* public ItemIsUsing ItemIsUsing => itemIsUsing;*/
    public Dictionary<InventorySlot_UI, InventorySlot> SlotDictionary => slotDictionary;

    protected virtual void Start()
    {

    }
    public abstract void AssignSlot(InventorySystem invToDisplay);
   
    protected virtual void UpdateSlot(InventorySlot updateSlot)
    {
        foreach(var slot in SlotDictionary)
        {
            if (slot.Value == updateSlot)
            {
                slot.Key.UpdateUISlot(updateSlot);
            }
        }
    }
    public void SlotLeftClicked(InventorySlot_UI clickedUISlot)
    {
        //点击获取
        if (clickedUISlot.AssignedInventorySlot.ItemData != null && mouseInventoryItem.InventorySlot.ItemData == null)
        {
            Debug.Log("放置地方有东西，鼠标为空");
            mouseInventoryItem.UpdateMouseSlot(clickedUISlot.AssignedInventorySlot);
            clickedUISlot.ClearSlot();
            return;
        }
        if (clickedUISlot.AssignedInventorySlot.ItemData == null && mouseInventoryItem.InventorySlot.ItemData != null)
        {
            Debug.Log("放置地方为空，鼠标有东西");
            clickedUISlot.AssignedInventorySlot.AssignItem(mouseInventoryItem.InventorySlot);
            clickedUISlot.UpdateUISlot();
            mouseInventoryItem.ClearSlot();

            return;
        }
        if (clickedUISlot.AssignedInventorySlot.ItemData != null && mouseInventoryItem.InventorySlot.ItemData != null)
        {
            bool isSameItem = clickedUISlot.AssignedInventorySlot.ItemData == mouseInventoryItem.InventorySlot.ItemData;
            //堆叠
            if(isSameItem && clickedUISlot.AssignedInventorySlot.RoomLeftInStack(mouseInventoryItem.AssignedInventorySlot.StackSize))
            {
                Debug.Log("进行堆叠");
                clickedUISlot.AssignedInventorySlot.AssignItem(mouseInventoryItem.AssignedInventorySlot);//数据层
                clickedUISlot.UpdateUISlot();//显示层
                mouseInventoryItem.ClearSlot();
                return;
            }else if (isSameItem && !clickedUISlot.AssignedInventorySlot.RoomLeftInStack(mouseInventoryItem.AssignedInventorySlot.StackSize,out int leftinstack))
            {
                if(leftinstack<1) SwapSlots(clickedUISlot);//直接换如果是1
                else
                {
                    int remianingOnMouse = mouseInventoryItem.AssignedInventorySlot.StackSize - leftinstack;
                    clickedUISlot.AssignedInventorySlot.AddToStack(leftinstack);
                    clickedUISlot.UpdateUISlot();
                    var newItem = new InventorySlot(mouseInventoryItem.AssignedInventorySlot.ItemData, remianingOnMouse);
                    mouseInventoryItem.ClearSlot();
                    mouseInventoryItem.UpdateMouseSlot(newItem);
                    return;
                }
            }
            if (clickedUISlot.AssignedInventorySlot.ItemData != mouseInventoryItem.InventorySlot.ItemData)
            {
                SwapSlots(clickedUISlot);
                return;
            }
        }
    }
    public void SlotRightClicked(InventorySlot_UI clickedUISlot)
    {
        if (clickedUISlot.AssignedInventorySlot.ItemData != null && mouseInventoryItem.InventorySlot.ItemData == null)
        {
           /* ItemIsUsing.Instance.UsingItem(clickedUISlot.AssignedInventorySlot.ItemData);*/
            clickedUISlot.AssignedInventorySlot.RemoveFromStack(1);
            clickedUISlot.UpdateUISlot();
        }
        return;
    }
    private void SwapSlots(InventorySlot_UI clickedUISlot)
    {
        var clonedSlot = new InventorySlot(mouseInventoryItem.AssignedInventorySlot.ItemData, mouseInventoryItem.AssignedInventorySlot.StackSize);
        mouseInventoryItem.ClearSlot();
        mouseInventoryItem.UpdateMouseSlot(clickedUISlot.AssignedInventorySlot);
        clickedUISlot.ClearSlot();
        clickedUISlot.AssignedInventorySlot.AssignItem(clonedSlot);
        clickedUISlot.UpdateUISlot();
    }
}
