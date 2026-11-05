using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgCardDatabase
    {
        private readonly Dictionary<string, TcgCardData> _cardCatalog = new Dictionary<string, TcgCardData>();

        /// <summary>
        /// Carrega o catálogo completo de cartas a partir de uma string JSON (Compatível com arquivos locais ou PlayFab).
        /// </summary>
        public void LoadCatalogFromJson(string jsonText)
        {
            if (string.IsNullOrEmpty(jsonText)) return;

            try
            {
                // Burlamos a limitação de arrays do JsonUtility usando um wrapper simples
                string wrappedJson = "{\"cards\":" + jsonText + "}";
                CardListWrapper wrapper = JsonUtility.FromJson<CardListWrapper>(wrappedJson);

                _cardCatalog.Clear();
                foreach (var card in wrapper.cards)
                {
                    if (!string.IsNullOrEmpty(card.cardId))
                    {
                        _cardCatalog[card.cardId] = card;
                    }
                }
                Debug.Log($"[Database] Catálogo carregado com sucesso! {_cardCatalog.Count} cartas prontas para uso.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Database] Erro ao processar o JSON do catálogo: {ex.Message}");
            }
        }

        /// <summary>
        /// Retorna uma cópia nova de uma carta com base no seu ID (Garante que modificadores de um jogo não afetem o catálogo).
        /// </summary>
        public TcgCardData GetCardClone(string cardId)
        {
            if (_cardCatalog.TryGetValue(cardId, out TcgCardData original))
            {
                // Clonagem simples via serialização JSON nativa para evitar referências cruzadas em memória
                string json = JsonUtility.ToJson(original);
                return JsonUtility.FromJson<TcgCardData>(json);
            }
            Debug.LogWarning($"[Database] Card com ID '{cardId}' não foi encontrado no catálogo.");
            return null;
        }

        [Serializable]
        private class CardListWrapper
        {
            public List<TcgCardData> cards;
        }
    }
}
