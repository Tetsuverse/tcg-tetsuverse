using System.Collections.Generic;
using Tetsuverse.Tcg.Combat;
using UnityEngine;

namespace Tetsuverse.Tcg.UI
{
    public class TcgBoardUI : MonoBehaviour
    {
        [Header("Referências do Motor Lógico")]
        private TcgPlayerField _playerField;
        private TcgPlayerField _opponentField;

        [Header("Configuração de Prefabs (Front-end)")]
        [SerializeField] private GameObject avatarPrefab;
        [SerializeField] private GameObject guardianPrefab;

        [Header("Âncoras de Posição do Tabuleiro 3D")]
        [Tooltip("Arraste aqui os 3 objetos da cena que demarcam os slots de Avatar do Jogador (Esquerda, Meio, Direita)")]
        [SerializeField] private Transform[] playerAvatarSlotsAnchors = new Transform[3];
        [Tooltip("Arraste aqui os 3 objetos da cena que demarcam os slots de Guardião do Jogador")]
        [SerializeField] private Transform[] playerGuardianSlotsAnchors = new Transform[3];

        [Space]
        [Tooltip("Arraste aqui os 3 objetos que demarcam os slots de Avatar do Oponente")]
        [SerializeField] private Transform[] opponentAvatarSlotsAnchors = new Transform[3];
        [Tooltip("Arraste aqui os 3 objetos que demarcam os slots de Guardião do Oponente")]
        [SerializeField] private Transform[] opponentGuardianSlotsAnchors = new Transform[3];

        [Header("Slot Global Ambiental")]
        [SerializeField] private Transform terrainSlotAnchor;

        // Dicionários de controle para saber quais objetos físicos estão instanciados na tela no momento
        private readonly Dictionary<int, GameObject> _instantiatedPlayerAvatars = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> _instantiatedPlayerGuardians = new Dictionary<int, GameObject>();
        private GameObject _activeTerrainVisual;

        /// <summary>
        /// Conecta o tabuleiro visual aos dados lógicos que vêm do CombatManager.
        /// </summary>
        public void SetupBoard(TcgPlayerField playerField, TcgPlayerField opponentField)
        {
            _playerField = playerField ?? throw new System.ArgumentNullException(nameof(playerField));
            _opponentField = opponentField ?? throw new System.ArgumentNullException(nameof(opponentField));

            // Inscreve o visual para escutar as mudanças nos dados do campo do jogador
            _playerField.OnSlotUpdated += HandlePlayerSlotUpdated;
            _playerField.OnTerrainUpdated += HandleTerrainUpdated;

            // Limpa o campo visual para garantir um início limpo de partida
            ClearVisualBoard();
        }

        private void OnDestroy()
        {
            if (_playerField != null)
            {
                _playerField.OnSlotUpdated -= HandlePlayerSlotUpdated;
                _playerField.OnTerrainUpdated -= HandleTerrainUpdated;
            }
        }

        /// <summary>
        /// Responde de forma reativa quando uma carta entra ou sai de um slot do campo lógico.
        /// </summary>
        private void HandlePlayerSlotUpdated(int slotIndex, TcgCardData card, CardType cardType)
        {
            if (cardType == CardType.Avatar)
            {
                // Se o slot lógico foi limpo (Carta destruída e enviada ao cemitério)
                if (card == null)
                {
                    DestroyAvatarVisual(slotIndex);
                }
                else
                {
                    // Invoca fisicamente a carta na tela na posição da âncora correspondente
                    SpawnAvatarVisual(slotIndex, card, playerAvatarSlotsAnchors[slotIndex]);
                }
            }
            // Futuramente expandiremos a mesma reatividade para os Guardiões e Auxiliares vinculados
        }

        private void SpawnAvatarVisual(int slotIndex, TcgCardData card, Transform anchor)
        {
            // Se já existia um Avatar ali (Sacrifício/Tributo), destrói o visual antigo primeiro
            DestroyAvatarVisual(slotIndex);

            if (anchor == null || avatarPrefab == null) return;

            // Instancia o objeto 3D na cena da Unity
            GameObject newAvatarVisual = Instantiate(avatarPrefab, anchor.position, anchor.rotation, anchor);
            _instantiatedPlayerAvatars[slotIndex] = newAvatarVisual;

            // Alerta visual de log
            Debug.Log($"<color=lime>[UI Tabuleiro] Renderizado com sucesso: '{card.cardName}' no espaço 3D do Slot {slotIndex}!</color>");
            
            // Aqui conectaremos o script TcgCardView para pintar os textos de ATK/DEF dinamicamente na carta física
        }

        private void DestroyAvatarVisual(int slotIndex)
        {
            if (_instantiatedPlayerAvatars.TryGetValue(slotIndex, out GameObject visualObject))
            {
                if (visualObject != null) Destroy(visualObject);
                _instantiatedPlayerAvatars.Remove(slotIndex);
                Debug.Log($"[UI Tabuleiro] Objeto visual do Slot {slotIndex} removido (Enviado ao cemitério lógico).");
            }
        }

        private void HandleTerrainUpdated(TcgCardData terrainCard)
        {
            if (_activeTerrainVisual != null) Destroy(_activeTerrainVisual);
            if (terrainCard == null || terrainSlotAnchor == null) return;

            // Aqui você poderá instanciar partículas ou mudar a iluminação do cenário baseado no elemento
            Debug.Log($"<color=magenta>[UI Tabuleiro] Alterando o ambiente do cenário 3D para o Terreno: {terrainCard.cardName}</color>");
        }

        private void ClearVisualBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                DestroyAvatarVisual(i);
                if (_instantiatedPlayerGuardians.TryGetValue(i, out GameObject guard)) if (guard != null) Destroy(guard);
            }
            _instantiatedPlayerGuardians.Clear();
            if (_activeTerrainVisual != null) Destroy(_activeTerrainVisual);
        }
    }
}
