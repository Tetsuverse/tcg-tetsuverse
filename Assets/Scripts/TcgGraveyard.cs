using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgGraveyard
    {
        private readonly List<TcgCardData> _cards = new List<TcgCardData>();

        // Eventos reativos para a UI 3D (Ex: fazer a carta voar até o cemitério físico)
        public event Action<TcgCardData> OnCardAddedToGraveyard;
        public event Action<int> OnGraveyardCountChanged;

        public IReadOnlyList<TcgCardData> Cards => _cards;
        public int Count => _cards.Count;

        /// <summary>
        /// Envia uma única carta diretamente para o cemitério (Descarte da mão, uso de mágicas/auxiliares).
        /// </summary>
        public void SendToGraveyard(TcgCardData card)
        {
            if (card == null) return;

            _cards.Add(card);
            
            Debug.Log($"[Cemitério] Card '{card.cardName}' (ID: {card.cardId}) foi enviado ao Cemitério.");
            
            OnCardAddedToGraveyard?.Invoke(card);
            OnGraveyardCountChanged?.Invoke(_cards.Count);
        }

        /// <summary>
        /// Envia um slot inteiro do campo para o cemitério, limpando e coletando 
        /// o Avatar, seu Guardião vinculado e todos os Equipamentos acoplados.
        /// </summary>
        public void SendFieldSlotToGraveyard(FieldSlot slot)
        {
            if (slot == null) return;

            // 1. Coleta o Avatar se presente
            if (slot.IsAvatarPresent)
            {
                TcgCardData avatar = slot.avatarCard;
                
                // Antes de mandar o Avatar, envia todos os equipamentos que estavam acoplados a ele
                if (avatar.attachedEquipments != null && avatar.attachedEquipments.Count > 0)
                {
                    Debug.Log($"[Cemitério] Coletando {avatar.attachedEquipments.Count} Equipamentos acoplados de '{avatar.cardName}'...");
                    foreach (var eq in avatar.attachedEquipments)
                    {
                        SendToGraveyard(eq);
                    }
                    avatar.attachedEquipments.Clear();
                }

                SendToGraveyard(avatar);
            }

            // 2. Coleta o Guardião pelo Vínculo Vital (Seção 1 e 2.1)
            if (slot.IsGuardianPresent)
            {
                Debug.Log($"[Cemitério] Vínculo Vital Ativado: Enviando Guardião '{slot.guardianCard.cardName}' ao cemitério devido à queda do seu Avatar.");
                SendToGraveyard(slot.guardianCard);
            }

            // 3. Limpa o slot fisicamente no tabuleiro
            slot.ClearSlot();
        }

        /// <summary>
        /// Retorna a carta do topo do cemitério (Útil para efeitos de reanimação/resgate).
        /// </summary>
        public TcgCardData PopTopCard()
        {
            if (_cards.Count == 0) return null;

            int lastIndex = _cards.Count - 1;
            TcgCardData topCard = _cards[lastIndex];
            _cards.RemoveAt(lastIndex);

            OnGraveyardCountChanged?.Invoke(_cards.Count);
            return topCard;
        }

        public void ClearGraveyard()
        {
            _cards.Clear();
            OnGraveyardCountChanged?.Invoke(0);
        }
    }
}
