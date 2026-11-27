using UnityEngine;

/// <summary>
/// Placed on a button to swap different objects
/// ONLY PLACE ON BUTTONS
/// </summary>
public class ObjectSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject objectToBeFalse;
    [SerializeField] private GameObject objectToBeTrue;

    /// <summary>
    /// Swap out the object to make one visible and the other not
    /// Like making the options appear and the selection menu disappear
    /// </summary>
    public void Swap()
    {
        objectToBeFalse.SetActive(false);
        objectToBeTrue.SetActive(true);
    }
}
