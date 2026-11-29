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
    [SerializeField] private SaveSlotMenuUI saveSlotMenuUI;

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
        if (Keyboard.current.escapeKey.wasPressedThisFrame) PauseGame();
    }

    /// <summary>
    /// Put the player into a new scene (based on the text typed in the button inspector)
    /// </summary>
    public void NewScene(string nameOfScene)
    {
        Time.timeScale = 1.0f;
        isPaused = false;
        LoadingScreen.LoadScene(nameOfScene);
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

        if (saveSlotMenuUI != null)
        {
            saveSlotMenuUI.RefreshSlots(true);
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

        if (saveSlotMenuUI != null)
        {
            saveSlotMenuUI.RefreshSlots(false);
        }
    }

    /// <summary>
    /// Forwards the selected save slot to the persistent SaveSlotManager
    /// </summary>
    public void SelectSaveSlot(int _slotIndex)
    {
        if (SaveSlotManager.Instance == null)
        {
            Debug.LogWarning("MenuFunctions: SaveSlotManager.Instance was not found.");
            return;
        }

        SaveSlotManager.Instance.SelectSlot(_slotIndex);
    }

    public void ExitGame()
    {
        Application.Quit();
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