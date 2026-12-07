using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    private PlayerController player;

    public InputActionReference navigateAction;
    public InputActionReference submitAction;
    public InputActionReference cancelAction;
    public InputActionReference buttonNorthAction;
    public InputActionReference buttonWestAction;
    
    [Header ("UI Screen Refs")]
    public InventoryMenu inventoryMenu;
    public PauseMenu pauseMenu;
    public HelpMenu helpMenu;
    public LoadoutMenu loadoutMenu;
    public ProgressionMenu progressionMenu;
    public TutorialMenu tutorialMenu;
    public MainMenu mainMenu;
    public SettingsMenu settingsMenu;
    
    public GameObject HUDCanvas;
    public Canvas HUBCanvas;
    
    [Header ("Tutorial")]
    public List<TutorialSegment> HUDTutorial = new();
    public List<Transform> HUDTutorialElements = new();
    
    [Header("Inventory UI Refs")]
    public Image weightFillInv;
    public Image weightPreviewFillInv;
    public TextMeshProUGUI weightStateText;
    public TextMeshProUGUI totalWeightText;
    public TextMeshProUGUI maxWeightText;

    public TextMeshProUGUI totalBountyText;

    //public Image passiveBackground;
    public Image passiveIcon;

    [Header("Weight HUD Refs")] 
    public float normalizedWeight;
    
    public Image weightFill;
    public Image weightPreviewFill;
    public Sprite weightFillGreen;
    public Sprite weightFillYellow;
    public Sprite weightFillRed;

    [Header ("Mage UI Refs")]
    public GameObject mageSpawnNotif;

    [Header("HUD UI Refs")] 
    public GameObject interactTextUI;
    public TextMeshProUGUI interactText;
    public GameObject openInventoryText;
    public GameObject emergencyExitText;

    private String lastInteracted;

    public GameObject portalSpawnNotif;
    
    public TextMeshProUGUI textTotalWeight;
    public TextMeshProUGUI textTotalBounty;
    
    public TextMeshProUGUI textWeightPreview;
    public TextMeshProUGUI textBountyPreview;
    public GameObject objectWeightPreview;
    public GameObject objectBountyPreview;

    [Header("Object Trigger UI Refs")] 
    public GameObject triggeredObject;
    public GameObject mashUI;
    public Image mashBarFill;
    public bool isMashing;
    private ButtonMash mashScript;
    
    [Header ("Object Pick Up Notification Refs")]
    public PopupUI objectPopupUI;
    
    public InventorySystem inventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            OpenMenu("MainMenu");
            
            if (!GraphicsSettings.Instance.hasAppliedCustomSettings) 
                GraphicsSettings.Instance.SetFPS(1); //Set FPS to 60

            return;
        }
        
        if (SceneManager.GetActiveScene().name == "Game")
        {
            inventory = GameObject.Find("InventoryContainer").GetComponent<InventoryContainer>().inventorySystem;
            weightFill = GameObject.Find("WeightFill").GetComponent<Image>();
            UpdatePassiveUI();
        }
        
        player = PlayerController.Instance;
            
        objectPopupUI = player.itemPickupUI;
            
        if (textTotalWeight != null) 
            textTotalWeight.SetText("Total Weight: "+inventory.totalWeight);
        if (textTotalBounty != null) 
            textTotalBounty.SetText("" + inventory.totalBounty);
        if (objectPopupUI != null) 
            objectPopupUI.gameObject.SetActive(false); 
        if (mageSpawnNotif != null)
            mageSpawnNotif.SetActive(false);
        if (portalSpawnNotif != null)
            portalSpawnNotif.SetActive(false);
        
        if (interactText == null)
            interactText = GameObject.Find("InteractText").GetComponent<TextMeshProUGUI>();
        interactTextUI.SetActive(false);

        if (GameManager.Instance.PlayerPassives.Has(PassiveAbilities.EmergencyExit))
        {
            if (emergencyExitText != null) 
                emergencyExitText.SetActive(true);
        }
            
        
        //UIMenuStack.Clear();
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            UpdateWeightUI();
            UpdateInventoryUI();
        }
        
        if (isMashing)
            UpdateMashBar();
    }

    public void StartTutorial()
    {
        if (!TutorialMenu.Instance.HasCompletedTutorial(HUDTutorial[0]))
        {
            TutorialMenu.Instance.CacheTutorialContent(HUDTutorial, HUDTutorialElements);
            OpenMenu("TutorialMenu");
        }
    }

    public void UpdateInventoryUI()
    {
        switch (PlayerController.Instance.currentState)
        {
            case PlayerController.WeightState.Light:
                weightStateText.text = ("Light");
                break;
            case PlayerController.WeightState.Medium:
                weightStateText.text = ("Moderate");
                break;
            case PlayerController.WeightState.Heavy:
                weightStateText.text = ("Heavy");
                break;
            case PlayerController.WeightState.Overweight:
                weightStateText.text = ("Overweight");
                break;
        }
        
        maxWeightText.text = ("" + GameManager.Instance.maxWeight);
        totalWeightText.text = (inventory.totalWeight + " /");

        if (inventory.totalBounty > 0) 
            totalBountyText.text = ("" + inventory.totalBounty);
        else
            totalBountyText.text = ("0");
    }

    private void UpdatePassiveUI()
    {
        if (GameManager.Instance.PlayerPassives.Has(PassiveAbilities.None))
        {
            if (passiveIcon.gameObject.activeSelf) 
                passiveIcon.gameObject.SetActive(true);
            
            passiveIcon.sprite = GameManager.Instance.PlayerPassives.equippedPassive.passiveInventoryIcon;
        }
        else
        {
            passiveIcon.gameObject.SetActive(false);
        }
    }

    public void OpenMenu(string menu)
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            GameManager.Instance.PauseGame(1);
            
            if (openInventoryText != null) 
                openInventoryText.SetActive(false);
        }
        
        InputIconManager.Instance.RefreshIcons();

        switch (menu)
        {
            case ("InventoryMenu"):
                UIMenuStack.Push(inventoryMenu);
                break;
            case ("PauseMenu"):
                UIMenuStack.Push(pauseMenu);
                break;
            case ("HelpMenu"):
                UIMenuStack.Push(helpMenu);
                break;
            case ("LoadoutMenu"):
                UIMenuStack.Push(loadoutMenu);
                break;
            case ("ProgressionMenu"):
                UIMenuStack.Push(progressionMenu);
                break;
            case ("TutorialMenu"):
                UIMenuStack.PushOverlay(tutorialMenu);
                break;
            case ("MainMenu"):
                UIMenuStack.Push(mainMenu);
                break;
            case ("SettingsMenu"):
                UIMenuStack.Push(settingsMenu);
                break;
        }
    }

    public void HideMenu()
    {
        if (openInventoryText != null) 
            openInventoryText.SetActive(true);

        switch (UIMenuStack.Current)
        {
            case (InventoryMenu):
                break;
            case (PauseMenu):
                break;
            case (HelpMenu):
                UIMenuStack.Pop();
                return;
            case (LoadoutMenu):
                break;
            case (ProgressionMenu):
                break;
            case (TutorialMenu):
                UIMenuStack.PopOverlay();
                
                if (UIMenuStack.Current != null)
                {
                    UIMenuStack.Current.OnShowMenu();
                    return;
                }

                break;
            case (MainMenu):
                break;
            case (SettingsMenu):
                UIMenuStack.Pop();
                return;
        }
        
        UIMenuStack.Clear();
        
        if (SceneManager.GetActiveScene().name != "MainMenu") 
            GameManager.Instance.PauseGame(0);
            
    }
    
    public void SetTriggeredObject(GameObject objectTriggered)
    {
        if (objectTriggered.GetComponent<ButtonMash>())
        {
            mashScript = objectTriggered.GetComponent<ButtonMash>();
            isMashing = true;
        }
    }

    public void ToggleInteractText(bool showText, string interactType)
    {
        if (SceneManager.GetActiveScene().name == "MainMenu")
            return;
        
        if (!showText)
        {
            interactTextUI.SetActive(false);
            //Debug.Log("turn off text");
            return;
        }

        if (interactType == "")
        {
            if (SceneManager.GetActiveScene().name == "HUB") 
                interactText.SetText("Interact");
            else
                interactText.SetText("Steal");

            lastInteracted = null;
        }
        
        lastInteracted = interactType;

        switch (lastInteracted)
        {
            case "Object":
                interactText.SetText("Steal");
                break;
            case "Interactable":
                interactText.SetText("Interact");
                break;
            case "MashEvent":
                interactText.SetText("Mash");
                break;
            case "Mole":
                interactText.SetText("Enter hole");
                break;
            case "Chest":
                interactText.SetText("Use key");
                break;
        }
        
        interactTextUI.SetActive(true);
    }

    public void ShowItemPopupUI(InventoryItemData itemData, PopupUI.PopupType popupType)
    {
        PlayerController.Instance.itemPickupUI.SetPopupContent(itemData, popupType);

        float displayTime;
        
        if (popupType == PopupUI.PopupType.Stolen)
            displayTime = 3.5f;
        else 
            displayTime = 2.5f;
        
        StartCoroutine(ItemPickupNotif(displayTime));
    }

    public void ShowMageSpawnNotif()
    {
        StartCoroutine(MageSpawnNotif());
    }

    public void ShowPortalSpawnNotif()
    {
        StartCoroutine(PortalSpawnNotif());
    }
    
    private IEnumerator MageSpawnNotif()
    {
        mageSpawnNotif.SetActive(true);
        
        yield return new WaitForSeconds(2.5f);

        mageSpawnNotif.SetActive(false);
    }
    
    private IEnumerator PortalSpawnNotif()
    {
        portalSpawnNotif.SetActive(true);
        
        yield return new WaitForSeconds(2.5f);

        portalSpawnNotif.SetActive(false);
    }

    private IEnumerator ItemPickupNotif(float displayTime)
    {
        objectPopupUI.gameObject.SetActive(true);
        
        yield return new WaitForSeconds(displayTime);

        objectPopupUI.gameObject.SetActive(false);
    }
    
    private void UpdateMashBar()
    {
        float normalizedTimeRemaining = mashScript.timeRemaining / mashScript.maxEventTime;
        mashBarFill.fillAmount = 1 - normalizedTimeRemaining;
    }

    public void UpdateTotals()
    {
        textTotalWeight.SetText("Total Weight: "+inventory.totalWeight);
        textTotalBounty.SetText("" + inventory.totalBounty);
    }
    
    private void UpdateWeightUI()
    {
        normalizedWeight = inventory.totalWeight / GameManager.Instance.maxWeight;
        weightFill.fillAmount = normalizedWeight;
        weightFillInv.fillAmount = normalizedWeight;
        
        //Change UI colour based on weight
        switch (PlayerController.Instance.currentState)
        {
            case PlayerController.WeightState.Light:
                weightFill.sprite = weightFillGreen;
                weightFillInv.sprite = weightFillGreen;
                break;
            case PlayerController.WeightState.Medium:
                weightFill.sprite = weightFillYellow;
                weightFillInv.sprite = weightFillYellow;
                break;
            case PlayerController.WeightState.Heavy:
            case PlayerController.WeightState.Overweight:
                weightFill.sprite = weightFillRed;
                weightFillInv.sprite = weightFillRed;
                break;
        }
    }

    public void PlayPromptButtonAnim()
    {
        openInventoryText.GetComponentInChildren<Animator>().Play("InventoryButton");
    }
    
    public void ShowPreviewItem(InventoryItemData itemData)
    {
        float previewWeight = inventory.totalWeight + itemData.itemWeight;
        float normalizedWeightPreview = previewWeight / GameManager.Instance.maxWeight;
        weightPreviewFill.fillAmount = normalizedWeightPreview;
        weightPreviewFillInv.fillAmount = normalizedWeightPreview;
        
        textWeightPreview.color = Color.forestGreen;
        textWeightPreview.SetText("+ " + itemData.itemWeight);
        textBountyPreview.color = Color.forestGreen;
        textBountyPreview.SetText("+ " + itemData.itemPrice);
        objectWeightPreview.SetActive(true);
        objectBountyPreview.SetActive(true);
        
    }
    
    public void DisablePreview()
    {
        weightPreviewFill.fillAmount = 0f;
        weightPreviewFillInv.fillAmount = 0f;
        
        objectWeightPreview.SetActive(false);
        objectBountyPreview.SetActive(false);
        
    }
    
    private IEnumerator ItemStolen(InventoryItemData itemData)
    {
        textWeightPreview.color = Color.darkRed;
        textWeightPreview.SetText("- " + itemData.itemWeight);
        textBountyPreview.color = Color.darkRed;
        textBountyPreview.SetText("- " + itemData.itemPrice);
        objectWeightPreview.SetActive(true);
        objectBountyPreview.SetActive(true);
        
        yield return new WaitForSeconds(4f);
        
        objectWeightPreview.SetActive(false);
        objectBountyPreview.SetActive(false);
    }
    
    public void LoadScene()
    {
        AbilityManager.Instance.InterruptAllAbilities();
        SceneManager.LoadScene("MainMenu");
        GameManager.Instance.PauseGame(0);
        
    }
    
    private void OnEnable()
    {
        navigateAction.action.performed += OnNavigate;
        navigateAction.action.Enable();
        
        submitAction.action.performed += OnSubmit;
        submitAction.action.Enable();
        
        cancelAction.action.performed += OnCancel;
        cancelAction.action.Enable();
        
        buttonNorthAction.action.performed += OnButtonNorth;
        buttonNorthAction.action.Enable();
        
        buttonWestAction.action.performed += OnButtonWest;
        buttonWestAction.action.Enable();
    }

    private void OnDisable()
    {
        navigateAction.action.performed -= OnNavigate;
        navigateAction.action.Disable();
        
        submitAction.action.performed -= OnSubmit;
        submitAction.action.Disable();
        
        cancelAction.action.performed -= OnCancel;
        cancelAction.action.Disable();
        
        buttonNorthAction.action.performed -= OnButtonNorth;
        buttonNorthAction.action.Disable();
        
        buttonWestAction.action.performed -= OnButtonWest;
        buttonWestAction.action.Disable();
    }

    private void OnNavigate(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        UIMenuStack.Current?.OnNavigate(input);
    }

    private void OnSubmit(InputAction.CallbackContext context)
    {
        UIMenuStack.Current?.OnSubmit();
    }
    
    private void OnCancel(InputAction.CallbackContext context)
    {
        UIMenuStack.Current?.OnCancel();
    }

    private void OnButtonNorth(InputAction.CallbackContext context)
    {
        UIMenuStack.Current?.OnButtonNorth();
    }

    private void OnButtonWest(InputAction.CallbackContext context)
    {
        UIMenuStack.Current?.OnButtonWest();
    }
}
