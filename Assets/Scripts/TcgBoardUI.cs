using System.Collections.Generic;
using Tetsuverse.Tcg.Combat;
using UnityEngine;

namespace Tetsuverse.Tcg.UI
{
    public class TcgBoardUI : MonoBehaviour
    {
        [Header("Configuração de Prefabs (Front-end)")]
        [SerializeField] private GameObject cardVisualPrefab; // O cartão físico 3D que fica deitado no chão
        [SerializeField] private List<GameObject> avatar3DModelsPrefabs; // Modelos 3D tridimensionais dos Avatares (Hologramas)

        [Header("Âncoras de Posição do Tabuleiro Isométrico")]
        [SerializeField] private Transform[] playerAvatarSlotsAnchors = new Transform[3];

        // Dicionários para rastrear o que está instanciado em cada slot no frame atual
        private readonly Dictionary<int, GameObject> _instantiatedCards = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> _instantiatedAvatars3D = new Dictionary<int, GameObject>();

        /// <summary>
        /// Vincula o tabuleiro visual para ouvir as atualizações lógicas do campo.
        /// </summary>
        public void SetupBoard(TcgPlayerField playerField)
        {
            if (playerField == null) return;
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
                    // REGRA 3: Invoca o cartão deitado no chão do pedestal isométrico e projeta o holograma
                    SpawnCardAndAvatar3D(slotIndex, card);
                }
            }
        }

        private void SpawnCardAndAvatar3D(int slotIndex, TcgCardData card)
        {
            if (slotIndex < 0 || slotIndex >= playerAvatarSlotsAnchors.Length) return;

            ClearSlotVisual(slotIndex);

            Transform anchor = playerAvatarSlotsAnchors[slotIndex];
            if (anchor == null || cardVisualPrefab == null) return;

            // 1. Instancia o cartão deitado horizontalmente no pedestal (X: 90 para deitar na mesa)
            Quaternion flatRotation = anchor.rotation * Quaternion.Euler(90, 0, 0);
            GameObject cardVisual = Instantiate(cardVisualPrefab, anchor.position, flatRotation, anchor);
            _instantiatedCards[slotIndex] = cardVisual;

            // Alimenta o visor do cartão com os números de ATK/DEF dinâmicos visíveis no chão do tabuleiro
            var view = cardVisual.GetComponent<TcgCardView>();
            if (view != null) view.BindCardData(card);

            // 2. Projeta a representação holográfica 3D do Avatar flutuando logo acima da carta
            GameObject avatarPrefab = avatar3DModelsPrefabs.Find(p => p.name == card.cardId);
            if (avatarPrefab != null)
            {
                Vector3 avatarSpawnPos = anchor.position + new Vector3(0, 0.4f, 0); // Flutua logo acima do cartão físico
                GameObject avatarVisual = Instantiate(avatarPrefab, avatarSpawnPos, anchor.rotation, anchor);
                _instantiatedAvatars3D[slotIndex] = avatarVisual;
                
                // Animação nativa de surgimento por escala (Estilo ZZZ) sem depender de LeanTween externo
                avatarVisual.transform.localScale = Vector3.zero;
                StartCoroutine(AnimateAvatarEntrance(avatarVisual.transform));
            }
        }

        private System.Collections.IEnumerator AnimateAvatarEntrance(Transform targetTransform)
        {
            float elapsed = 0f;
            float duration = 0.25f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (targetTransform != null)
                {
                    targetTransform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, elapsed / duration);
                }
                yield return null;
            }
            if (targetTransform != null) targetTransform.localScale = Vector3.one;
        }

        private void ExecuteDestructionVfx(int slotIndex)
        {
            // REGRA 5: Efeito de desintegração/limpeza rápido das referências físicas para a pilha de descarte
            if (_instantiatedAvatars3D.TryGetValue(slotIndex, out GameObject avatarVisual))
            {
                if (avatarVisual != null) Destroy(avatarVisual);
            }
            if (_instantiatedCards.TryGetValue(slotIndex, out GameObject cardVisual))
            {
                if (cardVisual != null) Destroy(cardVisual);
            }

            _instantiatedAvatars3D.Remove(slotIndex);
            _instantiatedCards.Remove(slotIndex);
            
            Debug.Log($"[Visual ➔ Cemitério] Avatar e card do Slot {slotIndex} foram removidos da cena do duelo.");
        }

        private void ClearSlotVisual(int slotIndex)
        {
            if (_instantiatedCards.TryGetValue(slotIndex, out GameObject c)) if (c != null) Destroy(c);
            if (_instantiatedAvatars3D.TryGetValue(slotIndex, out GameObject a)) if (a != null) Destroy(a);
            
            _instantiatedCards.Remove(slotIndex);
            _instantiatedAvatars3D.Remove(slotIndex);
        }

        private void OnDestroy()
        {
            // Evita memory leaks limpando referências se o objeto sumir
            _instantiatedCards.Clear();
            _instantiatedAvatars3D.Clear();
        }
    }
}
