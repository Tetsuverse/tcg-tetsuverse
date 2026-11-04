using System.Collections.Generic;
using Tetsuverse.Gacha; // Motor White Label (Repo 1)
using Tetsuverse.Tcg.Combat; // Lógica do seu Jogo (Repo 2)
using UnityEngine;

public class GameTestController : MonoBehaviour
{
    private const string GoldCurrencyId = "Gold";
    private const string GemsCurrencyId = "Gems";

    // 1. Instância Global da Engine White Label (Dados/Gacha/Economia)
    private static GachaEngineCore _gachaEngine;

    // 2. Instância do Gerenciador de Combate do seu TCG pessoal
    private TcgCombatManager _combatManager;

    private void Awake()
    {
        if (_gachaEngine == null)
            _gachaEngine = new GachaEngineCore();

        // Inicializa o maestro do combate do TCG
        _combatManager = new TcgCombatManager();
    }

    private void Start()
    {
        // Inscreve os logs do console para monitorar a carteira e o inventário
        _gachaEngine.Wallet.OnCurrencyChanged += (id, bal) => Debug.Log($"[WhiteLabel - Carteira] {id} atualizado para {bal}");
        _gachaEngine.Inventory.OnInventoryChanged += () => Debug.Log("[WhiteLabel - Inventário] Coleção global de itens mudou.");

        // Dá saldo inicial para o teste
        _gachaEngine.Wallet.AddCurrency(GoldCurrencyId, 1000);
        _gachaEngine.Wallet.AddCurrency(GemsCurrencyId, 2000);

        Debug.Log("<color=cyan>[Sistema] Motores prontos! Use os comandos do Inspector (clique nos 3 pontinhos do componente) para testar o ecossistema.</color>");
    }

    [ContextMenu("1. Gerar e Validar Deck para o Duelo")]
    public void TestDeckBuildingAndStart()
    {
        Debug.Log("<color=orange>[TCG] Iniciando processo de montagem de Deck baseado na coleção...</color>");

        // Vamos criar uma lista de 40 cartas para simular um deck válido (Regra Oficial: 40 a 60 cartas)
        List<TcgCardData> meuDeckDeTeste = new List<TcgCardData>();

        // Adiciona 20 cartas de Energia (Regra de Ouro: Energias podem ser ilimitadas no deck)
        for (int i = 0; i < 10; i++)
        {
            var energia = new TcgCardData { cardId = "energy_fire", cardName = "Energia de Fogo", cardType = CardType.Energy };
            meuDeckDeTeste.Add(energia);
        }

        for (int i = 0; i < 10; i++)
        {
            var energia = new TcgCardData { cardId = "energy_water", cardName = "Energia de Água", cardType = CardType.Energy };
            meuDeckDeTeste.Add(energia);
        }

        for (int i = 0; i < 10; i++)
        {
            var energia = new TcgCardData { cardId = "energy_earth", cardName = "Energia de Terra", cardType = CardType.Energy };
            meuDeckDeTeste.Add(energia);
        }

        // Adiciona 15 Avatares comuns (Slimes)
        for (int i = 0; i < 3; i++)
        {
            var slime = new TcgCardData { cardId = "card_slime", cardName = "Slime Guerreiro", cardType = CardType.Avatar, baseAttack = 10, baseDefense = 10 };
            meuDeckDeTeste.Add(slime);
        }

        for (int i = 0; i < 3; i++)
        {
            var dragon = new TcgCardData { cardId = "card_dragon", cardName = "Dragão", cardType = CardType.Avatar, baseAttack = 10, baseDefense = 10 };
            meuDeckDeTeste.Add(dragon);
        }

        for (int i = 0; i < 3; i++)
        {
            var chimera = new TcgCardData { cardId = "card_chimera", cardName = "Chimera", cardType = CardType.Avatar, baseAttack = 10, baseDefense = 10 };
            meuDeckDeTeste.Add(chimera);
        }

        // Adiciona 5 Guardiões raros (Cavaleiros)
        for (int i = 0; i < 3; i++)
        {
            var cavaleiro = new TcgCardData { cardId = "card_knight", cardName = "Cavaleiro de Prata", cardType = CardType.Guardian, baseAttack = 30, baseDefense = 40 };
            meuDeckDeTeste.Add(cavaleiro);
        }

        // Cria a lista de restrições vazia por enquanto (sem banidas no teste rápido)
        Dictionary<string, CardRestriction> restricoesMeta = new Dictionary<string, CardRestriction>();

        // Instancia o validador de baralhos que programamos
        TcgDeckBuilder validador = new TcgDeckBuilder();
        
        if (validador.ValidateDeck(meuDeckDeTeste, restricoesMeta, out List<string> erros))
        {
            Debug.Log("<color=green>[DeckBuilder] BARALHO VÁLIDO! Iniciando o duelo e gerando mão inicial...</color>");
            
            // Dá o pontapé inicial no duelo! O manager vai embaralhar e dar 5 cartas aleatórias
            _combatManager.StartDuel(meuDeckDeTeste);

            // Printa as 5 cartas que vieram na sua mão para provar o aleatório
            Debug.Log($"<b>[Mão Inicial] Você começou com {_combatManager.PlayerHand.Count} cartas na mão:</b>");
            foreach (var card in _combatManager.PlayerHand.Cards)
            {
                Debug.Log($"- Card Sacado: {card.cardName} ({card.cardType})");
            }
        }
        else
        {
            Debug.LogError("[DeckBuilder] Erro de validação do baralho!");
            foreach (var erro in erros) Debug.LogError($"- {erro}");
        }
    }

    [ContextMenu("2. Avançar Fase do Turno")]
    public void TestAdvancePhase()
    {
        if (_combatManager == null || _combatManager.IsGameOver)
        {
            Debug.LogWarning("[Combate] O jogo não foi iniciado ou já terminou!");
            return;
        }

        // Avança deterministicamente para a próxima das 5 fases oficiais
        _combatManager.TurnSystem.AdvancePhase();
    }

    [ContextMenu("3. Simular Ganho de Pontos de Mérito (+5)")]
    public void TestAddMeritPoints()
    {
        if (_combatManager == null || _combatManager.IsGameOver) return;

        Debug.Log("[Combate] Você derrotou um Avatar inimigo de Alto Nível! Atribuindo +5 Pontos de Mérito...");
        
        // Adiciona 5 pontos ao jogador. Se chegar a 20, a vitória é declarada na hora!
        _combatManager.RewardMeritPoints(5, isForPlayer: true);
    }
}
