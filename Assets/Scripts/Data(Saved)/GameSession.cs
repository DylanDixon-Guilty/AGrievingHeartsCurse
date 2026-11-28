using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores game progression data that persists between scenes and can be exported to or restored from a save file
/// </summary>
public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Header("Temporary Return Information")]
    public string ReturnNode { get; private set; }
    public List<string> ReturnNodeHistory { get; private set; } = new List<string>();
    public string ReturnScene { get; private set; }

    [Header("Saved Player Location")]
    public string SavedScene { get; private set; }
    public string SavedNode { get; private set; }
    public List<string> SavedNodeHistory { get; private set; } = new List<string>();

    private Dictionary<string, bool> flags = new Dictionary<string, bool>();
    private HashSet<string> collectedLootableIDs = new HashSet<string>();
    private HashSet<string> collectedReferenceIDs = new HashSet<string>();
    private Dictionary<string, ItemsData> pendingDrawings = new Dictionary<string, ItemsData>();

    private ItemsData[] savedInventory = new ItemsData[12];

    private bool hasSavedInventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            Debug.Log("GameSession has been deleted");
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    #region Game Flags

    public bool GetFlag(string _flagName)
    {
        if (string.IsNullOrWhiteSpace(_flagName))
        {
            Debug.LogWarning("GameSession: Cannot get a flag with an empty name.");
            return false;
        }

        if (flags.TryGetValue(_flagName, out bool _value))
        {
            return _value;
        }

        return false;
    }

    public void SetFlag(string _flagName, bool _value)
    {
        if (string.IsNullOrWhiteSpace(_flagName))
        {
            Debug.LogWarning("GameSession: Cannot set a flag with an empty name.");
            return;
        }

        flags[_flagName] = _value;
        Debug.Log($"GameSession: Flag '{_flagName}' set to {_value}.");
    }

    public Dictionary<string, bool> GetAllFlags()
    {
        return new Dictionary<string, bool>(flags);
    }

    #endregion

    #region Temporary Return Navigation

    public void SetNavigationState(string _sceneName, string _nodeName, List<string> _nodeHistory)
    {
        if (string.IsNullOrWhiteSpace(_sceneName))
        {
            Debug.LogWarning("GameSession: Cannot save an empty scrapbook scene name.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_nodeName))
        {
            Debug.LogWarning("GameSession: Cannot save an empty scrapbook node name.");
            return;
        }

        ReturnScene = _sceneName;
        ReturnNode = _nodeName;
        ReturnNodeHistory = _nodeHistory != null ? new List<string>(_nodeHistory): new List<string>();
    }

    public void ClearSessionData()
    {
        ReturnNodeHistory.Clear();
        ReturnScene = null;
        ReturnNode = null;
    }

    #endregion

    #region Saved Player Navigation

    public void SetSavedNavigationState(string _sceneName, string _nodeName, List<string> _nodeHistory)
    {
        if (string.IsNullOrWhiteSpace(_sceneName))
        {
            Debug.LogWarning("GameSession: Cannot save an empty player scene name.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_nodeName))
        {
            Debug.LogWarning("GameSession: Cannot save an empty player node name.");
            return;
        }

        SavedScene = _sceneName;
        SavedNode = _nodeName;
        SavedNodeHistory = _nodeHistory != null ? new List<string>(_nodeHistory): new List<string>();
    }

    #endregion

    #region Lootable Tracking

    public void MarkLootableCollected(string _lootableID)
    {
        if (string.IsNullOrWhiteSpace(_lootableID))
        {
            Debug.LogWarning("GameSession: Cannot record a lootable with an empty ID.");
            return;
        }

        collectedLootableIDs.Add(_lootableID);
    }

    public bool IsLootableCollected(string _lootableID)
    {
        if (string.IsNullOrWhiteSpace(_lootableID))
        {
            return false;
        }

        return collectedLootableIDs.Contains(_lootableID);
    }

    #endregion

    #region Inventory

    public void SaveInventory(ItemsData[] _items)
    {
        if (_items == null)
        {
            Debug.LogWarning("GameSession: Cannot save a null inventory.");
            return;
        }

        savedInventory = new ItemsData[12];

        System.Array.Copy(_items, savedInventory, Mathf.Min(_items.Length, savedInventory.Length));
        hasSavedInventory = true;
    }

    public ItemsData[] LoadInventory()
    {
        return savedInventory != null ? (ItemsData[])savedInventory.Clone(): new ItemsData[12];
    }

    public bool HasSavedInventory()
    {
        return hasSavedInventory;
    }

    #endregion

    #region Reference Tracking

    public bool IsReferenceCollected(string _referenceID)
    {
        if (string.IsNullOrWhiteSpace(_referenceID))
        {
            return false;
        }

        return collectedReferenceIDs.Contains(_referenceID);
    }

    /// <summary>
    /// Stores the reference drawings when collected from Ethan'sHouse
    /// </summary>
    public bool CollectReference(string _referenceID, ItemsData _drawingItem)
    {
        if (string.IsNullOrWhiteSpace(_referenceID))
        {
            Debug.LogWarning("GameSession: Cannot collect a reference with an empty ID.");
            return false;
        }

        if (_drawingItem == null)
        {
            Debug.LogWarning($"GameSession: Reference '{_referenceID}' has no drawing item assigned.");
            return false;
        }

        if (collectedReferenceIDs.Contains(_referenceID))
        {
            return false;
        }

        collectedReferenceIDs.Add(_referenceID);
        pendingDrawings.Add(_referenceID, _drawingItem);

        Debug.Log($"GameSession: Reference '{_referenceID}' collected. Drawing '{_drawingItem.ItemName}' is pending.");
        return true;
    }

    public Dictionary<string, ItemsData> GetSavedDrawings()
    {
        return new Dictionary<string, ItemsData>(pendingDrawings);
    }

    public void MarkDrawingProcessed(string _referenceID)
    {
        if (string.IsNullOrWhiteSpace(_referenceID))
        {
            return;
        }

        pendingDrawings.Remove(_referenceID);
    }

    #endregion

    #region Save and Restore

    /// <summary>
    /// Creates a SaveData snapshot of the current GameSession
    /// </summary>
    public SaveData CreateSaveData(int _slotIndex, string _chapterName)
    {
        SaveData _saveData = new SaveData(_slotIndex, _chapterName);

        // Save game flags
        foreach (KeyValuePair<string, bool> _flag in flags)
        {
            _saveData.flags.Add(new GameFlagData(_flag.Key, _flag.Value));
        }

        // Save collected world objects
        _saveData.collectedLootableIDs.AddRange(collectedLootableIDs);

        // Save collected references
        _saveData.collectedReferenceIDs.AddRange(collectedReferenceIDs);

        // Save the exact inventory contents, including empty slots
        for (int _i = 0; _i < 12; _i++)
        {
            ItemsData _item = savedInventory != null && _i < savedInventory.Length ? savedInventory[_i]: null;

            _saveData.inventoryItemIDs.Add(_item != null ? _item.ItemName : "");
        }

        // Save pending drawings
        foreach (KeyValuePair<string, ItemsData> _drawing in pendingDrawings)
        {
            if (_drawing.Value == null)
            {
                continue;
            }

            _saveData.pendingDrawings.Add(new PendingDrawingData(_drawing.Key, _drawing.Value.ItemName));
        }

        // Save the player's durable location
        _saveData.currentScene = SavedScene;
        _saveData.currentNode = SavedNode;
        _saveData.currentNodeHistory.AddRange(SavedNodeHistory);

        // Save temporary return information
        _saveData.returnScene = ReturnScene;
        _saveData.returnNode = ReturnNode;
        _saveData.returnNodeHistory.AddRange(ReturnNodeHistory);

        return _saveData;
    }

    /// <summary>
    /// Replaces the current GameSession with information from a save file
    /// </summary>
    public bool RestoreFromSaveData(SaveData _saveData)
    {
        if (_saveData == null)
        {
            Debug.LogWarning("GameSession: Cannot restore from null save data.");
            return false;
        }

        // Find all ItemsData assets available in Resources/Lootables
        ItemsData[] _allItems = Resources.LoadAll<ItemsData>("Lootables");

        Dictionary<string, ItemsData> _itemsByID = new Dictionary<string, ItemsData>();

        foreach (ItemsData _item in _allItems)
        {
            if (_item == null || string.IsNullOrWhiteSpace(_item.ItemName))
            {
                continue;
            }

            if (!_itemsByID.ContainsKey(_item.ItemName))
            {
                _itemsByID.Add(_item.ItemName, _item);
            }
            else
            {
                Debug.LogWarning($"GameSession: Duplicate ItemName '{_item.ItemName}' found in Resources/Lootables.");
            }
        }

        // Clear existing session data before restoring
        ClearAllData();

        // Restore flags
        if (_saveData.flags != null)
        {
            foreach (GameFlagData _flag in _saveData.flags)
            {
                if (_flag != null && !string.IsNullOrWhiteSpace(_flag.flagName))
                {
                    flags[_flag.flagName] = _flag.value;
                }
            }
        }

        // Restore collected world objects
        if (_saveData.collectedLootableIDs != null)
        {
            foreach (string _id in _saveData.collectedLootableIDs)
            {
                if (!string.IsNullOrWhiteSpace(_id))
                {
                    collectedLootableIDs.Add(_id);
                }
            }
        }

        // Restore collected references
        if (_saveData.collectedReferenceIDs != null)
        {
            foreach (string _id in _saveData.collectedReferenceIDs)
            {
                if (!string.IsNullOrWhiteSpace(_id))
                {
                    collectedReferenceIDs.Add(_id);
                }
            }
        }

        // Restore inventory in its original slots
        savedInventory = new ItemsData[12];

        if (_saveData.inventoryItemIDs != null)
        {
            for (int _i = 0; _i < Mathf.Min(12, _saveData.inventoryItemIDs.Count); _i++)
            {
                string _itemID = _saveData.inventoryItemIDs[_i];

                if (string.IsNullOrWhiteSpace(_itemID))
                {
                    continue;
                }

                if (_itemsByID.TryGetValue(_itemID, out ItemsData _item))
                {
                    savedInventory[_i] = _item;
                }
                else
                {
                    Debug.LogWarning($"GameSession: Could not find inventory item '{_itemID}' in Resources/Lootables.");
                }
            }
        }

        hasSavedInventory = true;

        // Restore pending drawings.
        if (_saveData.pendingDrawings != null)
        {
            foreach (PendingDrawingData _drawing in _saveData.pendingDrawings)
            {
                if (_drawing == null || string.IsNullOrWhiteSpace(_drawing.referenceID) || string.IsNullOrWhiteSpace(_drawing.itemID))
                {
                    continue;
                }

                if (_itemsByID.TryGetValue(_drawing.itemID, out ItemsData _item))
                {
                    pendingDrawings[_drawing.referenceID] = _item;
                }
                else
                {
                    Debug.LogWarning($"GameSession: Could not find drawing item '{_drawing.itemID}' in Resources/Lootables.");
                }
            }
        }

        // Restore durable player location
        SavedScene = _saveData.currentScene;
        SavedNode = _saveData.currentNode;
        SavedNodeHistory = _saveData.currentNodeHistory != null ? new List<string>(_saveData.currentNodeHistory): new List<string>();

        // Restore temporary return information
        ReturnScene = _saveData.returnScene;
        ReturnNode = _saveData.returnNode;
        ReturnNodeHistory = _saveData.returnNodeHistory != null ? new List<string>(_saveData.returnNodeHistory): new List<string>();

        Debug.Log($"GameSession: Successfully restored Slot {_saveData.slotIndex + 1}.");

        return true;
    }

    #endregion

    public void ClearAllData()
    {
        flags.Clear();
        ReturnNodeHistory.Clear();
        collectedLootableIDs.Clear();
        collectedReferenceIDs.Clear();
        pendingDrawings.Clear();

        savedInventory = new ItemsData[12];

        ReturnScene = null;
        ReturnNode = null;
        hasSavedInventory = false;

        SavedScene = null;
        SavedNode = null;
        SavedNodeHistory.Clear();
    }
}