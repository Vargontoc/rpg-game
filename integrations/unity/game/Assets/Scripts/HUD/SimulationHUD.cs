using Custom;
using GameCore.Components;
using GameCore.Map;
using TMPro;
using UnityEngine;

namespace GameCore.HUD
{
    public class SimulationHUD : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;

        [SerializeField] private TMP_Text entityCountText;
        [SerializeField] private TMP_Text creatureCountText;
        [SerializeField] private TMP_Text averageSatietyText;
        [SerializeField] private TMP_Text starvingCountText;
        [SerializeField] private TMP_Text elapsedTimeText;

        [SerializeField] private TMP_Text eventCountText;
        [SerializeField] private TMP_Text eventHistoryText;


        private World _world;
        private EventHistoryHandler _eventHistory;
        
        private float _refreshAccumulator;
        private float _elapsedSimulationTime;

        public void Bind(World world, EventHistoryHandler eventHistory)
        {
            _world = world;
            _eventHistory = eventHistory;
            _refreshAccumulator = 0f;
            _elapsedSimulationTime = 0f;
            Refresh();
        }

        private void Update()
        {
            if (_world == null)
            {
                return;
            }

            _elapsedSimulationTime += Time.deltaTime;
            _refreshAccumulator += Time.deltaTime;

            if (_refreshAccumulator < RefreshInterval)
            {
                return;
            }

            _refreshAccumulator %= RefreshInterval;
            Refresh();
        }

        private void Refresh()
        {
            if (_world == null)
            {
                return;
            }

            int entityCount = _world.EntityCount;
            int creatureCount = 0;
            int starvingCount = 0;
            double satietySum = 0d;

            foreach (var entity in _world.GetAll())
            {
                var hungerComponents = entity.GetComponents<HungerComponent>();
                for (int i = 0; i < hungerComponents.Count; i++)
                {
                    var hunger = hungerComponents[i];
                    creatureCount++;
                    satietySum += hunger.SatietyRatio;

                    if (hunger.IsStarving)
                    {
                        starvingCount++;
                    }
                }
            }

            float averageSatiety = creatureCount > 0
                ? (float)(satietySum / creatureCount)
                : 0f;

            SetText(entityCountText, entityCount.ToString());
            SetText(creatureCountText, creatureCount.ToString());
            SetText(averageSatietyText, $"{averageSatiety * 100f:F1}%");
            SetText(starvingCountText, starvingCount.ToString());
            SetText(elapsedTimeText, $"{_elapsedSimulationTime:F1} s");
            if (_eventHistory != null)
            {
                SetText(eventCountText, _eventHistory.TotalProcessed.ToString());
                SetText(eventHistoryText, string.Join("\n", _eventHistory.Entries));
            }
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }
    }
}
