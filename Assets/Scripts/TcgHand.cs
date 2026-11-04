using System;
using System.Collections.Generic;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgHand
    {
        private const int MaxHandLimitAtEndStep = 5; // Regra Oficial (Seção 3)
        private readonly List<TcgCardData> _cards;

        // Eventos reativos para a UI 3D atualizar as cartas flutuantes na tela
        public event Action<List<TcgCardData>> OnHandUpdated;
        public event Action<TcgCardData> OnCardDiscarded;

        public IReadOnlyList<TcgCardData> Cards => _cards;
        public int Count => _cards.Count;

        public TcgHand()
        {
            _cards = new List<TcgCardData>();
        }

        /// <summary>
        /// Adiciona uma carta à mão do jogador (geralmente chamada na DrawPhase ou por efeitos).
        /// </summary>
        public void AddCard(TcgCardData card)
        {
            if (card == null) return;

            _cards.Add(card);
            OnHandUpdated?.Invoke(new List<TcgCardData>(_cards));
        }

        /// <summary>
        /// Remove uma carta específica da mão quando ela é jogada em campo.
        /// </summary>
        public bool RemoveCard(string cardId)
        {
            if (string.IsNullOrEmpty(cardId)) return false;

            TcgCardData cardToRemove = _cards.Find(c => c.cardId == cardId);
            if (cardToRemove != null)
            {
                _cards.Remove(cardToRemove);
                OnHandUpdated?.Invoke(new List<TcgCardData>(_cards));
                return true;
            }

            return false;
        }

        /// <summary>
        /// Verifica se a mão do jogador excede o limite permitido de 5 cartas para o final do turno.
        /// </summary>
        public bool NeedsToDiscardAtEnd()
        {
            return _cards.Count > MaxHandLimitAtEndStep;
        }

        /// <summary>
        /// Força o descarte de uma carta específica da mão para o cemitério para cumprir a regra de limite.
        /// </summary>
        public bool DiscardCard(string cardId)
        {
            if (string.IsNullOrEmpty(cardId)) return false;

            TcgCardData cardToDiscard = _cards.Find(c => c.cardId == cardId);
            if (cardToDiscard != null)
            {
                _cards.Remove(cardToDiscard);
                
                // Dispara notificações para efeitos de cartas que ativam "ao descartar" e atualiza a UI
                OnCardDiscarded?.Invoke(cardToDiscard);
                OnHandUpdated?.Invoke(new List<TcgCardData>(_cards));
                
                UnityEngine.Debug.Log($"[Mão] Card '{cardToDiscard.cardName}' descartado para cumprir o limite de mão.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// Remove e retorna uma carta da mão pelo seu índice (útil para sistemas de seleção visual).
        /// </summary>
        public TcgCardData RemoveCardAt(int index)
        {
            if (index < 0 || index >= _cards.Count) return null;

            TcgCardData card = _cards[index];
            _cards.RemoveAt(index);
            OnHandUpdated?.Invoke(new List<TcgCardData>(_cards));
            return card;
        }

        /// <summary>
        /// Limpa completamente as cartas da mão.
        /// </summary>
        public void ClearHand()
        {
            _cards.Clear();
            OnHandUpdated?.Invoke(new List<TcgCardData>(_cards));
        }
    }
}
