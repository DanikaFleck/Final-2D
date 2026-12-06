using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TMP_Text _commonPointsDisplay;
    [SerializeField] private TMP_Text _uncommonPointsDisplay;
    [SerializeField] private TMP_Text _rarePointsDisplay;
    [SerializeField] private TMP_Text _finalPoints;
    private string _itemString = "Final score: ";
    private HUD _hud;

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);
        finalPoints = commonPoints + (uncommonPoints * 2) + (rarePoints * 3);
        _commonPointsDisplay.text = ("Common: " + commonPoints);
        _uncommonPointsDisplay.text = ("Uncommon: " + uncommonPoints);
        _rarePointsDisplay.text = ("Rare: " + rarePoints);
        _finalPoints.text = (_itemString + finalPoints);
        // Update the points text with the final scores
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
