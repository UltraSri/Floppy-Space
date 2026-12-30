using UnityEngine;

public class ShipManager : MonoBehaviour
{
    public static ShipManager Instance;

    [System.Serializable]
    public class Ship
    {
        public string shipName;
        public Sprite shipSprite;
        public int price;
        [TextArea(2, 4)]
        public string shipDescription;
        
        [Header("Collider Settings")]
        public Vector2 colliderOffset;
        public Vector2 colliderSize = new Vector2(1f, 1f);

        [Header("Damage Sprites")]
        public Sprite firstDentSprite;
        public Sprite secondDentSprite;
    }

    public Ship[] ships;

    public int SelectedShip { get; private set; }

    private bool[] unlockedShips;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        unlockedShips = new bool[ships.Length];

        for(int i = 0; i < ships.Length; i++)
        {
            unlockedShips[i] = PlayerPrefs.GetInt("ShipUnlocked_" + i, i == 0 ? 1 : 0) == 1;
        }

        SelectedShip = PlayerPrefs.GetInt("SelectedShip", 0);
    }

    public bool IsUnlocked(int index)
    {
        return unlockedShips[index];
    }

    public bool PurchaseShip(int index)
    {
        if(unlockedShips[index])
        return false;

        if(StarCreditManager.Instance == null)
        return false;
        
        if(StarCreditManager.Instance.StarCredits < ships[index].price)
        return false;

        StarCreditManager.Instance.SpendStarCredits(ships[index].price);

        unlockedShips[index] = true;

        PlayerPrefs.SetInt("ShipUnlocked_" + index, 1);
        PlayerPrefs.Save();

        return true;
    }

    public void SelectShip(int index)
    {
        if(!unlockedShips[index])
        return;

        SelectedShip = index;

        PlayerPrefs.SetInt("SelectedShip", index);
        PlayerPrefs.Save();
    }
}
