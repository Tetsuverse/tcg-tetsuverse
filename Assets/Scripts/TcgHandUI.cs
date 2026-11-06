using System.Collections.Generic;
using UnityEngine;
using Tetsuverse.Tcg.Combat;

namespace Tetsuverse.Tcg.UI
{
    public class TcgHandUI : MonoBehaviour
    {
        [Header("Configuração da Mão 3D")]
        [SerializeField] private GameObject cardVisualPrefab;
        [SerializeField] private Transform handCenterAnchor;
        [SerializeField] private float cardSpacing = 1.2f;
        [SerializeField] private float arcIntensity = 0.15f;

        private readonly List<GameObject> _spawnedCards = new List<GameObject>();

        /// <summary>
        /// Lê as cartas lógicas da mão e as posiciona fisicamente em um arco elegante na tela.
        /// </summary>
        public void RefreshHandVisual(IReadOnlyList<TcgCardData> handCards)
        {
            // Limpa o visual antigo da mão
            foreach (var card in _spawnedCards) Destroy(card);
            _spawnedCards.Clear();

            int cardCount = handCards.Count;
            if (cardCount == 0) return;

            for (int i = 0; i < cardCount; i++)
            {
                // Calcula o deslocamento horizontal centralizado
                float offset = (i - (cardCount - 1) / 2f) * cardSpacing;
                
                // Aplica a curvatura em arco (Y cai levemente nas pontas)
                float arcY = -Mathf.Abs(offset) * arcIntensity;

                Vector3 cardPosition = handCenterAnchor.position + new Vector3(offset, arcY, -i * 0.05f);
                
                // Rotaciona levemente as cartas nas pontas para o efeito leque
                Quaternion cardRotation = Quaternion.Euler(0, 0, -offset * 5f);

                GameObject newCardVisual = Instantiate(cardVisualPrefab, cardPosition, cardRotation, handCenterAnchor);
                _spawnedCards.Add(newCardVisual);

                // Vincula os dados lógicos à casca do card view
                var cardView = newCardVisual.GetComponent<TcgCardView>();
                if (cardView != null) cardView.BindCardData(handCards[i]);

                // Adiciona o componente de interação (Hover / Click)
                var interaction = newCardVisual.AddComponent<TcgCardInteraction>();
                interaction.SetupInteraction(handCards[i], this);
            }
        }
    }

    // Componente individual de feedback visual colado em cada carta na mão
    public class TcgCardInteraction : MonoBehaviour
    {
        private TcgCardData _cardData;
        private TcgHandUI _handUI;
        private Vector3 _originalPosition;
        private Vector3 _originalScale;

        public void SetupInteraction(TcgCardData data, TcgHandUI ui)
        {
            _cardData = data;
            _handUI = ui;
            _originalPosition = transform.localPosition;
            _originalScale = transform.localScale;
        }

        private void OnMouseEnter() // Funciona para Mouse. No Touch/Controle usaremos Raycasts
        {
            // Efeito Hover estilo ZZZ: Salta para cima e aumenta levemente de tamanho
            transform.localPosition = _originalPosition + new Vector3(0, 0.5f, -0.2f);
            transform.localScale = _originalScale * 1.15f;
        }

        private void OnMouseExit()
        {
            // Retorna ao estado original do leque
            transform.localPosition = _originalPosition;
            transform.localScale = _originalScale;
        }

        private void OnMouseDown()
        {
            Debug.Log($"[UI] Carta clicada: {_cardData.cardName}. Exibindo detalhes ou preparando invocação!");
            // Abre o painel de detalhes ou dispara a checagem de custos para invocar no campo
        }
    }
}
