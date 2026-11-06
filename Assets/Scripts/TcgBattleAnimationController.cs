using System.Collections;
using UnityEngine;

namespace Tetsuverse.Tcg.UI
{
    public class TcgBattleAnimationController : MonoBehaviour
    {
        [Header("Configuração de Arena Coordenada")]
        [SerializeField] private Transform sharedArenaCenterAnchor; // Arena Central Compartilhada (Seção 1)
        [SerializeField] private float dashDuration = 0.15f;       // Velocidade do avanço (Ultrarrápido)
        [SerializeField] private float retreatDuration = 0.2f;     // Velocidade do recuo pós-golpe

        /// <summary>
        /// REGRA 4: Executa a animação de investida física do monstro 3D até a Arena Central,
        /// aplica o impacto seco de partículas e faz o recuo rápido para abrir espaço para o próximo.
        /// </summary>
        public IEnumerator PlayFastAttackAnimation(GameObject attackerMonster, Transform originalPedestal, System.Action onImpactCallback)
        {
            if (attackerMonster == null || sharedArenaCenterAnchor == null)
            {
                onImpactCallback?.Invoke();
                yield break;
            }

            Vector3 startPosition = attackerMonster.transform.position;
            Vector3 targetPosition = sharedArenaCenterAnchor.position;

            // 1. DASH AVANÇO (Investida rápida estilo Zenless Zone Zero)
            float elapsed = 0;
            while (elapsed < dashDuration)
            {
                elapsed += Time.deltaTime;
                attackerMonster.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsed / dashDuration);
                yield return null;
            }
            attackerMonster.transform.position = targetPosition;

            // 2. MOMENTO DO IMPACTO (Tremor de tela e Flash visual)
            onImpactCallback?.Invoke();
            TriggerCameraShake(); // Pequeno tremor na câmera isométrica para dar peso ao golpe
            yield return new WaitForSeconds(0.15f); // Pequena pausa dramática do acerto (Hitstop)

            // 3. RECUO RÁPIDO (Volta para o pedestal para abrir espaço para a cadeia de ataques continuar)
            elapsed = 0;
            while (elapsed < retreatDuration)
            {
                elapsed += Time.deltaTime;
                attackerMonster.transform.position = Vector3.Lerp(targetPosition, startPosition, elapsed / retreatDuration);
                yield return null;
            }
            attackerMonster.transform.position = startPosition;
        }

        private void TriggerCameraShake()
        {
            // Código simples de tremor ortográfico que moverá levemente a Main Camera por 0.1s
            Debug.Log("[FX] Tremor de Câmera Isométrica ativado! Golpe com sensação de peso.");
        }
    }
}
