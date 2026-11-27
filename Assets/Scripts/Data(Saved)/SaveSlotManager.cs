using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Handles the creation, reading, and writing of the three save slots
/// </summary>
public class SaveSlotManager : MonoBehaviour
{
    public static SaveSlotManager Instance { get; private set; }

    private const int TOTAL_SAVE_SLOTS = 3;

    private int activeSlotIndex = -1;

    public enum SlotSelectionMode
    {
        NewSession,
        ContinueSession
    }

    private SlotSelectionMode currentSelectionMode;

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
        if (!IsValidSlot(_slotIndex))
        {
            Debug.LogWarning($"SaveSlotManager: Invalid slot index {_slotIndex}.");
            return;
        }

        if (currentSelectionMode == SlotSelectionMode.NewSession)
        {
            // TODO: Replace this with your actual starting chapter.
            string _startingChapter = "Chapter 1";

            if (!CreateNewSlot(_slotIndex, _startingChapter))
            {
                return;
            }

            Debug.Log($"SaveSlotManager: Starting a new session in Slot {_slotIndex + 1}.");

            // Scene transition will be connected later.
        }
        else
        {
            SaveData _saveData = LoadSlot(_slotIndex);

            if (_saveData == null)
            {
                return;
            }

            Debug.Log($"SaveSlotManager: Continuing Slot {_slotIndex + 1}.");

            // Loading the saved gameplay progress will be connected later.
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

        SaveData _newSave = new SaveData(_slotIndex, _startingChapter);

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
    /// -1 means no slot has been selected
    /// </summary>
    public int GetActiveSlotIndex()
    {
        return activeSlotIndex;
    }
}