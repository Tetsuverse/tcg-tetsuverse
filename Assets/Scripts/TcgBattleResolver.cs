using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgBattleResolver
    {
        private readonly TcgCombatManager _combatManager;

        public TcgBattleResolver(TcgCombatManager combatManager)
        {
            _combatManager = combatManager ?? throw new ArgumentNullException(nameof(combatManager));
        }

        /// <summary>
        /// Executa a Cadeia de Ataques completa baseada no Loop Circular de Setas (Seção 5).
        /// </summary>
        /// <param name="startingSlot">O índice do slot (0, 1 ou 2) que vai iniciar o carrossel de ataques.</param>
        /// <param name="opponentField">O campo do adversário para escolher os alvos das defesas.</param>
        public void ExecuteBattleChain(int startingSlot, TcgPlayerField opponentField)
        {
            if (_combatManager.TurnSystem.CurrentPhase != TcgPhase.BattlePhase)
            {
                Debug.LogWarning("[Combate] Ataques só podem ser declarados na Battle Phase!");
                return;
            }

            TcgPlayerField myField = _combatManager.PlayerField;

            // Regra de Vantagem Numérica: Limite de ataques é igual aos Avatares vivos (Seção 5.1)
            int totalAttacksAllowed = 0;
            for (int i = 0; i < 3; i++)
            {
                if (myField.Slots[i].IsAvatarPresent) totalAttacksAllowed++;
            }

            Debug.Log($"<color=orange>[Combate] Cadeia Iniciada! Ataques permitidos nesta rodada: {totalAttacksAllowed}</color>");

            int currentSlot = startingSlot;
            int attacksExecuted = 0;

            // Loop de execução baseado na vantagem numérica do jogador
            while (attacksExecuted < totalAttacksAllowed)
            {
                // Busca o próximo aliado vivo se o slot atual estiver vazio (Mecânica de Salto - Seção 5.2)
                currentSlot = FindNextLivingAvatarSlot(myField, currentSlot);

                if (currentSlot == -1)
                {
                    Debug.Log("[Combate] Não há mais Avatares vivos para continuar a cadeia.");
                    break;
                }

                FieldSlot attackerSlot = myField.Slots[currentSlot];
                TcgCardData attacker = attackerSlot.avatarCard;

                Debug.Log($"<color=yellow>[Ataque {attacksExecuted + 1}]</color> Avatar '{attacker.cardName}' do Slot {currentSlot} declarou ataque!");

                // Escolhe deterministicamente um alvo no campo adversário (prioriza o slot espelhado, se vivo)
                int targetIndex = FindDeterministicTarget(opponentField, currentSlot);

                // Executa a resolução do cálculo matemático na Arena Compartilhada (Seção 5.2)
                bool chainContinues = ResolveBattleMath(attacker, currentSlot, targetIndex, opponentField);
                attacksExecuted++;

                if (!chainContinues)
                {
                    // Quebra de Cadeia por Contra-Ataque: Aborta a rodada de batalhas imediatamente! (Seção 5.2)
                    Debug.Log("<color=red><b>[CADEIA QUEBRADA] A rodada de batalhas do atacante foi abortada por erro tático!</b></color>");
                    break;
                }

                // Mecânica do Loop Circular de Setas (Seção 5.2):
                // Avança na direção indicada pela seta do Avatar atual para passar a vez
                currentSlot = GetNextSlotByArrow(currentSlot, attacker.arrows);
            }

            Debug.Log("[Combate] Fase de Batalha Concluída. Sobreviventes entram em Modo de Defesa.");
        }

        private bool ResolveBattleMath(TcgCardData attacker, int attackerIndex, int targetIndex, TcgPlayerField opponentField)
        {
            // Caso o oponente não possua defesas (Ataque a Campo Vazio)
            if (targetIndex == -1)
            {
                Debug.Log($"<color=green>[Ataque Direto] Campo aberto! Atacante concede Méritos baseados em seu nível: {attacker.meritLevel}</color>");
                _combatManager.RewardMeritPoints(attacker.meritLevel, isForPlayer: true);
                return true;
            }

            FieldSlot attackerSlot = _combatManager.PlayerField.Slots[attackerIndex];
            FieldSlot defenderSlot = opponentField.Slots[targetIndex];
            TcgCardData defender = defenderSlot.avatarCard;

            // VARIÁVEIS DE COMBATE DINÂMICAS
            int finalAttackerAtk = attacker.CurrentAttack;
            int finalDefenderDef = defender.CurrentDefense;

            Debug.Log($"[Arena Central] {attacker.cardName} se prepara para atacar {defender.cardName}.");

            // ─── REFINAMENTO: AMPLIAÇÃO POR GUARDIÕES MITOLÓGICOS ───

            // 1. Checa se o Atacante possui um Guardião amplificando seu poder (Ex: Tiamat infundindo poder do Dragão)
            if (attackerSlot.IsGuardianPresent)
            {
                TcgCardData guardian = attackerSlot.guardianCard;
                foreach (var effect in guardian.effects)
                {
                    // Exemplo de passiva de Guardião: "Fúria do Dragão" aumenta o ATK do Avatar em +10
                    if (effect.triggerCondition == "Passive_Boost_Avatar_Attack")
                    {
                        finalAttackerAtk += effect.effectValue;
                        Debug.Log($"<color=orange>[Guardião Atacante] '{guardian.cardName}' (Linhagem: {guardian.guardianPath}) ativou efeito passivo! +{effect.effectValue} de ATK para o Avatar.</color>");
                    }
                }
            }

            // 2. Checa se o Defensor possui un Guardião o protegendo (Ex: Iara usando a barreira do Tritão)
            if (defenderSlot.IsGuardianPresent)
            {
                TcgCardData guardian = defenderSlot.guardianCard;
                foreach (var effect in guardian.effects)
                {
                    // Exemplo de passiva de Guardião: "Barreira Mística" aumenta a DEF do Avatar em +10
                    if (effect.triggerCondition == "Passive_Boost_Avatar_Defense")
                    {
                        finalDefenderDef += effect.effectValue;
                        Debug.Log($"<color=cyan>[Guardião Defensor] '{guardian.cardName}' (Linhagem: {guardian.guardianPath}) ativou efeito passivo de proteção! +{effect.effectValue} de DEF para o Avatar.</color>");
                    }
                }
            }

            // ─── CÁLCULO FINAL DA ARENA COMPARTILHADA ───
            Debug.Log($"[Cálculo Final] ATK Total do Atacante: {finalAttackerAtk} VS DEF Total do Defensor: {finalDefenderDef}");

            if (finalAttackerAtk >= finalDefenderDef)
            {
                Debug.Log($"<color=green>[Sucesso] '{defender.cardName}' foi destruído! Ganho de +{defender.meritLevel} pontos de Mérito.</color>");

                _combatManager.RewardMeritPoints(defender.meritLevel, isForPlayer: true);

                // Vínculo Vital Automático: SendFieldSlotToGraveyard vai limpar o Avatar, o Guardião (Iara/Kraken) e os suportes juntos
                _combatManager.PlayerField.Slots[attackerIndex].ClearSlot(); // Limpeza genérica temporária ou chamada do Graveyard
                defenderSlot.ClearSlot();
                return true;
            }
            else
            {
                Debug.Log($"<color=red>[CONTRA-ATAQUE] Defesa intransponível! '{defender.cardName}' realizou um contra-ataque devastador e DESTRUIU '{attacker.cardName}'.</color>");

                // O atacante morre e ativa o Vínculo Vital dele, limpando seu respectivo Guardião mitológico
                _combatManager.PlayerField.Slots[attackerIndex].ClearSlot();

                return false; // Aborta a cadeia imediatamente
            }
        }

        private int FindNextLivingAvatarSlot(TcgPlayerField field, int startSlot)
        {
            for (int i = 0; i < 3; i++)
            {
                int checkSlot = (startSlot + i) % 3;
                if (field.Slots[checkSlot].IsAvatarPresent) return checkSlot;
            }
            return -1;
        }

        private int GetNextSlotByArrow(int currentSlot, ArrowDirection arrow)
        {
            // Se apontar para a Direita ou Ambos, tenta ir para frente (+1).
            // Se apontar para a Esquerda, tenta ir para trás (-1).
            int directionModifier = (arrow == ArrowDirection.Left) ? -1 : 1;
            int next = currentSlot + directionModifier;

            // Mecânica do Loop Circular das Bordas (Seção 5.2)
            if (next > 2) return 0;  // Saiu pela direita do Slot 3 -> Volta pro Slot 1
            if (next < 0) return 2;  // Saiu pela esquerda do Slot 1 -> Dá a volta pro Slot 3

            return next;
        }

        private int FindDeterministicTarget(TcgPlayerField opponentField, int attackerSlotIndex)
        {
            // Prioridade 1: Tenta atacar o slot espelhado direto
            if (opponentField.Slots[attackerSlotIndex].IsAvatarPresent) return attackerSlotIndex;

            // Prioridade 2: Vandeia o campo buscando qualquer alvo vivo
            for (int i = 0; i < 3; i++)
            {
                if (opponentField.Slots[i].IsAvatarPresent) return i;
            }

            return -1; // Campo aberto/vazio
        }
    }
}
