using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgActionResolver
    {
        private readonly TcgCombatManager _combatManager;
        private readonly TcgGraveyard _graveyard;

        // Representa a carta que está atualmente ocupando a Arena Central de Ação
        private TcgCardData _cardInActionArena;

        public event Action<TcgCardData> OnCardActivatedInArena;
        public event Action OnArenaCleared;

        public TcgCardData CardInActionArena => _cardInActionArena;

        public TcgActionResolver(TcgCombatManager combatManager, TcgGraveyard graveyard)
        {
            _combatManager = combatManager ?? throw new ArgumentNullException(nameof(combatManager));
            _graveyard = graveyard ?? throw new ArgumentNullException(nameof(graveyard));
            _cardInActionArena = null;
        }

        /// <summary>
        /// Move uma carta Auxiliar de efeito único da mão para a Arena Central, 
        /// executa a sua lógica matemática e depois a envia para o Cemitério.
        /// </summary>
        public bool ActivateInstantAuxiliary(TcgCardData auxiliaryCard, int targetSlotIndex = -1)
        {
            if (auxiliaryCard == null || auxiliaryCard.cardType != CardType.Auxiliary) return false;

            // Restrição Básica: Não pode jogar feitiços fora do seu turno ou nas fases proibidas
            if (!_combatManager.TurnSystem.IsPlayerActive || 
                _combatManager.TurnSystem.CurrentPhase == TcgPhase.NotMyTurn || 
                _combatManager.TurnSystem.CurrentPhase == TcgPhase.DrawPhase || 
                _combatManager.TurnSystem.CurrentPhase == TcgPhase.EndStep)
            {
                Debug.LogWarning("[Ação] Você não pode ativar cartas Auxiliares nesta fase!");
                return false;
            }

            // Move visualmente/logicamente para a Arena Compartilhada Central (Seção 1)
            _cardInActionArena = auxiliaryCard;
            OnCardActivatedInArena?.Invoke(_cardInActionArena);
            Debug.Log($"<color=magenta>[Arena Central] Card Auxiliar '{auxiliaryCard.cardName}' entrou na Área de Ativação!</color>");

            // Resolve os efeitos baseados nos dados anti-engessamento que configuramos
            ResolveEffects(auxiliaryCard.effects, targetSlotIndex);

            // Resolução Concluída: Limpa a Arena Central e despacha a carta para o fluxo do Cemitério
            _graveyard.SendToGraveyard(_cardInActionArena);
            _cardInActionArena = null;
            OnArenaCleared?.Invoke();

            return true;
        }

        /// <summary>
        /// Vanteia e executa matematicamente os efeitos práticos da carta ativada no campo.
        /// </summary>
        private void ResolveEffects(List<CardEffectData> effects, int targetSlotIndex)
        {
            if (effects == null) return;

            foreach (var effect in effects)
            {
                switch (effect.effectId)
                {
                    case "instant_heal_merit":
                        // Exemplo: Ganha pontos de mérito imediatamente por feitiço
                        Debug.Log($"[Efeito] Executando cura de prestígio: Ganhou +{effect.effectValue} Méritos!");
                        _combatManager.RewardMeritPoints(effect.effectValue, isForPlayer: true);
                        break;

                    case "buff_avatar_attack_turn":
                        // Exemplo: Dá um modificador temporário de ATK para um Avatar específico até o fim do turno
                        if (targetSlotIndex >= 0 && targetSlotIndex < 3)
                        {
                            FieldSlot targetSlot = _combatManager.PlayerField.Slots[targetSlotIndex];
                            if (targetSlot.IsAvatarPresent)
                            {
                                var modifier = new TemporaryModifier(_cardInActionArena.cardId, effect.effectValue, 0, 0);
                                targetSlot.avatarCard.temporaryModifiers.Add(modifier);
                                Debug.Log($"[Efeito] Buff aplicado! '{targetSlot.avatarCard.cardName}' recebeu +{effect.effectValue} de ATK temporário.");
                            }
                        }
                        break;

                    default:
                        Debug.LogWarning($"[Efeito] Gatilho '{effect.effectId}' reconhecido, mas a lógica de script específica não foi atrelada.");
                        break;
                }
            }
        }
    }
}
