using System;
using System.Collections.Generic;
using System.Linq;
using Tetsuverse.Gacha;

namespace Tetsuverse.Tcg.Combat
{
    [Serializable]
    public class SavedDeck
    {
        public string deckName;
        public List<string> cardIds = new List<string>();
        public bool isValidForBattle; // Controla se o deck pode ser escolhido para o PvP
    }

    public class TcgDeckManager
    {
        private readonly List<SavedDeck> _savedDecks = new List<SavedDeck>();
        private readonly TcgCardDatabase _database;
        private readonly InventoryManager _playerInventory;

        public TcgDeckManager(TcgCardDatabase database, InventoryManager playerInventory)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
            _playerInventory = playerInventory ?? throw new ArgumentNullException(nameof(playerInventory));
        }

        /// <summary>
        /// Filtra o catálogo global de cartas com base em todas as restrições inseridas na interface do menu.
        /// </summary>
        public List<TcgCardData> FilterCatalog(
            List<TcgCardData> allCards,
            string searchName,
            Rarity? filterRarity,
            CardType? filterType,
            Blessing? filterBlessing,
            Profession? filterProfession,
            GuardianPath? filterPath,
            bool onlyOwned)
        {
            return allCards.Where(card =>
            {
                // 1. Filtro por Nome (Mínimo de 2 caracteres - Regra de Input)
                if (!string.IsNullOrEmpty(searchName) && searchName.Length >= 2)
                {
                    if (!card.cardName.Contains(searchName, StringComparison.OrdinalIgnoreCase)) return false;
                }

                // 2. Filtros de Atributos Específicos
                if (filterRarity.HasValue && (Rarity)card.meritLevel != filterRarity.Value) return false;
                if (filterType.HasValue && card.cardType != filterType.Value) return false;
                if (filterBlessing.HasValue && card.blessing != filterBlessing.Value) return false;
                if (filterProfession.HasValue && card.profession != filterProfession.Value) return false;
                if (filterPath.HasValue && card.guardianPath != filterPath.Value) return false;

                // 3. Checkbox: Filtrar apenas cartas que o jogador possui na conta do White Label
                if (onlyOwned)
                {
                    InventoryItem ownedItem = _playerInventory.GetItem(card.cardId);
                    if (ownedItem == null || ownedItem.quantity <= 0) return false;
                }

                return true;
            }).ToList();
        }

        /// <summary>
        /// Tenta salvar um deck. Se ele quebrar as regras de construção ou de inventário,
        /// ele ainda salva como "Desejado", mas emite o aviso e o bloqueia para batalhas.
        /// </summary>
        public bool SaveDeck(string name, List<TcgCardData> cardsInDeck, Dictionary<string, CardRestriction> metaRestrictions, out string warningMessage)
        {
            warningMessage = string.Empty;
            
            SavedDeck newDeck = new SavedDeck { deckName = name };
            foreach (var c in cardsInDeck) newDeck.cardIds.Add(c.cardId);

            // Instancia o validador duplo (Regras do Jogo + Posse do Inventário)
            TcgDeckBuilder builder = new TcgDeckBuilder();
            
            bool passesRules = builder.ValidateDeck(cardsInDeck, metaRestrictions, out List<string> ruleErrors);
            bool passesOwnership = builder.ValidateInventoryPossession(cardsInDeck, _playerInventory, out List<string> ownershipErrors);

            if (passesRules && passesOwnership)
            {
                newDeck.isValidForBattle = true;
                _savedDecks.Add(newDeck);
                return true; // Deck perfeito e pronto para o combate!
            }
            else
            {
                // REGRA SOLICITADA: O deck falhou nas regras ou o jogador não tem as cartas, mas ele pode salvar mesmo assim!
                newDeck.isValidForBattle = false;
                _savedDecks.Add(newDeck);

                warningMessage = $"[Aviso] O deck '{name}' foi salvo na sua lista de desejos, mas está INVÁLIDO para batalhas pelos seguintes motivos:\n";
                foreach (var err in ruleErrors) warningMessage += $"- {err}\n";
                foreach (var err in ownershipErrors) warningMessage += $"- {err}\n";

                return false; // Retorna falso para avisar o Front-end para disparar o Pop-up de confirmação na UI
            }
        }

        public List<SavedDeck> GetSavedDecks() => _savedDecks;
    }
}
