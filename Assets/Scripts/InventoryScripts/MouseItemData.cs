using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class MouseItemData : MonoBehaviour
{
    public Image ItemSprite;
    public TextMeshProUGUI ItemCount;
    [SerializeField] public InventorySlot InventorySlot;
    public InventorySlot AssignedInventorySlot;
    private void Awake()
    {
        ItemSprite.color = Color.clear;
        ItemCount.text="";
    }
    public void UpdateMouseSlot(InventorySlot invSlot)
    {
        AssignedInventorySlot?.AssignItem(invSlot);
        InventorySlot = AssignedInventorySlot;
        ItemSprite.sprite = invSlot.ItemData.Icon;
        if (invSlot.StackSize > 1) ItemCount.text = invSlot.StackSize.ToString(); else ItemCount.text = "";
            ItemSprite.color = Color.white;
    }
    public void ClearSlot()
    {
        Debug.Log("鼠标清理成功");
        InventorySlot.ClearSlot();
        ItemSprite.sprite = null;
        ItemSprite.color = Color.clear;
        ItemCount.text = "";
        return;
    }
    private void Update()
    {
        if (AssignedInventorySlot != null) {
            this.transform.position = Mouse.current.position.ReadValue();
          /*  if (Mouse.current.leftButton.wasPressedThisFrame  && !IsPointerOverUIObject()){
                ClearSlot();
            }*///点击就扔
        }
    }
    public static bool IsPointerOverUIObject()
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
        eventDataCurrentPosition.position = Mouse.current.position.ReadValue();
        List<RaycastResult> results= new List<RaycastResult>(); 
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }
}
