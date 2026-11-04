using System.Collections.Generic;
using Tetsuverse.Gacha;
using UnityEngine;

public class GameTestController : MonoBehaviour
{
    private const string GoldCurrencyId = "Gold";
    private const string GemsCurrencyId = "Gems";

    private static GachaEngineCore _engine;
    
    // String temporária na memória para simular o que seria enviado para a nuvem
    private string _savedJsonString = string.Empty;

    private void Awake()
    {
        if (_engine == null)
            _engine = new GachaEngineCore();
    }

    private void Start()
    {
        _engine.Inventory.OnInventoryChanged += HandleInventoryChanged;
        _engine.Wallet.OnCurrencyChanged += HandleCurrencyChanged;

        // Inicializa com um saldo padrão para testes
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
            Debug.LogWarning("[Gacha] Falha no sorteio: Saldo insuficiente de gemas!");
            return;
        }

        Debug.Log($"[Gacha] Sorteado com sucesso: {pulled.name} ({pulled.rarity})!");
    }

    [ContextMenu("Save Game State")]
    public void SaveGameState()
    {
        // Lista das moedas que o nosso jogo usa e que o motor precisa varrer para salvar
        List<string> knownCurrencies = new List<string> { GoldCurrencyId, GemsCurrencyId };

        // O motor gera o texto JSON contendo o inventário e a carteira atual
        _savedJsonString = SaveSystem.CreateSaveJson(_engine, knownCurrencies);

        Debug.Log($"<color=green>[SaveSystem] Jogo Salvo com Sucesso!</color>\nJSON Gerado:\n{_savedJsonString}");
    }

    [ContextMenu("Load Game State")]
    public void LoadGameState()
    {
        if (string.IsNullOrEmpty(_savedJsonString))
        {
            Debug.LogError("[SaveSystem] Nenhum dado salvo encontrado em memória para carregar!");
            return;
        }

        Debug.Log("<color=orange>[SaveSystem] Carregando dados e limpando memória atual...</color>");

        // O motor lê o JSON, limpa o estado antigo e reconstrói tudo exatamente como estava
        SaveSystem.LoadFromSaveJson(_engine, _savedJsonString);

        Debug.Log("<color=green>[SaveSystem] Estado do jogo restaurado com sucesso através do JSON!</color>");
        
        // Vamos listar o saldo atualizado para provar que funcionou
        Debug.Log($"[Status Atual] Ouro: {_engine.Wallet.GetBalance(GoldCurrencyId)} | Gemas: {_engine.Wallet.GetBalance(GemsCurrencyId)}");
    }

    private void HandleInventoryChanged()
    {
        Debug.Log("[Notificação] O Inventário Global mudou!");
    }

    private void HandleCurrencyChanged(string currencyId, int balance)
    {
        Debug.Log($"[Notificação] A Carteira mudou: {currencyId} agora é {balance}.");
    }
}
