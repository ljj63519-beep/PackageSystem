using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Collections;


public class InventorySlot_UI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image itemSprite;
    [SerializeField] private TextMeshProUGUI itemCount;
    [SerializeField] private InventorySlot assignedInventorySlot;
    [SerializeField] public InventoryDisplay ParentDisplay;
    private Button button;
    public InventorySlot AssignedInventorySlot => assignedInventorySlot;
    private void Awake()
    {

        ClearSlot();    
        button = GetComponent<Button>();
        ParentDisplay = transform.parent.GetComponent<InventoryDisplay>();
    }
    public void Init(InventorySlot slot)//初始化
    {
        assignedInventorySlot = slot;
        UpdateUISlot(slot);
    }
    public void UpdateUISlot(InventorySlot slot)
    {
        if (slot.ItemData != null)
        {
            itemSprite.sprite = slot.ItemData.Icon;
            itemSprite.color = Color.white;
            if (slot.StackSize > 1) itemCount.text = slot.StackSize.ToString();
            else itemCount.text = "";
        }
        else
        {
            ClearSlot();
        }

        return;
    }
    public void UpdateUISlot()
    {
        if (assignedInventorySlot != null) UpdateUISlot(assignedInventorySlot);
    }
    public void ClearSlot()
    {
        assignedInventorySlot.ClearSlot();//删除之前的委托数据
        itemSprite.sprite = null;
        itemSprite.color = Color.clear;
        itemCount.text = "";
        return;
    }
    public void OnUISlotClick()
    {
        Debug.Log($"点击成功");

        // 加上这句终极验证
        if (ParentDisplay == null)
        {
            Debug.LogError("抓到了！这个格子的 ParentDisplay 就是 null！格子名字是：" + gameObject.name);
            return;
        }
        ParentDisplay?.SlotLeftClicked(this);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // 左键逻辑（保留你原本的点击逻辑）
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log("按下左键");
            Debug.Log("射线成功击中物体：" + eventData.pointerPress.name);
            ParentDisplay?.SlotLeftClicked(this);
        }
        // 右键逻辑（使用物品）
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("按下右键");
            ParentDisplay?.SlotRightClicked(this); // 通知管家，有人右键了！
        }
    }
}
