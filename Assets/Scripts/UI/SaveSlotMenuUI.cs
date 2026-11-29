using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Updates the three save slot buttons with their saved session information
/// Showing the information in text form on the button
/// </summary>
public class SaveSlotMenuUI : MonoBehaviour
{
    [Header("Save Slot Buttons")]
    [SerializeField] private Button[] slotButtons = new Button[3];

    [Header("Save Slot Text")]
    [SerializeField] private TMP_Text[] slotTexts = new TMP_Text[3];

    [Header("Delete Save Buttons")]
    [SerializeField] private Button[] deleteSlotButtons = new Button[3];

    /// <summary>
    /// Updates all three slots based on the current selection mode
    /// True = New Session, False = Continue Session
    /// </summary>
    public void RefreshSlots(bool _newSession)
    {
        if (SaveSlotManager.Instance == null)
        {
            Debug.LogWarning("SaveSlotMenuUI: SaveSlotManager.Instance was not found.");
            return;
        }

        for (int i = 0; i < 3; i++)
        {
            if (slotButtons[i] == null || slotTexts[i] == null)
            {
                Debug.LogWarning($"SaveSlotMenuUI: Slot {i + 1} is missing a Button or TMP reference.");
                continue;
            }

            SaveData _saveData = SaveSlotManager.Instance.GetSlotInfo(i);

            // If it is an Empty slot
            if (_saveData == null)
            {
                if (deleteSlotButtons[i] != null)
                {
                    deleteSlotButtons[i].gameObject.SetActive(false);
                }

                slotTexts[i].text = $"Empty";
                slotButtons[i].interactable = _newSession;
                continue;
            }

            string _formattedTime = "Unknown";
            if (deleteSlotButtons[i] != null)
            {
                deleteSlotButtons[i].gameObject.SetActive(true);
            }

            // If the save slot has saved information
            if (DateTime.TryParse(_saveData.lastSaveTime, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime _saveTime))
            {
                _formattedTime = _saveTime.ToLocalTime().ToString("MMM d, yyyy");
            }

            slotTexts[i].text = $"Chapter: {_saveData.chapterName}\n" + $"Last Saved: {_formattedTime}";

            // Existing slots can always be overwritten in New Session mode
            slotButtons[i].interactable = true;
        }

        Debug.Log("SaveSlotMenuUI: Save slots refreshed.");
    }
}