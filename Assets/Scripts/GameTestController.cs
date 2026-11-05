using System.Collections.Generic;
using Tetsuverse.Gacha; // Repo 1 (White Label)
using Tetsuverse.Tcg.Combat; // Repo 2 (Jogo pessoal)
using UnityEngine;

public class GameTestController : MonoBehaviour
{
    private static GachaEngineCore _gachaEngine;
    private TcgCardDatabase _database;
    private TcgDeckManager _deckManager;
    private TcgGachaDupeSystem _dupeSystem;

    // Lista auxiliar para simular o catálogo completo do jogo carregado na memória
    private List<TcgCardData> _catalogoGlobalCompleto;

    private void Awake()
    {
        if (_gachaEngine == null)
            _gachaEngine = new GachaEngineCore();

        _database = new TcgCardDatabase();
        _deckManager = new TcgDeckManager(_database, _gachaEngine.Inventory);
        _dupeSystem = new TcgGachaDupeSystem(_gachaEngine.Inventory, _gachaEngine.Wallet);

        CriarCatalogoDeTeste();
    }

    private void Start()
    {
        Debug.Log("<color=cyan>[Sistema Tetsuverse] Menus e Economia prontos para teste! Use o ContextMenu.</color>");
    }

    private void CriarCatalogoDeTeste()
    {
        // Corrigido: Agora popula o catálogo usando estritamente o meritLevel alinhado com o motor
        _catalogoGlobalCompleto = new List<TcgCardData>
        {
            new TcgCardData { cardId = "av_slime", cardName = "Slime Veloz", cardType = CardType.Avatar, meritLevel = 1, blessing = Blessing.Wind, profession = Profession.Tricksters },
            new TcgCardData { cardId = "av_golem", cardName = "Golem Guardião", cardType = CardType.Avatar, meritLevel = 2, blessing = Blessing.Mineral, profession = Profession.Blacksmiths },
            new TcgCardData { cardId = "av_iara", cardName = "Iara Protetora", cardType = CardType.Avatar, meritLevel = 4, blessing = Blessing.Water, profession = Profession.Artists },
            new TcgCardData { cardId = "spell_fire", cardName = "Bola de Fogo", cardType = CardType.Auxiliary, meritLevel = 1 }
        };
    }

    [ContextMenu("1. Simular Gacha (Ganhar 4 Cartas Iguais)")]
    public void TestGachaDupeSystem()
    {
        Debug.Log("<color=orange>[Gacha] Abrindo pacotes e testando a regra de 4ª Cópia Repetida...</color>");

        if (_catalogoGlobalCompleto == null || _catalogoGlobalCompleto.Count == 0) return;

        TcgCardData cardSorteado = _catalogoGlobalCompleto[0]; // Pega o "Slime Veloz" (Comum)

        // Vamos simular o sorteio dele 4 vezes seguidas no Gacha
        for (int i = 1; i <= 4; i++)
        {
            Debug.Log($"\n[Gacha] Puxada #{i} realizada!");
            _dupeSystem.ProcessGachaDropWithDupeRule(cardSorteado, out string feedback);
            Debug.Log(feedback);
        }

        // Mostra o saldo atual das moedas sazonais de descarte
        int saldoDustComum = _gachaEngine.Wallet.GetBalance(TcgGachaDupeSystem.CommonDustId);
        Debug.Log($"<b>[Loja Sazonal] Seu saldo atual de Moeda Especial (Dust_Common): {saldoDustComum}</b>");
    }

    [ContextMenu("2. Testar Filtro de Busca (Mão/Deck)")]
    public void TestMenuFilters()
    {
        Debug.Log("<color=orange>[Menu] Testando motor de busca e filtros do Deckbuilding...</color>");

        // Cenário 1: Pesquisa digitando apenas 1 caractere (Deve ignorar o filtro de nome)
        Debug.Log("[Filtro] Tentando buscar com o termo 'S' (menos de 2 caracteres)...");
        var resultadoCurto = _deckManager.FilterCatalog(_catalogoGlobalCompleto, "S", null, null, null, null, null, false);
        Debug.Log($"[Resultado] Retornou {resultadoCurto.Count} cartas (Filtro de nome ignorado por segurança).");

        // Cenário 2: Pesquisa avançada digitando um nome válido e filtrando por tipo Avatar
        Debug.Log("[Filtro] Buscando por 'Golem' + Tipo 'Avatar'...");
        var resultadoAvancado = _deckManager.FilterCatalog(_catalogoGlobalCompleto, "Golem", null, CardType.Avatar, null, null, null, false);

        foreach (var card in resultadoAvancado)
        {
            // Corrigido para ler (Rarity)card.meritLevel dinamicamente no log visual
            Debug.Log($"<color=green>[Encontrado] {card.cardName} | Tipo: {card.cardType} | Raridade: {(Rarity)card.meritLevel}</color>");
        }
    }

    [ContextMenu("3. Tentar Salvar Deck de Desejos (Sem Possuir as Cartas)")]
    public void TestWishlistDeckSave()
    {
        Debug.Log("<color=orange>[Deckbuilding] Tentando salvar um baralho com cartas não coletadas...</color>");

        if (_catalogoGlobalCompleto == null || _catalogoGlobalCompleto.Count < 3) return;

        // Monta um deck rápido com a lendária "Iara Protetora" que o jogador não possui no inventário
        List<TcgCardData> deckDesejado = new List<TcgCardData>();
        for (int i = 0; i < 40; i++)
        {
            deckDesejado.Add(_catalogoGlobalCompleto[2]); // Adiciona 40 cópias da Iara
        }

        Dictionary<string, CardRestriction> metaRestrictions = new Dictionary<string, CardRestriction>();

        // Tenta salvar o baralho
        bool sucessoAbsoluto = _deckManager.SaveDeck("Meu Deck Lendário dos Sonhos", deckDesejado, metaRestrictions, out string mensagemAviso);

        if (!sucessoAbsoluto)
        {
            // O sistema barrou o uso em batalha, mas salvou na lista de desejos emitindo o aviso
            Debug.LogWarning(mensagemAviso);
            Debug.Log("<color=green>[Interface] UI exibiu Pop-up: 'Deck salvo na lista de desejos com restrições de uso!'</color>");
        }
    }
}
