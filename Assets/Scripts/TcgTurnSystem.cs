using System;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    // As 5 fases determinísticas oficiais do seu documento técnico (Seção 4)
    public enum TcgPhase
    {
        NotMyTurn,      // Prioridade do adversário
        DrawPhase,      // 1. Fase de Saque
        MainPhase1,     // 2. Fase de Preparação 1
        BattlePhase,    // 3. Fase de Batalha
        MainPhase2,     // 4. Fase de Preparação 2
        EndStep         // 5. Final de Turno
    }

    public class TcgTurnSystem
    {
        private TcgPhase _currentPhase;
        private int _globalTurnCount; // Contador global de turnos do jogo (Turno 1, Turno 2, etc.)
        private bool _isPlayerActive; // Indica se é o turno do jogador local

        // Eventos reativos para a UI do jogo escutar e se atualizar sozinha
        public event Action<TcgPhase, bool> OnPhaseChanged;
        public event Action<int, bool> OnTurnStarted;

        public TcgPhase CurrentPhase => _currentPhase;
        public int GlobalTurnCount => _globalTurnCount;
        public bool IsPlayerActive => _isPlayerActive;

        public TcgTurnSystem(bool playerStarts = true)
        {
            InitializeGame(playerStarts);
        }

        /// <summary>
        /// Inicializa o estado cronológico do duelo.
        /// </summary>
        public void InitializeGame(bool playerStarts)
        {
            _globalTurnCount = 1;
            _isPlayerActive = playerStarts;

            if (_isPlayerActive)
            {
                _currentPhase = TcgPhase.DrawPhase;
                Debug.Log($"<color=green>[TCG] Duelo Iniciado! Turno {_globalTurnCount}. Seu Turno - Fase de Saque.</color>");
            }
            else
            {
                _currentPhase = TcgPhase.NotMyTurn;
                Debug.Log($"<color=cyan>[TCG] Duelo Iniciado! Turno {_globalTurnCount}. Turno do Oponente.</color>");
            }
        }

        /// <summary>
        /// Avança deterministicamente para a próxima fase do carrossel de turnos.
        /// </summary>
        public void AdvancePhase()
        {
            if (!_isPlayerActive)
            {
                // Se for o turno do adversário, no momento simulamos a devolução da prioridade
                // Quando o código de rede/IA entrar, essa transição será disparada pelos pacotes
                StartPlayerTurn();
                return;
            }

            switch (_currentPhase)
            {
                case TcgPhase.DrawPhase:
                    SetPhase(TcgPhase.MainPhase1);
                    break;

                case TcgPhase.MainPhase1:
                    // Regra Oficial do Turno 1: O jogador que inicia não pode atacar (Seção 4.1)
                    if (_globalTurnCount == 1)
                    {
                        Debug.Log("<color=orange>[Regra Turno 1] Ataques proibidos no primeiro turno global. Pulando Battle Phase direto para Main Phase 2.</color>");
                        SetPhase(TcgPhase.MainPhase2);
                    }
                    else
                    {
                        SetPhase(TcgPhase.BattlePhase);
                    }
                    break;

                case TcgPhase.BattlePhase:
                    SetPhase(TcgPhase.MainPhase2);
                    break;

                case TcgPhase.MainPhase2:
                    SetPhase(TcgPhase.EndStep);
                    break;

                case TcgPhase.EndStep:
                    EndPlayerTurn();
                    break;
            }
        }

        /// <summary>
        /// Finaliza o turno do jogador e transfere deterministicamente a prioridade.
        /// </summary>
        private void EndPlayerTurn()
        {
            _isPlayerActive = false;
            SetPhase(TcgPhase.NotMyTurn);
            Debug.Log($"<color=cyan>[TCG] Final de Turno executado. Prioridade transferida para o adversário.</color>");
            
            // Aqui o sistema aguardará as ações do oponente via rede/IA
        }

        /// <summary>
        /// Inicia um novo turno para o jogador local, incrementando o contador global.
        /// </summary>
        private void StartPlayerTurn()
        {
            _isPlayerActive = true;
            _globalTurnCount = checked(_globalTurnCount + 1); // Proteção contra overflow
            
            OnTurnStarted?.Invoke(_globalTurnCount, _isPlayerActive);
            Debug.Log($"<color=green>[TCG] Seu Turno Iniciado! Turno Global: {_globalTurnCount}</color>");
            
            SetPhase(TcgPhase.DrawPhase);
        }

        /// <summary>
        /// Altera internamente a fase e dispara as notificações para o front-end na Unity.
        /// </summary>
        private void SetPhase(TcgPhase newPhase)
        {
            _currentPhase = newPhase;
            Debug.Log($"[Fase] Transição de estado realizada para: <color=yellow>{_currentPhase}</color>");
            
            OnPhaseChanged?.Invoke(_currentPhase, _isPlayerActive);
        }
    }
}
