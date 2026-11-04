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
        Auxiliary // Mágicas/Armadilhas de suporte rápido
    }

    // Profissões dos Avatares (Seção 2)
    public enum Profession
    {
        None, Heros, Blacksmiths, Assassins, Tricksters, Weaponsmiths, Teachers, Artists
    }

    // Bênçãos Elementais dos Avatares (Seção 2)
    public enum Blessing
    {
        None, Fire, Water, Ice, Poison, Wind, Electricity, Vacuum, Light, Earth, Wood, Mineral, Illusion
    }

    // Caminhos Elementais dos Guardiões (Seção 2)
    public enum GuardianPath
    {
        None, Dragon, Triton, Pegasus, Oroboros, Phoenix, Fenrir, Raiju, Leviathan, Behemoth, Yggdrasil, Golem, Kitsune
    }

    // Setas Direcionais dos Avatares para o Combate por Carrossel (Seção 2 e 5)
    [Flags] // Permite combinar direções (ex: Esquerda e Direita ao mesmo tempo)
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
        public int meritLevel; // Sistema de Méritos/Raridade de 1 a 5 (Seção 7)
        public bool isLimited; // Regra de Deckbuilding: máx 1 cópia se true (Seção 3)

        // Atributos de Combate (Avatares / Guardiões)
        public int baseAttack;
        public int baseDefense;
        public int baseVelocity; // Crucial para resolução de correntes síncronas (Seção 6)
        public ArrowDirection arrows;

        // Classificações Específicas
        public Profession profession;
        public Blessing blessing;
        public GuardianPath guardianPath;

        // O SEGREDO ANTI-ENGESSAMENTO: Lista de Efeitos/Habilidades da Carta
        // Cada efeito terá uma ID de gatilho (Ex: "ModificarLimiteEnergia", "InvocacaoEspecial")
        public List<CardEffectData> effects = new List<CardEffectData>();

        public TcgCardData()
        {
            cardId = string.Empty;
            cardName = string.Empty;
        }
    }

    [Serializable]
    public class CardEffectData
    {
        public string effectId;       // Ex: "triple_energy_drop", "summon_trigger"
        public string triggerCondition; // Ex: "OnPlay", "OnAnotherCardPlayed", "ModifyMaxEnergyPerTurn"
        public int effectValue;        // Caso o efeito precise passar um número (ex: alterar limite para 3)
        public string description;     // Texto explicativo para o jogador
    }
}
