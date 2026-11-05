using System.Collections.Generic;
using Tetsuverse.Gacha; // Importa o motor comercial de forma isolada

namespace Tetsuverse.Tcg.Combat
{
    // O modificador 'partial' permite estender a classe original sem mexer no arquivo antigo
    public partial class TcgDeckBuilder
    {
        public bool ValidateInventoryPossession(List<TcgCardData> cardsInDeck, InventoryManager playerInventory, out List<string> ownershipErrors)
        {
            ownershipErrors = new List<string>();

            if (playerInventory == null)
            {
                ownershipErrors.Add("Erro de Sistema: Inventário do jogador não foi carregado.");
                return false;
            }

            if (cardsInDeck == null || cardsInDeck.Count == 0)
            {
                ownershipErrors.Add("O deck está vazio.");
                return false;
            }

            // 1. Conta as cópias que o jogador quer usar no deck
            Dictionary<string, int> deckCopiesCount = new Dictionary<string, int>();
            foreach (var card in cardsInDeck)
            {
                if (string.IsNullOrEmpty(card.cardId)) continue;

                if (deckCopiesCount.ContainsKey(card.cardId))
                    deckCopiesCount[card.cardId]++;
                else
                    deckCopiesCount[card.cardId] = 1;
            }

            // 2. Compara com o inventário genérico do White Label
            foreach (var kvp in deckCopiesCount)
            {
                string idDoCard = kvp.Key;
                int copiasNoDeck = kvp.Value;

                InventoryItem itemNoInventario = playerInventory.GetItem(idDoCard);

                if (itemNoInventario == null)
                {
                    string cardName = cardsInDeck.Find(c => c.cardId == idDoCard)?.cardName ?? "Card Desconhecido";
                    ownershipErrors.Add($"Bloqueio de Coleção: Você não possui a carta '{cardName}' (ID: {idDoCard}) em sua conta.");
                    continue;
                }

                if (copiasNoDeck > itemNoInventario.quantity)
                {
                    ownershipErrors.Add($"Bloqueio de Coleção: O card '{itemNoInventario.name}' possui {copiasNoDeck} cópias no deck, mas você só coletou {itemNoInventario.quantity} no Gacha.");
                }
            }

            return ownershipErrors.Count == 0;
        }
    }
}
