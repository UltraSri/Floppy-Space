using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShipShop : MonoBehaviour
{
    [Header("Ship Display")]
    [SerializeField] private Image shipPreview;
    [SerializeField] private TMP_Text shipNameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text creditText;
    [SerializeField] private TMP_Text shipDescriptionText;

    [Header("Buttons")]
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText;

    private int currentShipIndex;

    private void Start()
    {
        currentShipIndex = 0;
        UpdateDisplay();
    }

    public void NextShip()
    {
        currentShipIndex++;

        if (currentShipIndex >= ShipManager.Instance.ships.Length)
            currentShipIndex = 0;

        UpdateDisplay();
    }

    public void PreviousShip()
    {
        currentShipIndex--;

        if (currentShipIndex < 0)
            currentShipIndex = ShipManager.Instance.ships.Length - 1;

        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        ShipManager manager = ShipManager.Instance;

        ShipManager.Ship ship = manager.ships[currentShipIndex];

        shipPreview.sprite = ship.shipSprite;
        shipNameText.text = ship.shipName;
        priceText.text = ship.price + " Credits";
        shipDescriptionText.text = ship.shipDescription;

        if(creditText != null && StarCreditManager.Instance != null)
        {
            creditText.text = StarCreditManager.Instance.StarCredits + " Credits";
        }
        else
        {
            Debug.LogError("Credit Text or StarCreditManager is missing!");
        }

        if (!manager.IsUnlocked(currentShipIndex))
        {
            actionButtonText.text = "UNLOCK";
        }
        else if (manager.SelectedShip == currentShipIndex)
        {
            actionButtonText.text = "SELECTED";
        }
        else if (actionButtonText != null)
        {
            actionButtonText.text = "SELECT";
        }

        if (actionButton != null)
        {
            actionButton.interactable =
                !manager.IsUnlocked(currentShipIndex) ||
                manager.SelectedShip != currentShipIndex;
        }
    }

    public void ActionButtonPressed()
    {
        ShipManager manager = ShipManager.Instance;

        if (!manager.IsUnlocked(currentShipIndex))
        {
            if (!manager.PurchaseShip(currentShipIndex))
            {
                Debug.Log("Not enough Star Credits!");
                return;
            }
        }

        manager.SelectShip(currentShipIndex);

        UpdateDisplay();
    }
}
