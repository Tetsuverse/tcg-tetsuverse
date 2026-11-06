using System.Collections.Generic;
using Tetsuverse.Tcg.Combat;
using UnityEngine;

namespace Tetsuverse.Tcg.UI
{
    public class TcgAvatarModelSpawner : MonoBehaviour
    {
        [Header("Configuração de Modelos 3D de Monstros")]
        [Tooltip("Lista de modelos 3D dos monstros. Cadastre os Prefabs dos monstros aqui.")]
        [SerializeField] private List<GameObject> monsterPrefabs = new List<GameObject>();

        // Dicionário auxiliar rápido para buscar o monstro pelo ID da carta
        private readonly Dictionary<string, GameObject> _monsterIdMap = new Dictionary<string, GameObject>();
        private GameObject _activeSpawnedModel;

        private void Awake()
        {
            // Mapeia os prefabs cadastrados no Inspector para busca rápida via ID
            foreach (var prefab in monsterPrefabs)
            {
                if (prefab != null)
                {
                    _monsterIdMap[prefab.name] = prefab;
                }
            }
        }

        /// <summary>
        /// Instancia o modelo 3D do monstro flutuando logo acima do cartão físico.
        /// </summary>
        public void SpawnMonsterModel(string cardId, Transform spawnPoint)
        {
            // Se já existia um modelo antigo (ex: substituição de carta), limpa antes
            ClearModel();

            // Procura o monstro correspondente no catálogo (Ex: procura um prefab chamado "av_slime")
            if (_monsterIdMap.TryGetValue(cardId, out GameObject monsterPrefab))
            {
                // Instancia o modelo 3D um pouco acima da carta (Y + 1.0f para dar o efeito de holograma flutuante)
                Vector3 spawnPosition = spawnPoint.position + new Vector3(0, 1.0f, 0);
                
                _activeSpawnedModel = Instantiate(monsterPrefab, spawnPosition, spawnPoint.rotation, spawnPoint);
                
                // Adiciona um pequeno efeito visual de surgimento ou escala se desejar
                _activeSpawnedModel.transform.localScale = Vector3.zero;
                StartCoroutine(AnimateEntrance(_activeSpawnedModel.transform));

                Debug.Log($"<color=lime>[Holograma] Modelo 3D do monstro '{cardId}' projetado com sucesso em cima da carta!</color>");
            }
            else
            {
                Debug.LogWarning($"[Holograma] Nenhum modelo 3D cadastrado para o card ID '{cardId}'. Certifique-se de nomear o Prefab do monstro igual ao ID!");
            }
        }

        private System.Collections.IEnumerator AnimateEntrance(Transform modelTransform)
        {
            float elapsed = 0;
            float duration = 0.3f;
            Vector3 targetScale = Vector3.one;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (modelTransform != null)
                {
                    modelTransform.localScale = Vector3.Lerp(Vector3.zero, targetScale, elapsed / duration);
                }
                yield return null;
            }
        }

        public void ClearModel()
        {
            if (_activeSpawnedModel != null)
            {
                Destroy(_activeSpawnedModel);
                _activeSpawnedModel = null;
            }
        }
    }
}
