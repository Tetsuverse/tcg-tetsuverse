using System;
using System.Collections.Generic;

namespace Tetsuverse.Tcg.Combat
{
    // Classificação de Tipos de Cartas Oficiais (Seção 2)
    public enum CardType
    {
        Avatar,
        Guardian,
        Equipment,
        Energy,
        Terrain,
        Auxiliary
    }

    public enum Profession
    {
        None, Heros, Blacksmiths, Assassins, Tricksters, Weaponsmiths, Teachers, Artists
    }

    public enum Blessing
    {
        None, Fire, Water, Ice, Poison, Wind, Electricity, Vacuum, Light, Earth, Wood, Mineral, Illusion
    }

    public enum GuardianPath
    {
        None, Dragon, Triton, Pegasus, Oroboros, Phoenix, Fenrir, Raiju, Leviathan, Behemoth, Yggdrasil, Golem, Kitsune
    }

    [Flags]
    public enum ArrowDirection
    {
        None = 0,
        Left = 1 << 0,
        Right = 1 << 1,
        Both = Left | Right
    }

    [Serializable]
    public class TcgCardData
    {
        public string cardId;
        public string cardName;
        public CardType cardType;
        public int meritLevel;
        public bool isLimited;

        // Atributos de Base (Originais da carta, nunca mudam)
        public int baseAttack;
        public int baseDefense;
        public int baseVelocity;
        public ArrowDirection arrows;

        public Profession profession;
        public Blessing blessing;
        public GuardianPath guardianPath;

        // SISTEMA ANTI-ENGESSAMENTO E DINÂMICO
        public List<CardEffectData> effects = new List<CardEffectData>();

        // Listas dinâmicas de acoplamento (O segredo dos status flutuantes)
        public List<TcgCardData> attachedEquipments = new List<TcgCardData>();
        public List<TemporaryModifier> temporaryModifiers = new List<TemporaryModifier>();

        // PROPRIEDADES CALCULADAS: Sempre calculam o valor real no frame atual
        public int CurrentAttack
        {
            get
            {
                int total = baseAttack;
                // 1. Soma bônus de cartas auxiliares/equipamentos vinculados nos slots de suporte
                foreach (var eq in attachedEquipments) total += eq.baseAttack;
                // 2. Soma modificadores temporários de feitiços ativos
                foreach (var mod in temporaryModifiers) total += mod.attackBonus;
                return total;
            }
        }

        public int CurrentDefense
        {
            get
            {
                int total = baseDefense;
                foreach (var eq in attachedEquipments) total += eq.baseDefense;
                foreach (var mod in temporaryModifiers) total += mod.defenseBonus;
                return total;
            }
        }

        public int CurrentVelocity
        {
            get
            {
                int total = baseVelocity;
                foreach (var eq in attachedEquipments) total += eq.baseVelocity;
                foreach (var mod in temporaryModifiers) total += mod.velocityBonus;
                return total;
            }
        }

        public TcgCardData()
        {
            cardId = string.Empty;
            cardName = string.Empty;
        }

        /// <summary>
        /// Remove um equipamento acoplado. Os status recalculam automaticamente!
        /// </summary>
        public bool DetachEquipment(string equipmentId)
        {
            var eq = attachedEquipments.Find(e => e.cardId == equipmentId);
            if (eq != null)
            {
                attachedEquipments.Remove(eq);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Limpa modificadores temporários que expiraram no fim do turno.
        /// </summary>
        public void CleanExpiredModifiers()
        {
            temporaryModifiers.RemoveAll(mod => mod.isExpired);
        }
    }

    [Serializable]
    public class CardEffectData
    {
        public string effectId;
        public string triggerCondition;
        public int effectValue;
        public string description;
    }

    [Serializable]
    public class TemporaryModifier
    {
        public string sourceCardId; // Quem gerou o bônus (ex: ID de uma mágica ou habilidade)
        public int attackBonus;
        public int defenseBonus;
        public int velocityBonus;
        public bool isExpired; // Setado como true no EndStep para ser limpo automaticamente

        public TemporaryModifier(string sourceId, int atk, int def, int vel)
        {
            sourceCardId = sourceId;
            attackBonus = atk;
            defenseBonus = def;
            velocityBonus = vel;
            isExpired = false;
        }
    }
}
