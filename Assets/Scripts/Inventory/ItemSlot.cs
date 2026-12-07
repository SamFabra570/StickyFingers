using System;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class ItemSlot : MonoBehaviour
{
    public InventoryItem item;
    public bool isFull;
    public Sprite emptySprite;
    public GameObject content;
    public GameObject newItemIndicator;
    //public TMP_Text weightText;
    //public TMP_Text valueText;
    public TMP_Text stackValueText;
    public TMP_Text stackWeightText;
    public TMP_Text quantityText;
    
    public Image image;
    public Image slotBackground;
    
    //public GameObject selectedShader;
    public bool isSelected;

    private void Start()
    {
        slotBackground =  GetComponent<Image>();
    }

    public void AddItem(InventoryItem source)
    {
        item = source;
        isFull = true;
        
        // weightText.SetText("" + source.data.itemWeight);
        // weightText.enabled = true;
        // valueText.SetText("" + source.data.itemPrice);
        // valueText.enabled = true;
        quantityText.SetText(""+source.stackSize);
        quantityText.enabled = true;
        stackWeightText.SetText(""+source.data.itemWeight);
        stackWeightText.enabled = true;
        stackValueText.SetText(""+source.data.itemPrice);
        stackValueText.enabled = true;

        image.sprite = source.data.icon;
        
        content.SetActive(true);
        newItemIndicator.SetActive(true);
        SetSlotColour();
    }
    
    public void updateItem()
    {
        if (item.data != null)
        {
            // weightText.SetText("" + item.data.itemWeight);
            // valueText.SetText("" + item.data.itemPrice);
            image.sprite = item.data.icon;
            quantityText.SetText(""+item.stackSize);
            stackWeightText.SetText(""+item.data.itemWeight);
            stackValueText.SetText(""+item.data.itemPrice);
        }
        else
        {
            image.sprite = emptySprite;
            quantityText.SetText("");
            stackWeightText.SetText("");
            stackValueText.SetText("");
            content.SetActive(false);
        }
        
        SetSlotColour();
    }

    //Item descriptions
    public void ShowItemDetails()
    {
        InventorySystem inventory = GameObject.Find("InventoryContainer").GetComponent<InventoryContainer>().inventorySystem;
        isSelected = true;
        
        if (item.data != null)
        {
            inventory.content.SetActive(true);
            
            if (item.data.itemRarity == ItemRarity.Mission) 
                inventory.itemDescriptionNameText.SetText(item.data.itemName + " (" + item.stackSize + ")");
            else
                inventory.itemDescriptionNameText.SetText(item.data.itemRarity + " "+ item.data.itemName + " (" + item.stackSize + ")");
            
            inventory.itemDescriptionText.SetText(item.data.itemDescription);
            inventory.itemWeightText.SetText("" + item.data.itemWeight * item.stackSize);
            inventory.itemValueText.SetText("" + item.data.itemPrice * item.stackSize);

            if (item.data.missionItem)
            {
                if (!inventory.missionItemIcon.activeSelf)
                    inventory.missionItemIcon.SetActive(true);
            }
            else
            {
                if (inventory.missionItemIcon.activeSelf)
                    inventory.missionItemIcon.SetActive(false);
            }
            
            if (!item.data.isDroppable)
                inventory.dropItemText.SetActive(false);
            else 
                inventory.dropItemText.SetActive(true);
            
            //inventory.itemDescriptionImage.sprite = item.data.icon;
        }
        else
        {
            inventory.content.SetActive(false);
            
            inventory.dropItemText.SetActive(false);
            InventoryMenu.Instance.safetySlotButton.SetActive(false);
            
            inventory.itemDescriptionNameText.SetText("");
            inventory.itemDescriptionText.SetText("");
            inventory.itemWeightText.SetText("");
            inventory.itemValueText.SetText("");
            //inventory.missionItemIcon.SetActive(false);
            //inventory.itemDescriptionImage.sprite = emptySprite;
        }

    }
    
    public void DropItem()
    {
        InventorySystem inventory = GameObject.Find("InventoryContainer").GetComponent<InventoryContainer>().inventorySystem;

        bool hadItem = item.data != null;
        inventory.Remove(item.data, PopupUI.PopupType.Dropped);

        // Drop SFX — only when an actual item left the slot
        if (hadItem && PlayerController.Instance != null)
            PlayerController.Instance.GetComponent<PlayerSoundController>()?.PlayDrop();
        
        UIManager.Instance.UpdateInventoryUI(); //to update weight text and item values in the UI
        ShowItemDetails();
        SetSlotColour();
    }

    public void ToggleNewItemIndicator()
    {
        if (newItemIndicator.activeSelf)
            newItemIndicator.SetActive(false);
    }

    private void SetSlotColour()
    {
        if (slotBackground == null)
            slotBackground = GetComponent<Image>();
        
        if (item.data == null)
        {
            slotBackground.color = Color.white;
            return;
        }
        
        switch (item.data.itemRarity)
        {
            case ItemRarity.Bronze:
                slotBackground.color = new Color32(191, 221, 217, 255);
                break;
            case ItemRarity.Silver:
                slotBackground.color = new Color32(124, 167, 217, 255);
                break;
            case ItemRarity.Gold:
                slotBackground.color = new Color32(137, 126, 217, 255);
                break;
        }
    }
}
