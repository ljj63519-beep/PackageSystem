using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.RuleTile.TilingRuleOutput;

[RequireComponent(typeof(SphereCollider))]
public class Itempickup : MonoBehaviour
{
    public float PickUpRadius = 1f;
    public InventoryItemData ItemData;
    private SphereCollider myCollider;
    private void Awake()
    {
        myCollider = GetComponent<SphereCollider>();
        myCollider.isTrigger = true;
        myCollider.radius = PickUpRadius;
       // Debug.Log("唤醒成功");
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("碰撞成功");
        GameObject rootObj = other.transform.parent.parent.gameObject;
        Debug.Log($"撞到了复合预制体的根节点：{rootObj.name}");
        var inventory = other.transform.parent.parent.GetComponent<InventoryHolder>();
        if (!inventory) return;
        if (inventory.InventorySystem.AddToInventory(ItemData, 1))
        {
            Debug.Log("拾取成功");
            Destroy(this.gameObject);
        }
    }
}
