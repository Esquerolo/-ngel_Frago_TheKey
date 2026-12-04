using UnityEngine;

public class Game_Manager : MonoBehaviour
{
    [SerializeField] private Transform collectableCount;
    public int coinsToCollect;
    public int CoinsCollected;

    public Dialogue_SO allCoinsDialogue;
    public NPC_Controller coinsNPC;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        UpdateCollectableUI();
    }

    public void CollectCoin()
    {
        CoinsCollected++;
        UpdateCollectableUI();
    }

    private void UpdateCollectableUI()
    {
        if (collectableCount == null)
            return;

        for (int i = 0; i < collectableCount.childCount; i++)
        {
            var image = collectableCount.GetChild(i)
                .GetComponent<UnityEngine.UI.Image>();

            Color color = image.color;
            color.a = i < CoinsCollected ? 1f : 0.2f;
            image.color = color;
        }
    }
}
