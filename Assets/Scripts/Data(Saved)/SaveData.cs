using System;

/// <summary>
/// What information will be saved and will be presented to the player when selecting a save slot to continue on
/// </summary>
[Serializable]
public class SaveData
{
    public int slotIndex;
    public string chapterName;
    public string lastSaveTime;

    public SaveData(int _slotIndex, string _chapterName)
    {
        slotIndex = _slotIndex;
        chapterName = _chapterName;
        lastSaveTime = DateTime.Now.ToString("O");
    }
}