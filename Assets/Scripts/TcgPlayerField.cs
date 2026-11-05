using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    [Serializable]
    public class FieldSlot
    {
        public int slotId; // 0, 1 ou 2
        public TcgCardData avatarCard;
        public TcgCardData guardianCard; // Vínculo vital (Seção 2.1)

        // NOVIDADE (Pergunta 2): 3 Slots de Cartas Auxiliares vinculados estritamente a este Slot
        public TcgCardData[] attachedAuxiliaries = new TcgCardData[3];

        public bool IsAvatarPresent => avatarCard != null;
        public bool IsGuardianPresent => guardianCard != null;

        public FieldSlot(int id)
        {
            this.slotId = id;
            this.avatarCard = null;
            this.guardianCard = null;
            for (int i = 0; i < 3; i++) attachedAuxiliaries[i] = null;
        }

        public void ClearSlot()
        {
            avatarCard = null;
            guardianCard = null;
            for (int i = 0; i < 3; i++) attachedAuxiliaries[i] = null;
        }
    }

    public class TcgPlayerField
    {
        private readonly FieldSlot[] _slots;
        
        // NOVIDADE (Pergunta 1): Slot Global de Terreno do Campo (Seção 1)
        private TcgCardData _globalTerrainCard;

        private int _energiesPlayedThisTurn;
        private int _summonsExecutedThisTurn;

        public event Action<int, TcgCardData, CardType> OnSlotUpdated;
        public event Action<TcgCardData> OnTerrainUpdated;
        public event Action OnFieldStateChanged;

        public FieldSlot[] Slots => _slots;
        public TcgCardData GlobalTerrainCard => _globalTerrainCard;

        public TcgPlayerField()
        {
            _slots = new FieldSlot[3];
            for (int i = 0; i < 3; i++)
            {
                _slots[i] = new FieldSlot(i);
            }
            _globalTerrainCard = null;
            ResetTurnCounters();
        }

        public void ResetTurnCounters()
        {
            _energiesPlayedThisTurn = 0;
            _summonsExecutedThisTurn = 0;
        }

        /// <summary>
        /// Joga ou substitui a carta de Terreno Global do Campo.
        /// </summary>
        public void SetTerrain(TcgCardData terrainCard)
        {
            if (terrainCard == null || terrainCard.cardType != CardType.Terrain) return;
            _globalTerrainCard = terrainCard;
            OnTerrainUpdated?.Invoke(terrainCard);
            OnFieldStateChanged?.Invoke();
            Debug.Log($"[Campo] Novo Terreno Ambiental Ativado: '{terrainCard.cardName}'.");
        }

        /// <summary>
        /// Vincula uma carta Auxiliar (Equipamento ou Efeito Contínuo) a um dos 3 slots de suporte do Avatar.
        /// </summary>
        public bool AttachAuxiliaryToSlot(int slotIndex, int auxiliarySlotIndex, TcgCardData auxiliaryCard)
        {
            if (slotIndex < 0 || slotIndex >= 3 || auxiliarySlotIndex < 0 || auxiliarySlotIndex >= 3) return false;
            if (auxiliaryCard == null || (auxiliaryCard.cardType != CardType.Equipment && auxiliaryCard.cardType != CardType.Auxiliary)) return false;

            _slots[slotIndex].attachedAuxiliaries[auxiliarySlotIndex] = auxiliaryCard;
            OnFieldStateChanged?.Invoke();
            Debug.Log($"[Suporte] Card '{auxiliaryCard.cardName}' vinculado ao slot de suporte {auxiliarySlotIndex} do Avatar no Slot {slotIndex}.");
            return true;
        }

        public int GetMaxEnergyLimit()
        {
            int limit = 1;
            // Varre os avatares e também as cartas auxiliares acopladas atrás de modificadores de regras!
            foreach (var slot in _slots)
            {
                if (slot.IsAvatarPresent)
                {
                    foreach (var effect in slot.avatarCard.effects)
                    {
                        if (effect.triggerCondition == "ModifyMaxEnergyPerTurn" && effect.effectValue > limit)
                            limit = effect.effectValue;
                    }
                    // Checa também as mágicas/equipamentos contínuos nos slots de suporte que quebram regras
                    for (int i = 0; i < 3; i++)
                    {
                        var aux = slot.attachedAuxiliaries[i];
                        if (aux != null)
                        {
                            foreach (var effect in aux.effects)
                            {
                                if (effect.triggerCondition == "ModifyMaxEnergyPerTurn" && effect.effectValue > limit)
                                    limit = effect.effectValue;
                            }
                        }
                    }
                }
            }
            return limit;
        }

        public int GetMaxSummonLimit()
        {
            int limit = 1;
            foreach (var slot in _slots)
            {
                if (slot.IsAvatarPresent)
                {
                    foreach (var effect in slot.avatarCard.effects)
                    {
                        if (effect.triggerCondition == "ModifyMaxSummonsPerTurn" && effect.effectValue > limit)
                            limit = effect.effectValue;
                    }
                }
            }
            return limit;
        }

        public bool SummonAvatar(int slotIndex, TcgCardData card)
        {
            if (slotIndex < 0 || slotIndex >= 3 || card == null || card.cardType != CardType.Avatar) 
                return false;

            if (IsFieldFull() && !_slots[slotIndex].IsAvatarPresent)
            {
                Debug.LogWarning("[Campo] O campo está lotado! Invocação travada. Requer sacrifício.");
                return false;
            }

            if (_summonsExecutedThisTurn >= GetMaxSummonLimit() && !_slots[slotIndex].IsAvatarPresent)
            {
                Debug.LogWarning("[Campo] Limite de invocações do turno atingido!");
                return false;
            }

            _slots[slotIndex].avatarCard = card;
            _summonsExecutedThisTurn++;
            
            OnSlotUpdated?.Invoke(slotIndex, card, CardType.Avatar);
            OnFieldStateChanged?.Invoke();
            
            Debug.Log($"[Campo] Avatar '{card.cardName}' invocado com sucesso no Slot {slotIndex}.");
            return true;
        }

        public bool IsFieldFull()
        {
            return _slots[0].IsAvatarPresent && _slots[1].IsAvatarPresent && _slots[2].IsAvatarPresent;
        }
    }
}
