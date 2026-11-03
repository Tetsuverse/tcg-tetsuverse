using System.Collections.Generic;
using Tetsuverse.Gacha;
using UnityEngine;

public class GameTestController : MonoBehaviour
{
    private const string GoldCurrencyId = "Gold";
    private const string GemsCurrencyId = "Gems";

    private static GachaEngineCore _engine;

    private void Awake()
    {
        if (_engine == null)
            _engine = new GachaEngineCore();
    }

    private void Start()
    {
        _engine.Inventory.OnInventoryChanged += HandleInventoryChanged;
        _engine.Wallet.OnCurrencyChanged += HandleCurrencyChanged;

        _engine.Wallet.AddCurrency(GoldCurrencyId, 500);
        _engine.Wallet.AddCurrency(GemsCurrencyId, 100);
    }

    private void OnDestroy()
    {
        if (_engine == null)
            return;

        _engine.Inventory.OnInventoryChanged -= HandleInventoryChanged;
        _engine.Wallet.OnCurrencyChanged -= HandleCurrencyChanged;
    }

    [ContextMenu("Test Gacha Pull")]
    public void TestGachaPull()
    {
        var banner = new GachaBanner(
            "test_banner",
            GemsCurrencyId,
            50,
            new List<GachaDropOption>
            {
                new GachaDropOption("card_slime", "Slime", Rarity.Common, ItemType.Card, 70),
                new GachaDropOption("card_knight", "Knight", Rarity.Rare, ItemType.Card, 25),
                new GachaDropOption("card_dragon", "Dragon", Rarity.Legendary, ItemType.Card, 5)
            });

        InventoryItem pulled = _engine.Gacha.ExecutePull(banner);

        if (pulled == null)
        {
            Debug.Log("Gacha pull failed: not enough gems.");
            return;
        }

        Debug.Log($"Pulled {pulled.name} ({pulled.rarity}).");
    }

    private void HandleInventoryChanged()
    {
        Debug.Log("Inventory changed.");
    }

    private void HandleCurrencyChanged(string currencyId, int balance)
    {
        Debug.Log($"Currency changed: {currencyId} = {balance}.");
    }
}
