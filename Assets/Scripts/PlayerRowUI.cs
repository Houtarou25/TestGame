using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerRowUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private Button upButton;
    [SerializeField] private Button downButton;

    private int myIndex;
    private BattingOrderManager manager;

    // Initializes the row data and connects the buttons to the manager
    public void Setup(int index, BattingOrderManager listManager)
    {
        myIndex = index;
        manager = listManager;

        // Set the Rank Number (index 0 becomes "1")
        rankText.text = (index + 1).ToString();

        // Reset and add listeners
        upButton.onClick.RemoveAllListeners();
        downButton.onClick.RemoveAllListeners();

        upButton.onClick.AddListener(() => manager.MovePlayer(myIndex, -1));
        downButton.onClick.AddListener(() => manager.MovePlayer(myIndex, 1));
    }

    // Disables the Up/Down buttons if the player is at the top or bottom of the list
    public void UpdateButtons(int index, int totalCount)
    {
        upButton.interactable = (index > 0);
        downButton.interactable = (index < totalCount - 1);
    }

    // Updates the player card visual with the provided sprite asset
    public void SetImage(Sprite spriteAsset)
    {
        if (cardImage != null && spriteAsset != null)
        {
            cardImage.sprite = spriteAsset;
            cardImage.color = Color.white;
        }
    }
}