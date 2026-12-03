using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TooltipUI : MonoBehaviour
{
    public static TooltipUI Instance;
    
    [Header("Tooltip Settings")] 
    [SerializeField] private TextMeshProUGUI toggleTooltipText;
    public bool hideTooltips;

    [Header("Tooltip Ref")] 
    [SerializeField] private GameObject tooltipObj;
    
    [Header ("UI Refs")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private GameObject passiveText;
    [SerializeField] private GameObject durationText;
    [SerializeField] private TextMeshProUGUI durationValue;
    [SerializeField] private GameObject cooldownText;
    [SerializeField] private TextMeshProUGUI cooldownValue;
    
    [Header("Positioning")]
    [SerializeField] private Vector2 rightOffset = new Vector2(-20, 0f);
    [SerializeField] private Vector2 leftOffset = new Vector2(-250f, -7.5f);
    
    private RectTransform rectTransform;
    
    [SerializeField] private float tooltipDelay = 0.75f;
    [SerializeField] private Canvas targetCanvas;

    private Coroutine tooltipCoroutine;

    private const int SelectedOrder = 200;
    
    public EventSystem eventSystem;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        rectTransform = GetComponent<RectTransform>();

        Hide();
    }

    public void ToggleTooltips()
    {
        if (!hideTooltips)
        {
            Hide();
            hideTooltips = true;

            toggleTooltipText.text = ("Show Tooltips");
        }
        else
        {
            SetSelectedCanvasOrder();
            
            tooltipObj.SetActive(true);
            hideTooltips = false;
            
            toggleTooltipText.text = ("Hide Tooltips");
        }
    }

    private void Show(GameObject item, Transform selectedSlot)
    {
        if (item == null)
            return;

        if (!hideTooltips)
        {
            tooltipObj.SetActive(true);

            Canvas.ForceUpdateCanvases();
        }

        PositionTooltip(selectedSlot);

        UpdateTooltip(item);
    }

    private void Hide()
    {
        tooltipObj.SetActive(false);
    }

    private void UpdateTooltip(GameObject item)
    {
        if (item.CompareTag("Ability"))
        {
            if (item.transform.childCount == 0)
            {
                StopTooltip();
                return;
            }
            
            Ability selectedAbility = item.GetComponentInChildren<DraggableItem>().ability.ability;

            if (selectedAbility == null)
            {
                StopTooltip();
                return;
            }
        
            if (!cooldownText.activeSelf)
                cooldownText.SetActive(true);
            if (!durationText.activeSelf)
                durationText.SetActive(true);
            if (passiveText.activeSelf)
                passiveText.SetActive(false);
            
            nameText.text = selectedAbility.abilityName;
            descriptionText.text = selectedAbility.abilityDescription;
            durationValue.text = (selectedAbility.duration + "");
            cooldownValue.text = (selectedAbility.cooldown + "");
        }
        else if (item.CompareTag("Passive"))
        {
            Passive passive = item.GetComponent<PassiveButton>().passive;

            nameText.text = passive.passiveName;
            descriptionText.text = passive.passiveDescription;
            passiveText.SetActive(true);
            cooldownText.SetActive(false);
            durationText.SetActive(false);
        }
        else
        {
            StopTooltip();
        }
    }

    private void PositionTooltip(Transform selectedSlot)
    {
        RectTransform slotRect = selectedSlot.GetComponent<RectTransform>();

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);

        // convert slot position into screen space
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, slotRect.position);

        // try right side first
        rectTransform.position = slotRect.position + (Vector3)rightOffset;

        Canvas.ForceUpdateCanvases();

        // get tooltip corners in SCREEN SPACE (important fix)
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        float rightEdgeScreenX = RectTransformUtility.WorldToScreenPoint(null, corners[2]).x;

        // screen check
        if (rightEdgeScreenX > Screen.width)
        {
            rectTransform.position = slotRect.position + (Vector3)leftOffset;
        }
    }
    
    public void StartTooltip(GameObject tooltipTrigger)
    {
        if (tooltipCoroutine != null)
            StopCoroutine(tooltipCoroutine);

        tooltipCoroutine = StartCoroutine(ShowTooltip(tooltipTrigger));
    }

    public void StopTooltip()
    {
        if (tooltipCoroutine != null)
            StopCoroutine(tooltipCoroutine);
        
        ResetCanvasOrder();

        Hide();
    }

    private IEnumerator ShowTooltip(GameObject tooltipTrigger)
    {
        yield return new WaitForSecondsRealtime(tooltipDelay);

        targetCanvas = tooltipTrigger.GetComponent<Canvas>();

        if (!hideTooltips) 
            SetSelectedCanvasOrder();
        
        Show(tooltipTrigger, tooltipTrigger.transform);
    }

    private void SetSelectedCanvasOrder()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponent<Canvas>();

        if (targetCanvas != null)
        {
            targetCanvas.overrideSorting = true;
            targetCanvas.sortingOrder = SelectedOrder;
        }
    }

    private void ResetCanvasOrder()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponent<Canvas>();

        if (targetCanvas != null)
        {
            targetCanvas.overrideSorting = false;
            //targetCanvas.sortingOrder = SelectedOrder;
        }
    }
}
