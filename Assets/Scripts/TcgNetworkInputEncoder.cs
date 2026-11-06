using System;
using System.IO;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    // Identificadores numéricos para cada tipo de ação possível no TCG
    public enum NetworkActionType : byte
    {
        AdvancePhase = 0,
        SummonAvatar = 1,
        PlayEnergy = 2,
        ActivateAuxiliary = 3,
        DeclareAttack = 4
    }

    public static class TcgNetworkInputEncoder
    {
        /// <summary>
        /// COMPACTAÇÃO: Transforma os dados lógicos de uma ação de TCG em um array de bytes bruto e leve.
        /// </summary>
        public static byte[] EncodeAction(NetworkActionType actionType, string cardId, int slotIndex, int extraTargetIndex = -1)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(ms))
                {
                    // 1. Grava o tipo da ação (1 byte)
                    writer.Write((byte)actionType);

                    // 2. Grava o ID da carta de forma limpa (se houver)
                    writer.Write(cardId ?? string.Empty);

                    // 3. Grava as posições dos slots envolvidos (1 byte cada)
                    writer.Write((byte)slotIndex);
                    writer.Write((short)extraTargetIndex); // Short para aceitar o -1 como nulo
                }
                return ms.ToArray(); // Retorna os bytes prontos para viajar no White Label
            }
        }

        /// <summary>
        /// TRADUÇÃO: Recebe um array de bytes brutos vindo do motor White Label e executa a ação correspondente no duelo.
        /// </summary>
        public static void DecodeAndExecuteAction(byte[] rawBytes, TcgCombatManager combatManager, TcgActionResolver actionResolver, TcgBattleResolver battleResolver, TcgCardDatabase database, TcgPlayerField opponentField)
        {
            if (rawBytes == null || rawBytes.Length == 0 || combatManager == null) return;

            try
            {
                using (MemoryStream ms = new MemoryStream(rawBytes))
                {
                    using (BinaryReader reader = new BinaryReader(ms))
                    {
                        // 1. Lê o tipo da ação
                        NetworkActionType actionType = (NetworkActionType)reader.ReadByte();

                        // 2. Lê os parâmetros compactados
                        string cardId = reader.ReadString();
                        int slotIndex = reader.ReadByte();
                        int extraTargetIndex = reader.ReadInt16();

                        // 3. Busca a instância da carta no banco se houver um ID no pacote
                        TcgCardData card = null;
                        if (!string.IsNullOrEmpty(cardId) && database != null)
                        {
                            card = database.GetCardClone(cardId);
                        }

                        // 4. Executa deterministicamente a mecânica correspondente no backend do TCG
                        switch (actionType)
                        {
                            case NetworkActionType.AdvancePhase:
                                Debug.Log("[Rede ➔ TCG] Comando Recebido: Avançar Fase de Turno.");
                                combatManager.TurnSystem.AdvancePhase();
                                break;

                            case NetworkActionType.SummonAvatar:
                                if (card != null)
                                {
                                    Debug.Log($"[Rede ➔ TCG] Comando Recebido: Invocar '{card.cardName}' no Slot {slotIndex}.");
                                    combatManager.PlayerField.SummonAvatar(slotIndex, card);
                                }
                                break;

                            case NetworkActionType.PlayEnergy:
                                if (card != null)
                                {
                                    Debug.Log($"[Rede ➔ TCG] Comando Recebido: Jogar Energia Elemental '{card.cardName}'.");
                                    combatManager.PlayerField.PlayEnergyCard(card);
                                    combatManager.EnergyPool.AddEnergy(card.blessing);
                                }
                                break;

                            case NetworkActionType.ActivateAuxiliary:
                                if (card != null && actionResolver != null)
                                {
                                    Debug.Log($"[Rede ➔ TCG] Comando Recebido: Ativar Mágica '{card.cardName}' na Arena Central.");
                                    actionResolver.ActivateInstantAuxiliary(card, slotIndex);
                                }
                                break;

                            case NetworkActionType.DeclareAttack:
                                if (battleResolver != null && opponentField != null)
                                {
                                    Debug.Log($"[Rede ➔ TCG] Comando Recebido: Iniciar Carrossel de Ataques a partir do Slot {slotIndex}.");
                                    battleResolver.ExecuteBattleChain(slotIndex, opponentField);
                                }
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Encoder de Rede] Falha crítica ao decodificar pacote de rede: {ex.Message}");
            }
        }
    }
}
