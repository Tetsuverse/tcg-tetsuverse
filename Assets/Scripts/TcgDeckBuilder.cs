using System;
using System.Collections.Generic;

namespace Tetsuverse.Tcg.Combat
{
    public enum CardRestriction
    {
        Allowed,        // Permitida: Máximo de 3 cópias
        SemiLimited,    // Semi-Limitada: Máximo de 2 cópias
        Limited,        // Limitada: Apenas 1 cópia
        Banned          // Banida: Proibida (0 cópias)
    }

    public partial class TcgDeckBuilder
    {
        private const int MinDeckSize = 40; 
        private const int MaxDeckSize = 60;

        public bool ValidateDeck(List<TcgCardData> cardsInDeck, Dictionary<string, CardRestriction> formatRestrictions, out List<string> outErrors)
        {
            outErrors = new List<string>();

            if (cardsInDeck == null)
            {
                outErrors.Add("A lista de cartas do deck está nula.");
                return false;
            }

            // 1. Validação de Tamanho do Deck
            int totalCards = cardsInDeck.Count;
            if (totalCards < MinDeckSize || totalCards > MaxDeckSize)
            {
                outErrors.Add($"Tamanho de deck inválido! O deck possui {totalCards} cartas, mas o regulamento exige entre {MinDeckSize} e {MaxDeckSize} cartas.");
            }

            // Dicionário auxiliar para contar a quantidade de cópias de cada carta dentro deste deck
            Dictionary<string, int> cardCopiesCount = new Dictionary<string, int>();

            foreach (var card in cardsInDeck)
            {
                if (string.IsNullOrEmpty(card.cardId)) continue;

                if (cardCopiesCount.ContainsKey(card.cardId))
                {
                    cardCopiesCount[card.cardId]++;
                }
                else
                {
                    cardCopiesCount[card.cardId] = 1;
                }
            }

            // 2. Validação de Regras de Cópias e Restrições (Banidas, Limitadas e Energias Ilimitadas)
            foreach (var cardEntry in cardCopiesCount)
            {
                string cardId = cardEntry.Key;
                int copies = cardEntry.Value;

                // Busca o objeto original da carta para checar o Tipo e o Nome
                TcgCardData originalCard = cardsInDeck.Find(c => c.cardId == cardId);
                string cardName = originalCard?.cardName ?? "Card Desconhecido";

                // REGRA DE OURO DAS ENERGIAS ILIMITADAS:
                // Se a carta for do tipo Energia, ela ignora completamente os limites de cópias do deck!
                if (originalCard != null && originalCard.cardType == CardType.Energy)
                {
                    continue; // Pula para a próxima carta da lista sem validar quantidade
                }

                // Verifica se há alguma restrição de Meta/Banidas (Banned/Limited) vinda do servidor
                CardRestriction restriction = CardRestriction.Allowed;
                if (formatRestrictions != null && formatRestrictions.ContainsKey(cardId))
                {
                    restriction = formatRestrictions[cardId];
                }

                switch (restriction)
                {
                    case CardRestriction.Banned:
                        outErrors.Add($"Erro de Deckbuilding: O card '{cardName}' (ID: {cardId}) está BANIDO e não pode ser usado no baralho.");
                        break;

                    case CardRestriction.Limited:
                        if (copies > 1)
                        {
                            outErrors.Add($"Erro de Deckbuilding: O card '{cardName}' (ID: {cardId}) está LIMITADO a apenas 1 cópia, mas o deck possui {copies}.");
                        }
                        break;

                    case CardRestriction.SemiLimited:
                        if (copies > 2)
                        {
                            outErrors.Add($"Erro de Deckbuilding: O card '{cardName}' (ID: {cardId}) está SEMI-LIMITADO a no máximo 2 cópias, mas o deck possui {copies}.");
                        }
                        break;

                    case CardRestriction.Allowed:
                        if (copies > 3)
                        {
                            outErrors.Add($"Erro de Deckbuilding: O card '{cardName}' (ID: {cardId}) excede o limite padrão de 3 cópias por deck. Total no deck: {copies}.");
                        }
                        break;
                }
            }

            return outErrors.Count == 0;
        }
    }
}
