using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Displays a confirmation screen and text depending on what the player pressed
/// </summary>
public class ConfirmationPage : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    [Header("Confirmation Text")]
    [SerializeField] private TMP_Text confirmationMessage;
    [SerializeField] private TMP_Text questionMessage;

    [Header("Confirmation Buttons")]
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private UnityAction confirmAction;

    private void Awake()
    {
        yesButton.onClick.AddListener(Confirm);
        noButton.onClick.AddListener(Cancel);
    }

    /// <summary>
    /// Displays the confirmation page with a custom message and action
    /// </summary>
    public void ShowConfirmation(string _message, UnityAction _action)
    {
        IsOpen = true;
        confirmationMessage.text = _message;
        questionMessage.text = "Are you sure?";
        confirmAction = _action;

        gameObject.SetActive(true);
    }

    /// <summary>
    /// When the player presses the Yes button, confirm the action
    /// </summary>
    private void Confirm()
    {
        IsOpen = false;
        UnityAction _action = confirmAction;
        confirmAction = null;
        gameObject.SetActive(false);

        _action?.Invoke();
    }

    /// <summary>
    /// When the player presses the No button, cancle the action and close the ConfirmationPage
    /// </summary>
    private void Cancel()
    {
        IsOpen = false;
        confirmAction = null;
        gameObject.SetActive(false);
    }
}