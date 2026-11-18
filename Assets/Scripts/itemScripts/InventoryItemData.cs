using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName="Inventory System/Inventory Item")]
public class InventoryItemData : ScriptableObject
{
    public int ID;
    public string DisplayName;
    public Sprite Icon;
    public int MaxStackSize;
    public string Description;
     /*[SerializeReference]
   public List<Effect> Effects = new List<Effect>();*/
    //  [TextArea(4,4)]
}
