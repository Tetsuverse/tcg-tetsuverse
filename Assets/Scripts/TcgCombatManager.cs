using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public partial class TcgCombatManager
    {
        private readonly TcgTurnSystem _turnSystem;
        private readonly TcgPlayerField _playerField;
        private readonly TcgHand _playerHand;
        private readonly TcgDeck _playerDeck;
        private readonly TcgGraveyard _graveyard;
        private readonly TcgEnergyPool _energyPool;

        private int _playerMeritPoints;
        private int _opponentMeritPoints;
        private const int WinConditionMeritPoints = 20;
        private bool _isGameOver;

        public event Action<int, int> OnScoreChanged;
        public event Action<string> OnGameOver;

        public TcgTurnSystem TurnSystem => _turnSystem;
        public TcgPlayerField PlayerField => _playerField;
        public TcgHand PlayerHand => _playerHand;
        public TcgDeck PlayerDeck => _playerDeck;
        public TcgGraveyard Graveyard => _graveyard;
        public TcgEnergyPool EnergyPool => _energyPool;
        public bool IsGameOver => _isGameOver;

        public TcgCombatManager()
        {
            _turnSystem = new TcgTurnSystem();
            _playerField = new TcgPlayerField();
            _playerHand = new TcgHand();
            _playerDeck = new TcgDeck();
            _graveyard = new TcgGraveyard();
            _energyPool = new TcgEnergyPool();

            _playerMeritPoints = 0;
            _opponentMeritPoints = 0;
            _isGameOver = false;

            _turnSystem.OnPhaseChanged += HandlePhaseChanged;
        }

        public void StartDuel(List<TcgCardData> startingDeck)
        {
            _isGameOver = false;
            _playerMeritPoints = 0;
            _opponentMeritPoints = 0;

            _playerDeck.InitializeDeck(startingDeck);
            _playerDeck.Shuffle();
            _playerHand.ClearHand();
            _graveyard.ClearGraveyard();
            _energyPool.RefreshAllEnergies();

            for (int i = 0; i < 5; i++)
            {
                if (_playerDeck.DrawCard(out TcgCardData card))
                    _playerHand.AddCard(card);
            }

            _turnSystem.InitializeGame(playerStarts: true);
            OnScoreChanged?.Invoke(_playerMeritPoints, _opponentMeritPoints);
        }

        /// <summary>
        /// REFINAMENTO (Pergunta 1): Valida e cobra o custo necessário para ativar uma habilidade ou ação de carta.
        /// Suporta cobrança de energia, sacrifício de cards da mão ou descarte do deck.
        /// </summary>
        public bool ValidateAndPayCost(string costType, Blessing element, int amount, string specificCardId = "")
        {
            switch (costType)
            {
                case "Energy":
                    // Consome o combustível elemental do EnergyPool que programamos
                    return _energyPool.SpendEnergy(element, amount);

                case "HandSacrifice":
                    // Exige que o jogador descarte cartas da própria mão como tributo
                    if (_playerHand.Count >= amount)
                    {
                        // Remove por ID simplificado ou remove as primeiras X cartas para o teste
                        for (int i = 0; i < amount; i++)
                        {
                            TcgCardData discard = _playerHand.RemoveCardAt(0);
                            _graveyard.SendToGraveyard(discard);
                        }
                        return true;
                    }
                    return false;

                case "GraveyardBan":
                    // Exige exilar/remover cartas do cemitério como recurso
                    if (_graveyard.Count >= amount)
                    {
                        for (int i = 0; i < amount; i++) _graveyard.PopTopCard(); // Remove do cemitério
                        return true;
                    }
                    return false;

                default:
                    return true; // Sem custo atrelado
            }
        }

        private void HandlePhaseChanged(TcgPhase currentPhase, bool isPlayerTurn)
        {
            if (_isGameOver) return;

            if (isPlayerTurn)
            {
                switch (currentPhase)
                {
                    case TcgPhase.DrawPhase:
                        ExecuteDrawStep();
                        break;

                    case TcgPhase.MainPhase1:
                        _playerField.ResetTurnCounters();
                        // Regra de Ouro (Seção 3): Energias desviram ao início da sua rodada
                        _energyPool.RefreshAllEnergies();
                        break;

                    case TcgPhase.EndStep:
                        CheckEndTurnRules();
                        break;
                }
            }
        }

        private void ExecuteDrawStep()
        {
            if (_playerDeck.DrawCard(out TcgCardData drawnCard))
            {
                _playerHand.AddCard(drawnCard);
                _turnSystem.AdvancePhase();
            }
            else
            {
                DeclareWinner(isPlayerVictory: false, "Oponente venceu por Deck Out.");
            }
        }

        private void CheckEndTurnRules()
        {
            if (_playerHand.NeedsToDiscardAtEnd()) return;
            _turnSystem.AdvancePhase();
        }

        public void RewardMeritPoints(int amount, bool isForPlayer)
        {
            if (_isGameOver) return;

            if (isForPlayer)
            {
                _playerMeritPoints = checked(_playerMeritPoints + amount);
                if (_playerMeritPoints >= WinConditionMeritPoints)
                    DeclareWinner(isPlayerVictory: true, "Você conquistou 20 Pontos de Mérito e venceu!");
            }
            else
            {
                _opponentMeritPoints = checked(_opponentMeritPoints + amount);
                if (_opponentMeritPoints >= WinConditionMeritPoints)
                    DeclareWinner(isPlayerVictory: false, "O Oponente conquistou 20 Pontos de Mérito.");
            }

            OnScoreChanged?.Invoke(_playerMeritPoints, _opponentMeritPoints);
        }

        private void DeclareWinner(bool isPlayerVictory, string reason)
        {
            _isGameOver = true;
            OnGameOver?.Invoke(isPlayerVictory ? $"VITÓRIA! {reason}" : $"DERROTA! {reason}");
        }
    }
}