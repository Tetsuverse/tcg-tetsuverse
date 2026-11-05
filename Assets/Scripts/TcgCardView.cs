using TMPro; // Usamos o TextMeshPro nativo da Unity para textos nítidos em 3D
using UnityEngine;
using Tetsuverse.Tcg.Combat;

namespace Tetsuverse.Tcg.UI
{
    public class TcgCardView : MonoBehaviour
    {
        [Header("Componentes de Texto 3D (Front-end)")]
        [SerializeField] private TextMeshPro nameText;
        [SerializeField] private TextMeshPro attackText;
        [SerializeField] private TextMeshPro defenseText;
        [SerializeField] private TextMeshPro velocityText;
        [SerializeField] private TextMeshPro meritText;

        [Header("Componentes de Setas Visuais (Indicadores 3D)")]
        [Tooltip("Arraste aqui o objeto 3D/Sprite que representa a Seta da Esquerda")]
        [SerializeField] private GameObject leftArrowIndicator;
        [Tooltip("Arraste aqui o objeto 3D/Sprite que representa a Seta da Direita")]
        [SerializeField] private GameObject rightArrowIndicator;

        // Referência guardada da carta lógica que este objeto visual está espelhando
        private TcgCardData _associatedCardData;

        /// <summary>
        /// Vincula os dados matemáticos da lógica à casca visual e atualiza a tela na hora.
        /// </summary>
        public void BindCardData(TcgCardData cardData)
        {
            _associatedCardData = cardData ?? throw new System.ArgumentNullException(nameof(cardData));
            
            // Renderiza as informações iniciais
            RenderCardUI();
        }

        /// <summary>
        /// Atualiza todos os elementos visuais na tela lendo os valores dinâmicos/calculados.
        /// Pode ser chamada a cada frame ou via eventos quando um equipamento/buff entrar.
        /// </summary>
        public void RenderCardUI()
        {
            if (_associatedCardData == null) return;

            // 1. Atualiza textos padrão
            if (nameText != null) nameText.text = _associatedCardData.cardName;
            if (meritText != null) meritText.text = $"M:{_associatedCardData.meritLevel}";

            // 2. REGRA DINÂMICA: Lemos os atributos reais calculados (CurrentAttack e CurrentDefense)
            // Se houver modificador ativo ou equipamento, o texto muda na tela automaticamente!
            if (attackText != null) 
            {
                attackText.text = _associatedCardData.CurrentAttack.ToString();
                // Opcional: Se o ataque atual for maior que o base, pinta de verde (indica buff)
                attackText.color = _associatedCardData.CurrentAttack > _associatedCardData.baseAttack ? Color.green : Color.white;
            }

            if (defenseText != null)
            {
                defenseText.text = _associatedCardData.CurrentDefense.ToString();
                defenseText.color = _associatedCardData.CurrentDefense > _associatedCardData.baseDefense ? Color.green : Color.white;
            }

            if (velocityText != null)
            {
                velocityText.text = _associatedCardData.CurrentVelocity.ToString();
                velocityText.color = _associatedCardData.CurrentVelocity > _associatedCardData.baseVelocity ? Color.green : Color.white;
            }

            // 3. Atualiza a visibilidade das setas com base nas Flags binárias (Seção 2 e 5)
            RenderArrows(_associatedCardData.arrows);
        }

        /// <summary>
        /// Lê as flags lógicas das setas e ativa/desativa os objetos 3D correspondentes no tabuleiro.
        /// </summary>
        private void RenderArrows(ArrowDirection arrowDirection)
        {
            // Verifica usando operações bitwise se a flag contém a direção correspondente
            bool hasLeft = (arrowDirection & ArrowDirection.Left) == ArrowDirection.Left;
            bool hasRight = (arrowDirection & ArrowDirection.Right) == ArrowDirection.Right;

            if (leftArrowIndicator != null) leftArrowIndicator.SetActive(hasLeft);
            if (rightArrowIndicator != null) rightArrowIndicator.SetActive(hasRight);
        }

        // Uma função rápida para forçar a atualização visual de fora (ex: quando um turno acaba)
        public void Refresh()
        {
            RenderCardUI();
        }
    }
}
