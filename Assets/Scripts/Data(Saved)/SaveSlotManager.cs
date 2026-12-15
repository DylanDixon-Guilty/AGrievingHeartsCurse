using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Handles the creation, reading, and writing of the three save slots
/// </summary>
public class SaveSlotManager : MonoBehaviour
{
    public static SaveSlotManager Instance { get; private set; }

    [SerializeField] private StartCutScene _startCutScene;

    private const int TOTAL_SAVE_SLOTS = 3;
    private int activeSlotIndex = -1;

    public enum SlotSelectionMode
    {
        NewSession,
        ContinueSession
    }

    private SlotSelectionMode currentSelectionMode;
    public bool IsNewSessionMode => currentSelectionMode == SlotSelectionMode.NewSession;

    private string SaveDirectory => Application.persistentDataPath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Sets whether the player is creating or continuing a session
    /// True means the player presses Start. False means the player clicked Continue
    /// </summary>
    public void SetSelectionMode(bool _newSession)
    {
        currentSelectionMode = _newSession ? SlotSelectionMode.NewSession: SlotSelectionMode.ContinueSession;
    }

    /// <summary>
    /// Handles the selection of a save slot button
    /// </summary>
    public void SelectSlot(int _slotIndex)
    {
        Debug.Log($"SaveSlotManager: SelectSlot() was called. Slot index: {_slotIndex}, Mode: {currentSelectionMode}");

        if (!IsValidSlot(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Invalid slot index {_slotIndex}.");
            return;
        }

        if (currentSelectionMode == SlotSelectionMode.NewSession)
        {
            string _startingChapter = "Chapter 1";

            if (!CreateNewSlot(_slotIndex, _startingChapter))
            {
                return;
            }

            Debug.Log($"SaveSlotManager: Starting a new session in Slot {_slotIndex + 1}.");

            if (_startCutScene != null) _startCutScene.BeginCutScene(_startCutScene.cutSceneName);

            LoadingScreen.LoadScene("CutScenes");
        }
        else
        {
            SaveData _saveData = LoadSlot(_slotIndex);

            if (_saveData == null)
            {
                return;
            }

            if (GameSession.Instance == null)
            {
                Debug.LogError("SaveSlotManager: Cannot restore save because GameSession.Instance is missing.");
                return;
            }

            GameSession.Instance.RestoreFromSaveData(_saveData);
            Debug.Log($"SaveSlotManager: Continuing Slot {_slotIndex + 1}.");

            if (string.IsNullOrWhiteSpace(_saveData.currentScene))
            {
                Debug.LogError("SaveSlotManager: No saved scene was found.");
                return;
            }

            LoadingScreen.LoadScene(_saveData.currentScene);
        }
    }

    /// <summary>
    /// Returns the file path belonging to a particular slot
    /// </summary>
    private string GetSlotPath(int _slotIndex)
    {
        return Path.Combine(SaveDirectory, $"SaveSlot{_slotIndex + 1}.json");
    }

    /// <summary>
    /// Checks whether a slot number is valid
    /// </summary>
    private bool IsValidSlot(int _slotIndex)
    {
        return _slotIndex >= 0 && _slotIndex < TOTAL_SAVE_SLOTS;
    }

    /// <summary>
    /// Checks whether a save file exists in a particular slot
    /// </summary>
    public bool HasSave(int _slotIndex)
    {
        if (!IsValidSlot(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Invalid slot index {_slotIndex}.");
            return false;
        }

        return File.Exists(GetSlotPath(_slotIndex));
    }

    /// <summary>
    /// Deletes the save file belonging to the slot the player selected
    /// </summary>
    public bool DeleteSlot(int _slotIndex)
    {
        if (!IsValidSlot(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Cannot delete invalid slot {_slotIndex}.");
            return false;
        }

        if (!HasSave(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Slot {_slotIndex + 1} is already empty.");
            return false;
        }

        try
        {
            File.Delete(GetSlotPath(_slotIndex));

            // Clear the active slot if it was the one deleted
            if (activeSlotIndex == _slotIndex)
            {
                activeSlotIndex = -1;
            }

            Debug.Log($"SaveSlotManager: Deleted the save in Slot {_slotIndex + 1}.");
            return true;
        }
        catch (Exception _exception)
        {
            Debug.LogWarning($"SaveSlotManager: Failed to delete Slot {_slotIndex + 1}. {_exception.Message}");
            return false;
        }
    }

    /// <summary>
    /// Creates a fresh save in the selected slot
    /// This overwrites any existing save in that slot
    /// </summary>
    public bool CreateNewSlot(int _slotIndex, string _startingChapter)
    {
        if (!IsValidSlot(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Cannot create invalid slot {_slotIndex}.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(_startingChapter))
        {
            Debug.LogWarning("SaveSlotManager: Starting chapter cannot be empty.");
            return false;
        }

        if (GameSession.Instance == null)
        {
            Debug.LogError("SaveSlotManager: Cannot create a new session because GameSession.Instance is missing.");
            return false;
        }

        // Clear any previous session information
        GameSession.Instance.ClearAllData();

        // Create a fresh save using the current GameSession
        SaveData _newSave = GameSession.Instance.CreateSaveData(_slotIndex, _startingChapter);

        if (!WriteSaveFile(_newSave))
        {
            return false;
        }

        activeSlotIndex = _slotIndex;

        Debug.Log($"SaveSlotManager: Created a new session in Slot {_slotIndex + 1}.");

        return true;
    }

    /// <summary>
    /// Reads the save data from a selected slot
    /// This stage selects the slot but does not yet restore gameplay progress
    /// </summary>
    public SaveData LoadSlot(int _slotIndex)
    {
        if (!IsValidSlot(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Cannot load invalid slot {_slotIndex}.");
            return null;
        }

        if (!HasSave(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Slot {_slotIndex + 1} is empty.");
            return null;
        }

        try
        {
            string _json = File.ReadAllText(GetSlotPath(_slotIndex));
            SaveData _saveData = JsonUtility.FromJson<SaveData>(_json);

            if (_saveData == null || _saveData.slotIndex != _slotIndex)
            {
                Debug.LogWarning($"SaveSlotManager: Slot {_slotIndex + 1} contains invalid save data.");
                return null;
            }

            activeSlotIndex = _slotIndex;

            Debug.Log($"SaveSlotManager: Selected Slot {_slotIndex + 1}.");

            return _saveData;
        }
        catch (Exception _exception)
        {
            Debug.LogError($"SaveSlotManager: Failed to load Slot {_slotIndex + 1}. {_exception.Message}");
            return null;
        }
    }

    /// <summary>
    /// Saves the current GameSession to the active save slot
    /// If no chapter name is provided, the existing chapter name is preserved
    /// </summary>
    public bool SaveCurrentSession(string _chapterName = null)
    {
        if (activeSlotIndex == -1)
        {
            Debug.LogWarning("SaveSlotManager: Cannot save because no save slot is active.");
            return false;
        }

        if (GameSession.Instance == null)
        {
            Debug.LogWarning("SaveSlotManager: Cannot save because GameSession.Instance is missing.");
            return false;
        }

        // Preserve the existing chapter name unless a new one is provided
        if (string.IsNullOrWhiteSpace(_chapterName))
        {
            SaveData _existingSave = GetSlotInfo(activeSlotIndex);

            if (_existingSave == null)
            {
                Debug.LogWarning("SaveSlotManager: Could not retrieve existing save information.");
                return false;
            }

            _chapterName = _existingSave.chapterName;
        }

        // Create an updated snapshot of the current session
        SaveData _saveData = GameSession.Instance.CreateSaveData(activeSlotIndex, _chapterName);

        if (!WriteSaveFile(_saveData))
        {
            return false;
        }

        Debug.Log($"SaveSlotManager: Saved current session to Slot {activeSlotIndex + 1}.");
        return true;
    }

    /// <summary>
    /// Writes save data to its corresponding file
    /// </summary>
    private bool WriteSaveFile(SaveData _saveData)
    {
        try
        {
            string _path = GetSlotPath(_saveData.slotIndex);
            string _json = JsonUtility.ToJson(_saveData, true);

            File.WriteAllText(_path, _json);

            return true;
        }
        catch (Exception _exception)
        {
            Debug.LogError($"SaveSlotManager: Failed to write save file. {_exception.Message}");
            return false;
        }
    }

    /// <summary>
    /// Returns the save data for a slot without selecting it
    /// Useful for displaying information in the Continue menu
    /// </summary>
    public SaveData GetSlotInfo(int _slotIndex)
    {
        if (!HasSave(_slotIndex))
        {
            return null;
        }

        try
        {
            string _json = File.ReadAllText(GetSlotPath(_slotIndex));
            SaveData _saveData = JsonUtility.FromJson<SaveData>(_json);

            if (_saveData == null || _saveData.slotIndex != _slotIndex)
            {
                return null;
            }

            return _saveData;
        }
        catch (Exception _exception)
        {
            Debug.LogError($"SaveSlotManager: Failed to read Slot {_slotIndex + 1}. {_exception.Message}");
            return null;
        }
    }

    /// <summary>
    /// Returns the currently selected save slot
    /// </summary>
    public int GetActiveSlotIndex()
    {
        return activeSlotIndex;
    }
}