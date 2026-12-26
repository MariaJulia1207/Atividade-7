using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public GameObject[] itemPrefabs;
    public int slotCount = 24;

    void Start()
    {
        for (int i = 0; i < slotCount; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, inventoryPanel.transform);
            Slot slot = slotObj.GetComponent<Slot>();

            if (slot == null)
            {
                Debug.LogError("O slotPrefab não possui o script 'Slot' anexado!");
                break;
            }

            if (i < itemPrefabs.Length && itemPrefabs[i] != null)
            {
                GameObject item = Instantiate(itemPrefabs[i], slot.transform);
                RectTransform itemRect = item.GetComponent<RectTransform>();

                if (itemRect != null)
                {
                    itemRect.anchoredPosition = Vector2.zero;
                }
                else
                {
                    Debug.LogError($"O prefab '{itemPrefabs[i].name}' não é um objeto de UI (falta RectTransform)!");
                }

                slot.currentItem = item;
            }
        }
    }

    public bool AddItem(GameObject item)
    {
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(item, slot.transform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                return true;
            }
        }
        Debug.Log("Inventário cheio! Não há espaço para adicionar o item: " + item.name);
        return false;
    }
}