using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgCombatManager
    {
        // Engrenagens do Duelo
        private readonly TcgTurnSystem _turnSystem;
        private readonly TcgPlayerField _playerField;
        private readonly TcgHand _playerHand;
        private readonly TcgDeck _playerDeck;

        // Condições de Vitória e Pontuação (Seção 7)
        private int _playerMeritPoints;
        private int _opponentMeritPoints;
        private const int WinConditionMeritPoints = 20;
        private bool _isGameOver;

        // Eventos para o Front-end 3D reagir ao andamento da partida
        public event Action<int, int> OnScoreChanged;
        public event Action<string> OnGameOver;

        public TcgTurnSystem TurnSystem => _turnSystem;
        public TcgPlayerField PlayerField => _playerField;
        public TcgHand PlayerHand => _playerHand;
        public TcgDeck PlayerDeck => _playerDeck;
        public bool IsGameOver => _isGameOver;

        public TcgCombatManager()
        {
            _turnSystem = new TcgTurnSystem();
            _playerField = new TcgPlayerField();
            _playerHand = new TcgHand();
            _playerDeck = new TcgDeck();
            
            _playerMeritPoints = 0;
            _opponentMeritPoints = 0;
            _isGameOver = false;

            // Inscreve o gerenciador no carrossel de fases para automações
            _turnSystem.OnPhaseChanged += HandlePhaseChanged;
        }

        /// <summary>
        /// Prepara o início de um duelo oficial, embaralhando o deck e comprando a mão inicial de 5 cartas.
        /// </summary>
        public void StartDuel(List<TcgCardData> startingDeck)
        {
            _isGameOver = false;
            _playerMeritPoints = 0;
            _opponentMeritPoints = 0;

            // 1. Inicializa e embaralha o deck do jogador
            _playerDeck.InitializeDeck(startingDeck);
            _playerDeck.Shuffle();

            // 2. Compra a Mão Inicial de 5 Cartas (Seção 3 - Regra de Setup)
            for (int i = 0; i < 5; i++)
            {
                if (_playerDeck.DrawCard(out TcgCardData card))
                {
                    _playerHand.AddCard(card);
                }
            }

            // 3. Dá o pontapé inicial nas fases de jogo
            _turnSystem.InitializeGame(playerStarts: true);
            OnScoreChanged?.Invoke(_playerMeritPoints, _opponentMeritPoints);
        }

        /// <summary>
        /// Controla as automações que acontecem assim que o jogo entra em cada fase.
        /// </summary>
        private void HandlePhaseChanged(TcgPhase currentPhase, bool isPlayerTurn)
        {
            if (_isGameOver) return;

            if (isPlayerTurn)
            {
                switch (currentPhase)
                {
                    case TcgPhase.DrawPhase:
                        Debug.Log("<color=green>[Maestro] Executando Fase de Saque automática...</color>");
                        ExecuteDrawStep();
                        break;

                    case TcgPhase.MainPhase1:
                        // Reseta contadores de energia e invocação padrão do turno (Seção 3)
                        _playerField.ResetTurnCounters();
                        break;

                    case TcgPhase.EndStep:
                        Debug.Log("<color=green>[Maestro] Analisando regras de encerramento de turno...</color>");
                        CheckEndTurnRules();
                        break;
                }
            }
        }

        /// <summary>
        /// Realiza o saque obrigatório da rodada. Se falhar por falta de cartas, aplica Deck Out.
        /// </summary>
        private void ExecuteDrawStep()
        {
            if (_playerDeck.DrawCard(out TcgCardData drawnCard))
            {
                _playerHand.AddCard(drawnCard);
                Debug.Log($"[Maestro] Você sacou o card: '{drawnCard.cardName}'. Avançando para Main Phase 1.");
                _turnSystem.AdvancePhase(); // Avança automaticamente após o saque de sucesso
            }
            else
            {
                // Regra de Derrota por falta de cartas (Deck Out)
                DeclareWinner(isPlayerVictory: false, "Oponente venceu por Deck Out (Seu baralho ficou vazio!).");
            }
        }

        /// <summary>
        /// Valida a regra de descarte obrigatório antes de permitir que o turno mude.
        /// </summary>
        private void CheckEndTurnRules()
        {
            // Se tiver mais de 5 cartas na mão, trava a passagem de turno (Seção 3)
            if (_playerHand.NeedsToDiscardAtEnd())
            {
                Debug.LogWarning($"[Regra de Mão] Você possui {_playerHand.Count} cartas. Descarte até ter 5 para encerrar o turno.");
                return;
            }

            // Se estiver tudo correto, passa a prioridade automaticamente
            _turnSystem.AdvancePhase();
        }

        /// <summary>
        /// Força o descarte de uma carta para liberar a trava do EndStep se necessário.
        /// </summary>
        public void PlayerDiscardsForLimit(string cardId)
        {
            if (_turnSystem.CurrentPhase != TcgPhase.EndStep) return;

            if (_playerHand.DiscardCard(cardId))
            {
                // Após o descarte, reavalia se a trava de encerramento pode ser liberada
                CheckEndTurnRules();
            }
        }

        /// <summary>
        /// Adiciona Pontos de Mérito ao jogador. Se atingir 20, declara a vitória imediata (Seção 7).
        /// </summary>
        public void RewardMeritPoints(int amount, bool isForPlayer)
        {
            if (_isGameOver) return;

            if (isForPlayer)
            {
                _playerMeritPoints = checked(_playerMeritPoints + amount);
                if (_playerMeritPoints >= WinConditionMeritPoints)
                {
                    DeclareWinner(isPlayerVictory: true, "Você conquistou 20 Pontos de Mérito e alcançou a Glória!");
                }
            }
            else
            {
                _opponentMeritPoints = checked(_opponentMeritPoints + amount);
                if (_opponentMeritPoints >= WinConditionMeritPoints)
                {
                    DeclareWinner(isPlayerVictory: false, "O Oponente conquistou 20 Pontos de Mérito primeiro.");
                }
            }

            OnScoreChanged?.Invoke(_playerMeritPoints, _opponentMeritPoints);
        }

        private void DeclareWinner(bool isPlayerVictory, string reason)
        {
            _isGameOver = true;
            string winnerMessage = isPlayerVictory ? $"VIOTÓRIA! {reason}" : $"DERROTA! {reason}";
            Debug.Log($"<color=red><b>[FIM DE DUELO] {winnerMessage}</b></color>");
            OnGameOver?.Invoke(winnerMessage);
        }
    }
}
