using System.Collections.Generic;
using Tetsuverse.Gacha; // Repo 1
using Tetsuverse.Tcg.Combat; // Repo 2
using UnityEngine;

public class GameTestController : MonoBehaviour
{
    private static GachaEngineCore _gachaEngine;
    private TcgCombatManager _combatManager;
    private TcgGraveyard _graveyard;
    private TcgActionResolver _actionResolver;
    private TcgBattleResolver _battleResolver;

    private void Awake()
    {
        if (_gachaEngine == null)
            _gachaEngine = new GachaEngineCore();

        // Inicializa o ecossistema completo do TCG
        _combatManager = new TcgCombatManager();
        _graveyard = new TcgGraveyard();
        _actionResolver = new TcgActionResolver(_combatManager, _graveyard);
        _battleResolver = new TcgBattleResolver(_combatManager);
    }

    private void Start()
    {
        Debug.Log("<color=cyan>[Sistema Tetsuverse] Inicializado! Use os comandos do ContextMenu para rodar o duelo.</color>");
    }

    [ContextMenu("1. Configurar Cenário de Batalha (Seu Exemplo)")]
    public void SetupScenario()
    {
        Debug.Log("<color=orange>[Setup] Montando o cenário tático de testes...</color>");

        // Criando os 3 Avatares do seu exemplo com as setas direcionais específicas
        TcgCardData avatarEsquerda = new TcgCardData
        {
            cardId = "av_left",
            cardName = "Guerreiro do Vento",
            cardType = CardType.Avatar,
            baseAttack = 15,
            baseDefense = 10,
            arrows = ArrowDirection.Left // Aponta para a Esquerda
        };

        TcgCardData avatarMeio = new TcgCardData
        {
            cardId = "av_both",
            cardName = "Mestre Espadachim",
            cardType = CardType.Avatar,
            baseAttack = 20,
            baseDefense = 15,
            arrows = ArrowDirection.Both // Aponta para Ambos
        };

        TcgCardData avatarDireita = new TcgCardData
        {
            cardId = "av_right",
            cardName = "Assassino das Sombras",
            cardType = CardType.Avatar,
            baseAttack = 25,
            baseDefense = 10,
            arrows = ArrowDirection.Left // Aponta para a Esquerda
        };

        // Invoca os Avatares nos 3 slots do jogador local
        _combatManager.PlayerField.SummonAvatar(0, avatarEsquerda);
        _combatManager.PlayerField.SummonAvatar(1, avatarMeio);
        _combatManager.PlayerField.SummonAvatar(2, avatarDireita);

        // Configurando um campo inimigo defensivo para o teste de colisão
        // Slot 1 do oponente terá uma muralha de alta defesa
        TcgCardData defensorInimigo = new TcgCardData
        {
            cardId = "opp_golem",
            cardName = "Golem de Pedra (Inimigo)",
            cardType = CardType.Avatar,
            baseAttack = 10,
            baseDefense = 30 // DEF alta: 30
        };

        // Vamos criar um campo inimigo temporário para o resolver rodar
        _combatManager.TurnSystem.InitializeGame(playerStarts: true);

        // Força a transição para a Battle Phase para liberar os ataques no teste
        _combatManager.TurnSystem.AdvancePhase(); // MainPhase1
        _combatManager.TurnSystem.AdvancePhase(); // BattlePhase

        Debug.Log("<color=green>[Setup] Cenário pronto! Avatares em campo. Fase atual: BATTLE PHASE.</color>");
    }

    [ContextMenu("2. Ativar Feitiço de Buff na Arena Central")]
    public void TestMagicActivation()
    {
        Debug.Log("<color=orange>[Magia] Jogando carta Auxiliar da mão para a Arena Central...</color>");

        // Cria uma carta Auxiliar de efeito único
        TcgCardData magiaDeFogo = new TcgCardData
        {
            cardId = "spell_buff",
            cardName = "Fúria Elemental",
            cardType = CardType.Auxiliary
        };

        // Configura o efeito dela para dar +15 de Ataque (buff_avatar_attack_turn)
        magiaDeFogo.effects.Add(new CardEffectData
        {
            effectId = "buff_avatar_attack_turn",
            triggerCondition = "buff_avatar_attack_turn",
            effectValue = 15
        });

        // Ativa a magia direcionada ao Slot 0 (Guerreiro do Vento) para ajudá-lo a quebrar as defesas do Golem
        _actionResolver.ActivateInstantAuxiliary(magiaDeFogo, targetSlotIndex: 0);

        // Verifica se a carta foi de fato parar no Cemitério após o uso
        Debug.Log($"[Cemitério] Total de cartas na pilha de descarte agora: {_graveyard.Count}");
    }

    [ContextMenu("3. Executar Carrossel (Iniciar pelo Slot 1)")]
    public void TestBattleCarousel()
    {
        if (_combatManager == null) return;

        // FORÇA O ALINHAMENTO DE FASE: Garante que o motor de turnos esteja na Battle Phase oficialmente
        while (_combatManager.TurnSystem.CurrentPhase != TcgPhase.BattlePhase)
        {
            _combatManager.TurnSystem.AdvancePhase();
        }

        // Cria um campo inimigo simulado com o Golem no Slot 1
        TcgPlayerField oponenteField = new TcgPlayerField();
        TcgCardData golem = new TcgCardData { cardId = "opp_golem", cardName = "Golem Inimigo", cardType = CardType.Avatar, baseAttack = 10, baseDefense = 30, meritLevel = 2 };
        oponenteField.SummonAvatar(1, golem);

        Debug.Log("<color=cyan>[Carrossel] Iniciando a cadeia de ataques a partir do Slot 1 (Meio)...</color>");

        // Dispara a cadeia guiada por setas que você descreveu
        _battleResolver.ExecuteBattleChain(startingSlot: 1, oponenteField);
    }

}
