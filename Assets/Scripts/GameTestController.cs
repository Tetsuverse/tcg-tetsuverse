using System.Collections.Generic;
using Tetsuverse.Gacha; // Repo 1 (White Label)
using Tetsuverse.Tcg.Combat; // Repo 2 (Jogo pessoal)
using Tetsuverse.Tcg.UI; // Sistema de interface do tabuleiro
using UnityEngine;

public class GameTestController : MonoBehaviour
{
    private static GachaEngineCore _gachaEngine;
    private TcgCombatManager _combatManager;
    private TcgCardDatabase _database;
    private TcgDeckManager _deckManager;

    [Header("Conexão com a Interface do Tabuleiro")]
    [SerializeField] private TcgBoardUI boardUI;

    // Lista oficial de cartas registradas na memória para o teste
    private List<TcgCardData> _catalogoGlobalCompleto;

    private void Awake()
    {
        if (_gachaEngine == null)
            _gachaEngine = new GachaEngineCore();

        _database = new TcgCardDatabase();
        _deckManager = new TcgDeckManager(_database, _gachaEngine.Inventory);
        _combatManager = new TcgCombatManager();

        InicializarBancoDeDadosLocal();
    }

    private void Start()
    {
        if (boardUI == null)
        {
            boardUI = FindFirstObjectByType<TcgBoardUI>();
            if (boardUI == null)
            {
                Debug.LogWarning("[Aviso] Nenhum script TcgBoardUI foi encontrado na cena. Arraste-o no Inspector!");
            }
        }

        Debug.Log("<color=cyan>[Sistema Tetsuverse] Motores Visual e Lógico integrados! Use o ContextMenu.</color>");
    }

    private void InicializarBancoDeDadosLocal()
    {
        // 1. Instancia e define as estruturas brutas dos cards oficiais
        _catalogoGlobalCompleto = new List<TcgCardData>
        {
            new TcgCardData { cardId = "av_slime", cardName = "Slime Veloz", cardType = CardType.Avatar, meritLevel = 1, baseAttack = 15, baseDefense = 5, baseVelocity = 40, blessing = Blessing.Wind, profession = Profession.Tricksters },
            new TcgCardData { cardId = "av_golem", cardName = "Golem Guardião", cardType = CardType.Avatar, meritLevel = 2, baseAttack = 10, baseDefense = 30, baseVelocity = 10, blessing = Blessing.Mineral, profession = Profession.Blacksmiths },
            new TcgCardData { cardId = "av_iara", cardName = "Iara Protetora", cardType = CardType.Avatar, meritLevel = 4, baseAttack = 35, baseDefense = 20, baseVelocity = 25, blessing = Blessing.Water, profession = Profession.Artists }
        };

        // 2. Transforma a lista de dados estruturados em uma string JSON limpa para injetar no motor da base de dados
        string jsonWrapper = "{\"cards\":" + Newtonsoft.Json.JsonConvert.SerializeObject(_catalogoGlobalCompleto) + "}";
        
        // Remove a casca do objeto para bater exatamente com a formatação exigida pelo wrapper do TcgCardDatabase
        int startIndex = jsonWrapper.IndexOf("[");
        int endIndex = jsonWrapper.LastIndexOf("]");
        string jsonFinal = jsonWrapper.Substring(startIndex, endIndex - startIndex + 1);

        _database.LoadCatalogFromJson(jsonFinal);
    }

    [ContextMenu("1. Validar Deck e Inicializar Tabuleiro 3D")]
    public void TestVisualMatchSetup()
    {
        if (boardUI == null)
        {
            Debug.LogError("[Erro] Você precisa arrastar o componente TcgBoardUI no Inspector deste script!");
            return;
        }

        Debug.Log("<color=orange>[Duelo] Montando um baralho válido de 40 cartas para o teste visual...</color>");

        List<TcgCardData> meuDeckValido = new List<TcgCardData>();
        
        // Loop seguro: Busca os clones diretamente indexados no banco de dados para evitar NullReference
        for (int i = 0; i < 20; i++)
        {
            TcgCardData slimeClone = _database.GetCardClone("av_slime");
            TcgCardData golemClone = _database.GetCardClone("av_golem");

            // Se o banco falhar por algum motivo, ele usa a instância de segurança da lista local
            meuDeckValido.Add(slimeClone ?? _catalogoGlobalCompleto[0]);
            meuDeckValido.Add(golemClone ?? _catalogoGlobalCompleto[1]);
        }

        Dictionary<string, CardRestriction> metaRestrictions = new Dictionary<string, CardRestriction>();

        // Conecta o tabuleiro visual (Front-end) aos dados lógicos (Backend) do CombatManager
        boardUI.SetupBoard(_combatManager.PlayerField, new TcgPlayerField());

        // Inicializa o duelo real
        _combatManager.StartDuel(meuDeckValido);

        Debug.Log("<color=green>[Duelo] Inicializado com sucesso! Pronto para simular as invocações nos slots 3D.</color>");
    }

    [ContextMenu("2. Simular Invocação Visual (Slot 0 e Slot 1)")]
    public void SimulateVisualSummons()
    {
        if (_combatManager == null) return;

        Debug.Log("<color=orange>[Mesa] Invocando um Slime no Slot 0 (Esquerda) e um Golem no Slot 1 (Meio)...</color>");

        TcgCardData slime = _database.GetCardClone("av_slime") ?? _catalogoGlobalCompleto[0];
        TcgCardData golem = _database.GetCardClone("av_golem") ?? _catalogoGlobalCompleto[1];

        // Executa a invocação lógica que disparará a renderização física na tela 3D
        _combatManager.PlayerField.SummonAvatar(0, slime);
        _combatManager.PlayerField.SummonAvatar(1, golem);
    }
}
