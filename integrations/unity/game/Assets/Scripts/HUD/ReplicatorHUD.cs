using System.Collections.Generic;
using System.Text;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Map;
using GameCore.Observers;
using TMPro;
using UnityEngine;

namespace GameCore.HUD
{
    public class ReplicatorHUD : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;
        private const int MaxMemoryObservations = 100;
        private const int LatestObservationsCount = 3;
        private const int PerceptionCircleSegments = 64;

        [Header("Textos")]
        [SerializeField] private TMP_Text stateText;
        [SerializeField] private TMP_Text memoryText;
        [SerializeField] private TMP_Text perceivedText;
        [SerializeField] private TMP_Text knowledgeText;
        [SerializeField] private TMP_Text observationsText;
        [SerializeField] private TMP_Text targetText;

        [Header("Percepción")]
        [SerializeField] private EntityView replicatorView;
        [SerializeField] private float perceptionRadius = 15f;
        [SerializeField] private bool showPerceptionCircle = true;
        [SerializeField] private Color perceptionCircleColor = new Color(0.25f, 0.75f, 1f, 0.75f);
        [SerializeField] private float perceptionCircleWidth = 0.06f;

        private World _world;
        private Entity _replicator;
        private ReplicatorBehaviourComponent _behaviour;
        private ReplicatorMemoryComponent _memory;
        private ReplicatorKnowledgeComponent _knowledge;
        private PerceptionComponent _perception;

        private float _refreshAccumulator;
        private LineRenderer _perceptionCircle;

        public void Bind(World world, Entity replicator, EntityView view = null)
        {
            _world = world;
            _replicator = replicator;
            if (view != null)
            {
                replicatorView = view;
            }

            RefreshBinding();
            _refreshAccumulator = 0f;
            RefreshTexts();
            UpdatePerceptionCircle();
        }

        private void Awake()
        {
            if (showPerceptionCircle)
            {
                BuildPerceptionCircle();
            }
        }

        private void Update()
        {
            if (_world == null)
            {
                return;
            }

            RefreshBinding();
            UpdatePerceptionCircle();

            _refreshAccumulator += Time.deltaTime;
            if (_refreshAccumulator < RefreshInterval)
            {
                return;
            }

            _refreshAccumulator %= RefreshInterval;
            RefreshTexts();
        }

        private void RefreshBinding()
        {
            if (_replicator == null && replicatorView != null)
            {
                _replicator = replicatorView.BoundEntity;
            }

            if (_replicator == null)
            {
                _behaviour = null;
                _memory = null;
                _knowledge = null;
                _perception = null;
                return;
            }

            _behaviour = GetEnabledComponent<ReplicatorBehaviourComponent>(_replicator);
            _memory = GetEnabledComponent<ReplicatorMemoryComponent>(_replicator);
            _knowledge = GetEnabledComponent<ReplicatorKnowledgeComponent>(_replicator);
            _perception = GetEnabledComponent<PerceptionComponent>(_replicator);

            if (_perception != null)
            {
                perceptionRadius = _perception.DetectionRadius;
            }
        }

        private void RefreshTexts()
        {
            SetText(stateText, _behaviour != null ? _behaviour.CurrentState.ToString() : "—");

            if (_memory != null)
            {
                int count = _memory.Observations.Count;
                SetText(memoryText, $"{count} / {MaxMemoryObservations}");
                SetText(observationsText, BuildLatestObservations(_memory));
            }
            else
            {
                SetText(memoryText, $"0 / {MaxMemoryObservations}");
                SetText(observationsText, "—");
            }

            SetText(perceivedText, _perception != null
                ? _perception.DetectedEntities.Count.ToString()
                : "0");

            SetText(knowledgeText, BuildKnowledge(_knowledge));
            SetText(targetText, ResolveTargetName(_behaviour));
        }

