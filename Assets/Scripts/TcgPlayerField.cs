using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    [Serializable]
    public class FieldSlot
    {
        public int slotId; // 0, 1 ou 2 (Representando os 3 slots da sua seção 2)
        public TcgCardData avatarCard;
        public TcgCardData guardianCard;

        // Vínculo Vital: Se o Avatar cai, o Guardião morre junto (Seção 2.1)
        public bool IsAvatarPresent => avatarCard != null;
        public bool IsGuardianPresent => guardianCard != null;

        public FieldSlot(int id)
        {
            this.slotId = id;
            this.avatarCard = null;
            this.guardianCard = null;
        }

        public void ClearSlot()
        {
            avatarCard = null;
            guardianCard = null;
        }
    }

    public class TcgPlayerField
    {
        // Os 3 slots oficiais espelhados do campo
        private readonly FieldSlot[] _slots;
        
        // Contadores da rodada atual
        private int _energiesPlayedThisTurn;
        private int _summonsExecutedThisTurn;

        // Eventos para a UI 3D do jogo atualizar os modelos em tempo real
        public event Action<int, TcgCardData, CardType> OnSlotUpdated;
        public event Action OnFieldStateChanged;

        public FieldSlot[] Slots => _slots;

        public TcgPlayerField()
        {
            _slots = new FieldSlot[3];
            for (int i = 0; i < 3; i++)
            {
                _slots[i] = new FieldSlot(i);
            }
            ResetTurnCounters();
        }

        public void ResetTurnCounters()
        {
            _energiesPlayedThisTurn = 0;
            _summonsExecutedThisTurn = 0;
        }

        /// <summary>
        /// Calcula dinamicamente o limite máximo de energia permitido para este turno,
        /// varrendo o campo em busca de cartas que quebram as regras base.
        /// </summary>
        public int GetMaxEnergyLimit()
        {
            int limit = 1; // Regra base padrão (Seção 3)

            foreach (var slot in _slots)
            {
                if (slot.IsAvatarPresent)
                {
                    foreach (var effect in slot.avatarCard.effects)
                    {
                        if (effect.triggerCondition == "ModifyMaxEnergyPerTurn" && effect.effectValue > limit)
                        {
                            limit = effect.effectValue; // Quebra a regra! Ex: Altera para 3
                        }
                    }
                }
            }
            return limit;
        }

        /// <summary>
        /// Calcula dinamicamente o limite máximo de invocações normais permitidas para este turno.
        /// </summary>
        public int GetMaxSummonLimit()
        {
            int limit = 1; // Regra base padrão (Seção 3)

            foreach (var slot in _slots)
            {
                if (slot.IsAvatarPresent)
                {
                    foreach (var effect in slot.avatarCard.effects)
                    {
                        if (effect.triggerCondition == "ModifyMaxSummonsPerTurn" && effect.effectValue > limit)
                        {
                            limit = effect.effectValue; // Quebra a regra!
                        }
                    }
                }
            }
            return limit;
        }

        /// <summary>
        /// Tenta invocar um Avatar em um slot específico, validando as regras do campo.
        /// </summary>
        public bool SummonAvatar(int slotIndex, TcgCardData card)
        {
            if (slotIndex < 0 || slotIndex >= 3 || card == null || card.cardType != CardType.Avatar) 
                return false;

            // Se o campo estiver lotado (3 Avatares), o sistema trava e exige sacrifício/efeito (Seção 2.1)
            if (IsFieldFull() && !_slots[slotIndex].IsAvatarPresent)
            {
                Debug.LogWarning("[Campo] O campo está lotado! Invocação travada. Requer sacrifício.");
                return false;
            }

            // Verifica limite de invocações (com suporte a quebra de regras)
            if (_summonsExecutedThisTurn >= GetMaxSummonLimit() && !_slots[slotIndex].IsAvatarPresent)
            {
                Debug.LogWarning("[Campo] Limite de invocações do turno atingido!");
                return false;
            }

            // Executa a invocação (Substitui se já houver um, disparando lógica de tributo/sacrifício)
            _slots[slotIndex].avatarCard = card;
            _summonsExecutedThisTurn++;
            
            OnSlotUpdated?.Invoke(slotIndex, card, CardType.Avatar);
            OnFieldStateChanged?.Invoke();
            
            Debug.Log($"[Campo] Avatar '{card.cardName}' invocado com sucesso no Slot {slotIndex}.");
            return true;
        }

        /// <summary>
        /// Joga uma carta de energia na rodada, validando os efeitos modificadores ativos.
        /// </summary>
        public bool PlayEnergyCard(TcgCardData card)
        {
            if (card == null || card.cardType != CardType.Energy) return false;

            if (_energiesPlayedThisTurn >= GetMaxEnergyLimit())
            {
                Debug.LogWarning("[Campo] Você não pode jogar mais cartas de energia neste turno!");
                return false;
            }

            _energiesPlayedThisTurn++;
            OnFieldStateChanged?.Invoke();
            Debug.Log($"[Campo] Energia aplicada. Total jogada neste turno: {_energiesPlayedThisTurn}/{GetMaxEnergyLimit()}");
            return true;
        }

        public bool IsFieldFull()
        {
            return _slots[0].IsAvatarPresent && _slots[1].IsAvatarPresent && _slots[2].IsAvatarPresent;
        }
    }
}
