using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;

using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private GameObject _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.

    private float timeLeft;
    [SerializeField] private TMP_Text _timerDisplay;
    private int commonPoints, uncommonPoints, rarePoints;

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
     public void SetRequiredItems (List<GameObject> items)
    {
        foreach(GameObject item in items)
        {
            GameObject checklistItem = Instantiate(_checklistItemPrefab);
            checklistItem.transform.SetParent(_checklistParent.transform);
            ChecklistItemUI checkList = checklistItem.GetComponent<ChecklistItemUI>();
            checkList.SetItem(item);
            _checklistItems.Add(checkList);
        }
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        Debug.Log("step 4: kickedItem called");
        foreach(ChecklistItemUI checklist in _checklistItems)
        {
            
            if (item.CompareTag(checklist._requiredItem.tag))
            {
                Debug.Log(item.tag + " actual item in scene tag");
                Debug.Log(checklist._requiredItem.tag + " required item");
                Debug.Log("calling foundItem");
                checklist.FoundItem();
                break;
            }
        }
    }
//     public void KickedItem(GameObject item)
// {
//     Debug.Log("step 4: kickedItem called");
//     foreach(ChecklistItemUI checklist in _checklistItems)
//     {
//         Debug.Log($"Checking Kicked Object: [{item.name}] (Tag: {item.tag}) against Required Item: [{checklist._requiredItem.name}] (Tag: {checklist._requiredItem.tag})");

//         if (item.CompareTag(checklist._requiredItem.tag))
//         {
//             Debug.Log("Tags matched! Calling foundItem");
//             checklist.FoundItem();
//             break;
//         }
//     }
// }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        this.timeLeft = timeLeft;
        
        _timerDisplay.text = this.timeLeft.ToString();

    }
}