        private string BuildLatestObservations(ReplicatorMemoryComponent memory)
        {
            var observations = memory.Observations;
            if (observations == null || observations.Count == 0)
            {
                return "—";
            }

            var list = new List<Observation>(observations);
            var builder = new StringBuilder();
            int shown = 0;

            for (int i = list.Count - 1; i >= 0 && shown < LatestObservationsCount; i--, shown++)
            {
                if (shown > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(list[i].Type.ToString());
            }

            return builder.ToString();
        }

        private static string BuildKnowledge(ReplicatorKnowledgeComponent knowledge)
        {
            if (knowledge == null || knowledge.Patterns == null || knowledge.Patterns.Count == 0)
            {
                return "—";
            }

            var builder = new StringBuilder();
            for (int i = 0; i < knowledge.Patterns.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(knowledge.Patterns[i].ToString());
            }

            return builder.ToString();
        }

        private string ResolveTargetName(ReplicatorBehaviourComponent behaviour)
        {
            if (behaviour == null || !behaviour.Target.HasValue)
            {
                return "—";
            }

            if (_world != null &&
                _world.TryGetEntity(behaviour.Target.Value, out var target) &&
                target != null)
            {
                return target.Name;
            }

            return behaviour.Target.Value.ToString();
        }

        private void BuildPerceptionCircle()
        {
            var circleObject = new GameObject("PerceptionCircle");
            circleObject.transform.SetParent(transform, false);
            _perceptionCircle = circleObject.AddComponent<LineRenderer>();
            _perceptionCircle.useWorldSpace = true;
            _perceptionCircle.loop = true;
            _perceptionCircle.positionCount = PerceptionCircleSegments;
            _perceptionCircle.startWidth = perceptionCircleWidth;
            _perceptionCircle.endWidth = perceptionCircleWidth;
            _perceptionCircle.startColor = perceptionCircleColor;
            _perceptionCircle.endColor = perceptionCircleColor;
            _perceptionCircle.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _perceptionCircle.receiveShadows = false;

            var shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                _perceptionCircle.material = new Material(shader);
            }

            _perceptionCircle.enabled = false;
        }

        private void UpdatePerceptionCircle()
        {
            if (_perceptionCircle == null)
            {
                return;
            }

            if (_replicator == null || !showPerceptionCircle)
            {
                _perceptionCircle.enabled = false;
                return;
            }

            float radius = _perception != null ? _perception.DetectionRadius : perceptionRadius;
            if (!(radius > 0f) || !float.IsFinite(radius))
            {
                _perceptionCircle.enabled = false;
                return;
            }

            var position = _replicator.Transform.Position;
            var center = new Vector3(position.X, position.Y, position.Z);
            _perceptionCircle.enabled = true;
            _perceptionCircle.startWidth = perceptionCircleWidth;
            _perceptionCircle.endWidth = perceptionCircleWidth;
            _perceptionCircle.startColor = perceptionCircleColor;
            _perceptionCircle.endColor = perceptionCircleColor;

            for (int i = 0; i < PerceptionCircleSegments; i++)
            {
                float angle = (i / (float)PerceptionCircleSegments) * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                _perceptionCircle.SetPosition(i, center + new Vector3(x, 0f, z));
            }
        }

        private void OnDrawGizmosSelected()
        {
            float radius = perceptionRadius;
            Vector3 center = transform.position;

            var entity = _replicator ?? (replicatorView != null ? replicatorView.BoundEntity : null);
            if (entity != null)
            {
                var perception = GetEnabledComponent<PerceptionComponent>(entity);
                if (perception != null)
                {
                    radius = perception.DetectionRadius;
                }

                var position = entity.Transform.Position;
                center = new Vector3(position.X, position.Y, position.Z);
            }
            else if (replicatorView != null)
            {
                center = replicatorView.transform.position;
            }

            if (!(radius > 0f) || !float.IsFinite(radius))
            {
                return;
            }

            Gizmos.color = perceptionCircleColor;
            Gizmos.DrawWireSphere(center, radius);
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }

        private static T GetEnabledComponent<T>(Entity entity) where T : GameCore.Components.Component
        {
            var components = entity.GetComponents<T>();
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].Enabled)
                {
                    return components[i];
                }
            }

            return null;
        }
    }
}
