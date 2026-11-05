using System;
using System.Collections.Generic;
using Tetsuverse.Gacha;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgGachaDupeSystem
    {
        private readonly InventoryManager _inventory;
        private readonly WalletManager _wallet;

        // IDs das moedas de sucata baseadas na raridade da carta de descarte
        public const string CommonDustId = "Dust_Common";
        public const string RareDustId = "Dust_Rare";
        public const string EpicDustId = "Dust_Epic";
        public const string LegendaryDustId = "Dust_Legendary";

        public TcgGachaDupeSystem(InventoryManager inventory, WalletManager wallet)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        }

        /// <summary>
        /// Processa a carta ganha no Gacha do motor White Label. 
        /// Se o jogador já possuir 3 cópias, ela barra o acúmulo e converte em moeda especial de loja automaticamente.
        /// </summary>
        public bool ProcessGachaDropWithDupeRule(TcgCardData droppedCard, out string feedbackMessage)
        {
            feedbackMessage = string.Empty;
            InventoryItem currentStack = _inventory.GetItem(droppedCard.cardId);

            // Se o jogador já possui o limite de 3 cópias oficiais no inventário
            if (currentStack != null && currentStack.quantity >= 3)
            {
                string dustId = GetDustIdByRarity(droppedCard.meritLevel);
                int dustReward = droppedCard.meritLevel * 10; // Ex: Comum dá 10 moedas, Lenda dá 50 moedas

                // Alimenta a carteira com a moeda de estilhaço correspondente
                _wallet.AddCurrency(dustId, dustReward);

                feedbackMessage = $"[REPETIDA!] Você já possui 3 cópias de '{droppedCard.cardName}'. O card foi convertido automaticamente em +{dustReward} Estilhaços Especiais ({dustId}) para usar na Loja Sazonal!";
                return false; // Retorna falso para avisar o Front-end para renderizar o efeito visual da carta "se desfazendo" em poeira
            }

            // Caso ele tenha menos de 3, adiciona normalmente ao inventário do White Label
            _inventory.AddItem(droppedCard.cardId, droppedCard.cardName, (Rarity)droppedCard.meritLevel, (ItemType)droppedCard.cardType, 1);
            feedbackMessage = $"[NOVO CARD!] '{droppedCard.cardName}' foi adicionado à sua coleção!";
            return true;
        }

        /// <summary>
        /// Sistema de Câmbio de Economia: Permite converter moedas de baixo nível para alto nível (Crescente - exige um número expressivo),
        /// ou fragmentar moedas de alto nível em muitas moedas de baixo nível (Decrescente).
        /// </summary>
        public bool ConvertCurrencies(string sourceDustId, string targetDustId, int amountToSpend)
        {
            if (!_wallet.HasEnough(sourceDustId, amountToSpend)) return false;

            int exchangeRate = 1;
            
            // Lógica Crescente (Upgrade de Moeda: Exige muita poeira baixa para 1 alta)
            if (sourceDustId == CommonDustId && targetDustId == RareDustId) exchangeRate = 10; // 10 Comuns = 1 Rara
            else if (sourceDustId == RareDustId && targetDustId == EpicDustId) exchangeRate = 10;
            else if (sourceDustId == EpicDustId && targetDustId == LegendaryDustId) exchangeRate = 10;
            
            // Lógica Decrescente (Downgrade de Moeda: 1 alta vira muitas baixas)
            else if (sourceDustId == LegendaryDustId && targetDustId == EpicDustId) exchangeRate = 1; // 1 Lendária gera 5 Épicas (Valor inverso)
            
            // Executa a transação financeira caso cadastrado o par de troca
            if (sourceDustId == LegendaryDustId && targetDustId == EpicDustId)
            {
                // Exemplo Decrescente: 1 Lendária vira 5 Épicas
                if (_wallet.SpendCurrency(sourceDustId, amountToSpend))
                {
                    _wallet.AddCurrency(targetDustId, amountToSpend * 5);
                    return true;
                }
            }
            else
            {
                // Exemplo Crescente: Precisa de múltiplos do exchangeRate
                if (amountToSpend % exchangeRate != 0) return false;
                
                if (_wallet.SpendCurrency(sourceDustId, amountToSpend))
                {
                    int genericGain = amountToSpend / exchangeRate;
                    _wallet.AddCurrency(targetDustId, genericGain);
                    return true;
                }
            }

            return false;
        }

        private string GetDustIdByRarity(int meritLevel)
        {
            return meritLevel switch
            {
                1 => CommonDustId,
                2 => RareDustId,
                3 => EpicDustId,
                _ => LegendaryDustId,
            };
        }
    }
}
