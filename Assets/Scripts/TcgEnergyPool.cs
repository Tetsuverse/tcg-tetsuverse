using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tetsuverse.Tcg.Combat
{
    public class TcgEnergyPool
    {
        // Armazena as energias baixadas por elemento (Ex: "Fire" = 3 cartas de energia)
        private readonly Dictionary<Blessing, int> _totalEnergies = new Dictionary<Blessing, int>();
        private readonly Dictionary<Blessing, int> _spentEnergies = new Dictionary<Blessing, int>();

        public event Action OnEnergyPoolChanged;

        /// <summary>
        /// Adiciona uma carta de energia à mesa (Regra Oficial: Máx 1 por rodada baixada da mão).
        /// </summary>
        public void AddEnergy(Blessing element)
        {
            if (element == Blessing.None) return;

            if (!_totalEnergies.ContainsKey(element))
            {
                _totalEnergies[element] = 0;
                _spentEnergies[element] = 0;
            }

            _totalEnergies[element]++;
            OnEnergyPoolChanged?.Invoke();
            Debug.Log($"[Recursos] Energia elemental de <color=orange>{element}</color> adicionada ao seu campo de jogo.");
        }

        /// <summary>
        /// Tenta gastar (virar/esgotar) uma quantidade de energia para cumprir uma ação ou habilidade.
        /// </summary>
        public bool SpendEnergy(Blessing element, int amount)
        {
            if (!_totalEnergies.ContainsKey(element)) return false;

            int available = _totalEnergies[element] - _spentEnergies[element];
            if (available >= amount)
            {
                _spentEnergies[element] += amount;
                OnEnergyPoolChanged?.Invoke();
                Debug.Log($"[Recursos] Gastou {amount} energias de {element}. Combustível consumido.");
                return true;
            }

            Debug.LogWarning($"[Recursos] Saldo insuficiente de energia de {element}!");
            return false;
        }

        /// <summary>
        /// Regra Oficial (Seção 3): Energias gastas voltam ao estado ativo após concluir uma rodada inteira.
        /// </summary>
        public void RefreshAllEnergies()
        {
            foreach (var element in new List<Blessing>(_spentEnergies.Keys))
            {
                _spentEnergies[element] = 0;
            }
            OnEnergyPoolChanged?.Invoke();
            Debug.Log("<color=green>[Recursos] Início de rodada: Todas as suas energias foram recarregadas e desviradas!</color>");
        }

        public int GetAvailableEnergy(Blessing element)
        {
            if (!_totalEnergies.ContainsKey(element)) return 0;
            return _totalEnergies[element] - _spentEnergies[element];
        }
    }
}
