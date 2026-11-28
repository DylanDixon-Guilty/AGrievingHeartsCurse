using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores the information needed to save and restore a complete game session
/// </summary>
[Serializable]
public class SaveData
{
    [Header("Save Slot Information")]
    public int slotIndex;
    public string chapterName;
    public string lastSaveTime;

    [Header("Game Progression")]
    public List<GameFlagData> flags = new List<GameFlagData>();

    [Header("Collected Objects")]
    public List<string> collectedLootableIDs = new List<string>();
    public List<string> collectedReferenceIDs = new List<string>();

    [Header("Inventory")]
    // Each entry represents one inventory slot. Empty slots are stored as empty strings
    public List<string> inventoryItemIDs = new List<string>();

    [Header("Pending Drawings")]
    public List<PendingDrawingData> pendingDrawings = new List<PendingDrawingData>();

    [Header("Player Location")]
    public string currentScene;
    public string currentNode;
    public List<string> currentNodeHistory = new List<string>();

    [Header("Temporary Return Information")]
    public string returnScene;
    public string returnNode;
    public List<string> returnNodeHistory = new List<string>();

    public SaveData()
    {

    }

    public SaveData(int _slotIndex, string _chapterName)
    {
        slotIndex = _slotIndex;
        chapterName = _chapterName;
        lastSaveTime = DateTime.Now.ToString("O");
    }
}

/// <summary>
/// Stores an individual game flag and its value
/// </summary>
[Serializable]
public class GameFlagData
{
    public string flagName;
    public bool value;

    public GameFlagData(string _flagName, bool _value)
    {
        flagName = _flagName;
        value = _value;
    }
}

/// <summary>
/// Stores a pending drawing using its reference ID and ItemsData identifier
/// </summary>
[Serializable]
public class PendingDrawingData
{
    public string referenceID;
    public string itemID;

    public PendingDrawingData(string _referenceID, string _itemID)
    {
        referenceID = _referenceID;
        itemID = _itemID;
    }
}