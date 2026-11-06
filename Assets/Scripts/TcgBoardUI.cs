using System.Collections.Generic;
using Tetsuverse.Tcg.Combat;
using UnityEngine;

namespace Tetsuverse.Tcg.UI
{
    public class TcgBoardUI : MonoBehaviour
    {
        [Header("Configuração de Prefabs")]
        [SerializeField] private GameObject cardVisualPrefab; // O cartão físico 3D que fica deitado no chão
        [SerializeField] private List<GameObject> monsterPrefabs; // Lista de monstros 3D holográficos

        [Header("Âncoras de Posição do Tabuleiro Isométrico")]
        [SerializeField] private Transform[] playerAvatarSlotsAnchors = new Transform[3];

        private readonly Dictionary<int, GameObject> _instantiatedCards = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> _instantiatedMonsters = new Dictionary<int, GameObject>();

        public void SetupBoard(TcgPlayerField playerField)
        {
            playerField.OnSlotUpdated += HandleSlotUpdated;
        }

        private void HandleSlotUpdated(int slotIndex, TcgCardData card, CardType cardType)
        {
            if (cardType == CardType.Avatar)
            {
                if (card == null)
                {
                    // REGRA 5: Destruição do Avatar e envio ao cemitério visual
                    ExecuteDestructionVfx(slotIndex);
                }
                else
                {
                    // REGRA 3: Invoca o cartão deitado no chão do pedestal isométrico
                    SpawnCardAndMonster(slotIndex, card);
                }
            }
        }

        private void SpawnCardAndMonster(int slotIndex, TcgCardData card)
        {
            ClearSlotVisual(slotIndex);

            Transform anchor = playerAvatarSlotsAnchors[slotIndex];
            if (anchor == null || cardVisualPrefab == null) return;

            // 1. Instancia o cartão deitado horizontalmente no pedestal (X: 90 para deitar no chão)
            Quaternion flatRotation = anchor.rotation * Quaternion.Euler(90, 0, 0);
            GameObject cardVisual = Instantiate(cardVisualPrefab, anchor.position, flatRotation, anchor);
            _instantiatedCards[slotIndex] = cardVisual;

            // Alimenta o visor do cartão com os números de ATK/DEF visíveis no chão do tabuleiro
            var view = cardVisual.GetComponent<TcgCardView>();
            if (view != null) view.BindCardData(card);

            // 2. Projeta o holograma do monstro 3D flutuando logo acima da carta
            GameObject monsterPrefab = monsterPrefabs.Find(p => p.name == card.cardId);
            if (monsterPrefab != null)
            {
                Vector3 monsterSpawnPos = anchor.position + new Vector3(0, 0.4f, 0); // Flutua um pouco acima da carta
                GameObject monsterVisual = Instantiate(monsterPrefab, monsterSpawnPos, anchor.rotation, anchor);
                _instantiatedMonsters[slotIndex] = monsterVisual;
                
                // Efeito rápido de escala ao surgir (Estilo ZZZ)
                monsterVisual.transform.localScale = Vector3.zero;
                LeanTween.scale(monsterVisual, Vector3.one, 0.25f).setEaseOutBack(); // Se tiver LeanTween, ou faça via Lerp
            }
        }

        private void ExecuteDestructionVfx(int slotIndex)
        {
            // REGRA 5: Efeito de explosão de partículas rápido (Sem enrolação para não cansar o player)
            if (_instantiatedMonsters.TryGetValue(slotIndex, out GameObject monster))
            {
                if (monster != null)
                {
                    // Simula sumiço rápido por fumaça/escala antes de deletar da cena
                    Destroy(monster);
                }
            }
            if (_instantiatedCards.TryGetValue(slotIndex, out GameObject card))
            {
                if (card != null) Destroy(card);
            }

            _instantiatedMonsters.Remove(slotIndex);
            _instantiatedCards.Remove(slotIndex);
            Debug.Log($"[Visual ➔ Cemitério] Slot {slotIndex} desintegrado e limpo fisicamente da cena.");
        }

        private void ClearSlotVisual(int slotIndex)
        {
            if (_instantiatedCards.TryGetValue(slotIndex, out GameObject c)) if (c != null) Destroy(c);
            if (_instantiatedMonsters.TryGetValue(slotIndex, out GameObject m)) if (m != null) Destroy(m);
        }
    }
}
