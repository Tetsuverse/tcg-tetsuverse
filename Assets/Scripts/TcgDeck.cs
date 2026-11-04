using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgDeck
    {
        private readonly List<TcgCardData> _cards;
        private readonly System.Random _random;

        // Eventos para avisar a UI 3D do jogo (Ex: mostrar o deck diminuindo visualmente)
        public event Action<int> OnDeckCountChanged;
        public event Action OnDeckEmpty;

        public int Count => _cards.Count;

        public TcgDeck()
        {
            _cards = new List<TcgCardData>();
            _random = new System.Random();
        }

        /// <summary>
        /// Inicializa o deck da partida com uma lista de cartas pré-validada pelo TcgDeckBuilder.
        /// </summary>
        public void InitializeDeck(List<TcgCardData> validatedCards)
        {
            if (validatedCards == null) return;

            _cards.Clear();
            _cards.AddRange(validatedCards);
            
            OnDeckCountChanged?.Invoke(_cards.Count);
            Debug.Log($"[Deck] Baralho inicializado com {_cards.Count} cartas para o duelo.");
        }

        /// <summary>
        /// Embaralha as cartas usando o algoritmo clássico de Fisher-Yates (Alta performance).
        /// </summary>
        public void Shuffle()
        {
            int n = _cards.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                TcgCardData value = _cards[k];
                _cards[k] = _cards[n];
                _cards[n] = value;
            }
            Debug.Log("[Deck] O baralho foi embaralhado.");
        }

        /// <summary>
        /// Tenta remover e retornar a carta do topo do deck (Saque).
        /// </summary>
        /// <param name="outCard">A carta sacada do topo.</param>
        /// <returns>Retorna FALSE se o deck estiver vazio (Condição de derrota por Deck Out).</returns>
        public bool DrawCard(out TcgCardData outCard)
        {
            if (_cards.Count == 0)
            {
                outCard = null;
                OnDeckEmpty?.Invoke();
                Debug.LogWarning("[Deck] ATENÇÃO: Tentativa de saque em um deck vazio! Fim de jogo por Deck Out.");
                return false; // O jogo vai ler esse 'false' e declarar a derrota do jogador
            }

            // Pega a carta do topo (último item da lista)
            int topIndex = _cards.Count - 1;
            outCard = _cards[topIndex];
            _cards.RemoveAt(topIndex);

            OnDeckCountChanged?.Invoke(_cards.Count);
            return true;
        }

        /// <summary>
        /// Permite que efeitos de cartas olhem as X cartas do topo do deck sem sacá-las (Mecânica de Vidência).
        /// </summary>
        public List<TcgCardData> PeekTopCards(int count)
        {
            List<TcgCardData> peekedList = new List<TcgCardData>();
            int actualCount = Math.Min(count, _cards.Count);

            for (int i = 0; i < actualCount; i++)
            {
                peekedList.Add(_cards[_cards.Count - 1 - i]);
            }

            return peekedList;
        }
    }
}
