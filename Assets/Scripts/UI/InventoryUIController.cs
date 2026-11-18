using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class InventoryUIContoller : MonoBehaviour
{
    public DynamicInventoryDisplay inventoryPanel;//动态背包框
    private void Awake()
    {
        inventoryPanel.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        InventoryHolder.OnDynamicInventoryDisplayRequested += DisplayInventory;
    }
    private void OnDisable()
    {
        InventoryHolder.OnDynamicInventoryDisplayRequested -= DisplayInventory;
    }
    void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
                inventoryPanel.gameObject.SetActive(false);
                Debug.Log("交互背包关闭");
        }
    }
    void DisplayInventory(InventorySystem invToDisplay)
    {
        Debug.Log("DisplayInventory触发");
        inventoryPanel.gameObject.SetActive(true);
        inventoryPanel.RefreshDynamicInventory(invToDisplay);//赋值
    }
}
