using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattingOrderManager : MonoBehaviour
{
    [Header("Hierarchy References")]
    [SerializeField] private Transform listContentParent;
    [SerializeField] private GameObject playerRowPrefab;

    [Header("UI Buttons")]
    [SerializeField] private Button autoPopulateButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button continueButton;

    [Header("Assets")]
    [SerializeField] private List<Sprite> playerAssets; // List of player card images

    // We store indices (IDs) pointing to the assets list, not the strings themselves
    private List<int> currentOrder = new List<int>();
    private List<int> savedOrder = new List<int>();
    private const string SAVE_KEY = "BattingOrderIndices";

    void Start()
    {
        // Wire up buttons if they exist
        if (autoPopulateButton) autoPopulateButton.onClick.AddListener(AutoPopulate);
        if (backButton) backButton.onClick.AddListener(DiscardAndBack);
        if (continueButton) continueButton.onClick.AddListener(SaveAndContinue);

        LoadData();
        RefreshUI();
    }

    // Swaps two players in the list based on direction (-1 is Up, +1 is Down)
    public void MovePlayer(int currentIndex, int direction)
    {
        int newIndex = currentIndex + direction;

        // Validation: Ensure we don't move out of list bounds
        if (newIndex < 0 || newIndex >= currentOrder.Count) return;

        // Swap logic
        int temp = currentOrder[currentIndex];
        currentOrder[currentIndex] = currentOrder[newIndex];
        currentOrder[newIndex] = temp;

        RefreshUI();
    }

    // Saves the current order to PlayerPrefs
    public void SaveAndContinue()
    {
        // Serialize list to comma-separated string (e.g., "0,1,2,3")
        string data = string.Join(",", currentOrder);
        PlayerPrefs.SetString(SAVE_KEY, data);
        PlayerPrefs.Save();

        // Use for debugging only
        Debug.Log("Saved Order: " + data); 
    }

    // Reverts changes to the state when the scene started
    public void DiscardAndBack()
    {
        currentOrder = new List<int>(savedOrder);
        RefreshUI();
    }

    // Fills the list with default data (cycling through available assets)
    public void AutoPopulate()
    {
        currentOrder.Clear();
        for (int i = 0; i < 11; i++)
        {
            if (playerAssets.Count > 0)
            {
                currentOrder.Add(i % playerAssets.Count);
            }
        }
        RefreshUI();
    }

    // Loads saved data from PlayerPrefs or creates defaults
    private void LoadData()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string data = PlayerPrefs.GetString(SAVE_KEY);
            string[] splitData = data.Split(',');

            currentOrder.Clear();
            foreach (string s in splitData)
            {
                if (int.TryParse(s, out int id)) currentOrder.Add(id);
            }
        }
        else
        {
            AutoPopulate();
        }

        // Cache the initial order for the "Back" button functionality
        savedOrder = new List<int>(currentOrder);
    }

    // Rebuilds the UI list from scratch
    private void RefreshUI()
    {
        // Clear existing items
        foreach (Transform child in listContentParent) Destroy(child.gameObject);

        // Create new items
        for (int i = 0; i < currentOrder.Count; i++)
        {
            GameObject rowObj = Instantiate(playerRowPrefab, listContentParent);
            PlayerRowUI rowScript = rowObj.GetComponent<PlayerRowUI>();

            // Setup Logic
            rowScript.Setup(i, this);
            rowScript.UpdateButtons(i, currentOrder.Count);

            // Setup Visuals
            int assetID = currentOrder[i];
            if (assetID < playerAssets.Count)
            {
                rowScript.SetImage(playerAssets[assetID]);
            }
        }
    }
}