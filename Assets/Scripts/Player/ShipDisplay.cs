using System.Collections.Generic;
using UnityEngine;

public class ShipDisplay : MonoBehaviour
{
    [SerializeField] private SpriteRenderer shipRenderer;
    [SerializeField] private SpriteRenderer firstDentRenderer;
    [SerializeField] private SpriteRenderer secondDentRenderer;
    [SerializeField] private PolygonCollider2D shipCollider;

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
        ShipManager.Ship ship = ShipManager.Instance.ships[selectedShip];

        shipRenderer.sprite = ship.shipSprite;
        firstDentRenderer.sprite = ship.firstDentSprite;
        secondDentRenderer.sprite = ship.secondDentSprite;
        Debug.Log("Ship: " + ship.shipName + " | Second dent: " + (secondDentRenderer.sprite != null ? secondDentRenderer.sprite.name : "Missing"));

        shipCollider.pathCount = shipRenderer.sprite.GetPhysicsShapeCount();

        for(int i = 0; i < shipCollider.pathCount; i++)
        {
            List<Vector2> points = new List<Vector2>();
            shipRenderer.sprite.GetPhysicsShape(i, points);
            shipCollider.SetPath(i, points);
        }
    }

    private void ResizePolygonCollider(Vector2 size)
    {
        Vector2[][] paths = new Vector2[shipCollider.pathCount][];
        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;

        for (int i = 0; i < paths.Length; i++)
        {
            paths[i] = shipCollider.GetPath(i);
            foreach (Vector2 point in paths[i])
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
        }

        Vector2 currentSize = max - min;
        if (paths.Length == 0 || currentSize.x == 0f || currentSize.y == 0f)
            return;

        Vector2 center = (min + max) * 0.5f;
        Vector2 scale = new Vector2(size.x / currentSize.x, size.y / currentSize.y);
        for (int i = 0; i < paths.Length; i++)
        {
            for (int j = 0; j < paths[i].Length; j++)
                paths[i][j] = Vector2.Scale(paths[i][j] - center, scale) + center;

            shipCollider.SetPath(i, paths[i]);
        }
    }
}
