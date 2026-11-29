using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Will handle the basic functions of the menus, like Options or Main Menu
/// </summary>
public class MenuFunctions : MonoBehaviour
{
    [Tooltip("(Only assign if Main UI is in Scene)")]
    [SerializeField] private GameObject playerInteractionUI; // The UI that housed in the Main UI

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject selectionMenu; // The default page for the pauseMenu
    [SerializeField] private GameObject optionsMenu;

    [Header("Save Slot Menu")]
    [Tooltip("Only assigned in the MainMenu Scene")]
    [SerializeField] private SaveSlotMenuUI _saveSlotMenuUI;

    [Header("Confirmation Page")]
    [SerializeField] private ConfirmationPage _confirmationPage;

    [Header("Audio Settings")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundEffectsSlider;

    public bool isPaused = false;

    private void Start()
    {
        pauseMenu.SetActive(false);
        selectionMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }

    private void Update()
    {
        if (ConfirmationPage.IsOpen) return; // So the player can't pause the game whilst the Confirmation page is open

        if (Keyboard.current.escapeKey.wasPressedThisFrame) PauseGame();
        
        if (isPaused)
        {
            if(playerInteractionUI != null) playerInteractionUI.SetActive(false);
            
            pauseMenu.SetActive(true);
        }
        else
        {
            if(playerInteractionUI != null) playerInteractionUI.SetActive(true);
            
            pauseMenu.SetActive(false);
        }
    }

    /// <summary>
    /// Put the player into a new scene (based on the text typed in the button inspector)
    /// </summary>
    public void NewScene(string nameOfScene)
    {
        if (_confirmationPage == null)
        {
            Debug.LogWarning("MenuFunctions: ConfirmationPage reference is missing.");
            return;
        }

        _confirmationPage.ShowConfirmation("You're about to return to the main menu.", () => LoadingScreen.LoadScene(nameOfScene));
        Time.timeScale = 1.0f; 
        isPaused = false;
    }

    /// <summary>
    /// When player presses the ESC key, pause the game (or unpause if already paused)
    /// </summary>
    public void PauseGame()
    {
        if (!isPaused)
        {
            Time.timeScale = 0f;
            pauseMenu.SetActive(true);
            isPaused = true;
            if (playerInteractionUI != null)
            {
                playerInteractionUI.SetActive(false);

            }
        }
        else
        {
            Time.timeScale = 1f;
            pauseMenu.SetActive(false);
            isPaused = false;
            if (playerInteractionUI != null)
            {
                playerInteractionUI.SetActive(true);

            }
        }

    }

    /// <summary>
    /// Sets the save slot menu to New Session mode
    /// </summary>
    public void StartNewSession()
    {
        if (SaveSlotManager.Instance == null)
        {
            Debug.LogWarning("MenuFunctions: SaveSlotManager.Instance was not found.");
            return;
        }

        SaveSlotManager.Instance.SetSelectionMode(true);

        if (_saveSlotMenuUI != null)
        {
            _saveSlotMenuUI.RefreshSlots(true);
        }
    }

    /// <summary>
    /// Sets the save slot menu to Continue Session mode
    /// </summary>
    public void ContinueSession()
    {
        if (SaveSlotManager.Instance == null)
        {
            Debug.LogWarning("MenuFunctions: SaveSlotManager.Instance was not found.");
            return;
        }

        SaveSlotManager.Instance.SetSelectionMode(false);

        if (_saveSlotMenuUI != null)
        {
            _saveSlotMenuUI.RefreshSlots(false);
        }
    }

    /// <summary>
    /// Handles save slot selection based on the slot chosen
    /// </summary>
    public void SelectSaveSlot(int _slotIndex)
    {
        if (SaveSlotManager.Instance == null)
        {
            Debug.LogWarning("MenuFunctions: SaveSlotManager.Instance was not found.");
            return;
        }

        // Only ask for confirmation when starting a new session in a slot that already contains saved data
        if (SaveSlotManager.Instance.IsNewSessionMode && SaveSlotManager.Instance.HasSave(_slotIndex))
        {
            if (_confirmationPage == null)
            {
                Debug.LogWarning("MenuFunctions: ConfirmationPage reference is missing.");
                return;
            }

            _confirmationPage.ShowConfirmation("Overwriting this save will delete the previous one, losing all progress in this save.", () => SaveSlotManager.Instance.SelectSlot(_slotIndex));
            return;
        }

        // Empty slots and Continue selections proceed immediately.
        SaveSlotManager.Instance.SelectSlot(_slotIndex);
    }

    /// <summary>
    /// If the player presses the X button and then presses yes, delete the save
    /// </summary>
    public void DeleteSaveSlot(int _slotIndex)
    {
        if (SaveSlotManager.Instance == null || _confirmationPage == null)
        {
            Debug.LogWarning("MenuFunctions: A required save system reference is missing.");
            return;
        }

        _confirmationPage.ShowConfirmation("Deleting this save will permanently erase all progress in this session.", () => 
        { if (SaveSlotManager.Instance.DeleteSlot(_slotIndex)) _saveSlotMenuUI.RefreshSlots(SaveSlotManager.Instance.IsNewSessionMode);});
    }

    public void ExitGame()
    {
        if (_confirmationPage == null)
        {
            Debug.LogWarning("MenuFunctions: ConfirmationPage reference is missing.");
            return;
        }

        _confirmationPage.ShowConfirmation("You're about to exit the game.", () => Application.Quit());
    }

    /// <summary>
    /// Updates the Master volume
    /// </summary>
    public void SetMasterVolume()
    {
        SetVolume("Master", masterSlider.value);
    }

    /// <summary>
    /// Updates the Music volume
    /// </summary>
    public void SetMusicVolume()
    {
        SetVolume("Music", musicSlider.value);
    }

    /// <summary>
    /// Updates the Sound Effects volume
    /// </summary>
    public void SetSoundEffectsVolume()
    {
        SetVolume("SoundEffects", soundEffectsSlider.value);
    }

    /// <summary>
    /// Adjust volume for the player
    /// </summary>
    private void SetVolume(string _parameterName, float _sliderValue)
    {
        float _volume = Mathf.Log10(Mathf.Max(_sliderValue, 0.0001f)) * 20f;
        audioMixer.SetFloat(_parameterName, _volume);
    }
}