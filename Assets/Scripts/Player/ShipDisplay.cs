using UnityEngine;

public class ShipDisplay : MonoBehaviour
{
    [SerializeField] private SpriteRenderer shipRenderer;

    private void Start()
    {
        UpdateShip();
    }

    private void UpdateShip()
    {
        if(ShipManager.Instance == null)
        {
            Debug.LogError("ShipManager not found!");
            return;
        }

        int selectedShip = ShipManager.Instance.SelectedShip;

        if(selectedShip < 0 || selectedShip >= ShipManager.Instance.ships.Length)
        {
            Debug.LogError("Invalid selected ship!");
            return;
        }

        shipRenderer.sprite = ShipManager.Instance.ships[selectedShip].shipSprite;
    }
}
