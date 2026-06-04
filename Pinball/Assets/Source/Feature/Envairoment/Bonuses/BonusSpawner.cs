using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Feature.Envairoment.Bonuses
{
    public class BonusSpawner : MonoBehaviour
    {
        [Header("Spawn Points")]
        [SerializeField] private List<Transform> spawnPoints;

        [Header("Timings")]
        [SerializeField] private float minSpawnDelay = 3f;
        [SerializeField] private float maxSpawnDelay = 7f;

        [Header("Types")]
        [SerializeField] private BonusSettings smallBonusSettings;
        [SerializeField] private BonusSettings bigBonusSettings;

        private Bonus.Pool _bonusPool;
        private HashSet<Transform> _occupiedPoints = new HashSet<Transform>();

        [Inject]
        public void Init(Bonus.Pool bonusPool)
        {
            _bonusPool = bonusPool;
        }

        private void OnEnable()
        {
            StartCoroutine(SpawnRoutine());
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        private IEnumerator SpawnRoutine()
        {
            while (true)
            {
                float delay = Random.Range(minSpawnDelay, maxSpawnDelay);

                yield return new WaitForSeconds(delay);

                SpawnBonus();
            }
        }

        private void SpawnBonus()
        {
            if (_occupiedPoints.Count >= spawnPoints.Count)
                return;

            Transform spawnPoint = GetRandomFreeSpawnPoint();
            if (spawnPoint == null)
                return;

            BonusSettings settings = Random.value > 0.5f ? smallBonusSettings : bigBonusSettings;

            _occupiedPoints.Add(spawnPoint);

            Bonus spawnedBonus = _bonusPool.Spawn(settings, spawnPoint);
            spawnedBonus.OnCollected += HandleBonusCollected;
        }

        private Transform GetRandomFreeSpawnPoint()
        {
            List<Transform> freePoints = new List<Transform>();

            foreach (var point in spawnPoints)
            {
                if (!_occupiedPoints.Contains(point))
                {
                    freePoints.Add(point);
                }
            }

            if (freePoints.Count == 0)
                return null;

            return freePoints[Random.Range(0, freePoints.Count)];
        }

        private void HandleBonusCollected(Bonus bonus, Transform spawnPoint)
        {
            bonus.OnCollected -= HandleBonusCollected;
            _occupiedPoints.Remove(spawnPoint);
        }
    }
}