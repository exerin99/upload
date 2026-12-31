using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game;
using Game.Pathfind;
using Game.Prefabs;
using Game.Simulation;
using Unity.Collections;
using Unity.Entities;

namespace NoTrafficJams
{
    /// <summary>
    /// Applies the settings to the game:
    /// 1. Multiplies the pathfinding costs of car driving, parking and spawning.
    ///    Public transport, walking and cycling keep their vanilla costs.
    /// 2. Optionally disables the vanilla dummy traffic spawner.
    /// </summary>
    public partial class TrafficControlSystem : GameSystemBase
    {
        private struct OriginalCarCosts
        {
            public PathfindCosts Driving;
            public PathfindCosts Parking;
            public PathfindCosts Spawn;
        }

        // Prefab costs captured before the first change, so repeated applies never stack.
        private readonly Dictionary<Entity, OriginalCarCosts> m_OriginalCosts =
            new Dictionary<Entity, OriginalCarCosts>();

        private EntityQuery m_CarPathfindPrefabQuery;
        private TrafficSpawnerAISystem m_TrafficSpawnerAISystem;

        private bool m_HasApplied;
        private bool m_LastNoPersonalCars;
        private int m_LastCarCostPercent;
        private bool m_LastReduceDummyTraffic;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_CarPathfindPrefabQuery = GetEntityQuery(
                ComponentType.ReadWrite<PathfindCarData>(),
                ComponentType.ReadOnly<PrefabData>());

            m_TrafficSpawnerAISystem = World.GetOrCreateSystemManaged<TrafficSpawnerAISystem>();
        }

        protected override void OnUpdate()
        {
            Setting setting = Mod.Setting;
            if (setting == null)
            {
                return;
            }

            bool noPersonalCars = setting.NoPersonalCars;
            int carCostPercent = setting.CarCostPercent;
            bool reduceDummyTraffic = setting.ReduceDummyTraffic;
            bool applyRequested = Mod.ConsumeApplyRequest();

            if (m_HasApplied && !applyRequested &&
                noPersonalCars == m_LastNoPersonalCars &&
                carCostPercent == m_LastCarCostPercent &&
                reduceDummyTraffic == m_LastReduceDummyTraffic)
            {
                return;
            }

            ApplyCarCosts(setting.EffectiveCarCostMultiplier);
            ApplyDummyTraffic(reduceDummyTraffic);

            m_HasApplied = true;
            m_LastNoPersonalCars = noPersonalCars;
            m_LastCarCostPercent = carCostPercent;
            m_LastReduceDummyTraffic = reduceDummyTraffic;

            Mod.log.Info(
                $"Applied: car cost x{setting.EffectiveCarCostMultiplier:0.##}, " +
                $"no personal cars={noPersonalCars}, dummy traffic {(reduceDummyTraffic ? "off" : "on")}");
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);

            // Re-apply from the saved original costs after every city or editor load.
            m_HasApplied = false;
            Mod.RequestApply();
        }

        private void ApplyCarCosts(float multiplier)
        {
            using NativeArray<Entity> prefabs = m_CarPathfindPrefabQuery.ToEntityArray(Allocator.Temp);
            for (int i = 0; i < prefabs.Length; i++)
            {
                Entity entity = prefabs[i];
                PathfindCarData data = EntityManager.GetComponentData<PathfindCarData>(entity);

                if (!m_OriginalCosts.TryGetValue(entity, out OriginalCarCosts original))
                {
                    original = new OriginalCarCosts
                    {
                        Driving = data.m_DrivingCost,
                        Parking = data.m_ParkingCost,
                        Spawn = data.m_SpawnCost,
                    };
                    m_OriginalCosts.Add(entity, original);
                }

                data.m_DrivingCost = Scale(original.Driving, multiplier);
                data.m_ParkingCost = Scale(original.Parking, multiplier);
                data.m_SpawnCost = Scale(original.Spawn, multiplier);
                EntityManager.SetComponentData(entity, data);
            }
        }

        private void ApplyDummyTraffic(bool reduceDummyTraffic)
        {
            if (m_TrafficSpawnerAISystem == null)
            {
                return;
            }

            bool shouldEnableSpawner = !reduceDummyTraffic;
            if (m_TrafficSpawnerAISystem.Enabled != shouldEnableSpawner)
            {
                m_TrafficSpawnerAISystem.Enabled = shouldEnableSpawner;
            }
        }

        internal void Restore()
        {
            using NativeArray<Entity> prefabs = m_CarPathfindPrefabQuery.ToEntityArray(Allocator.Temp);
            for (int i = 0; i < prefabs.Length; i++)
            {
                Entity entity = prefabs[i];
                if (!m_OriginalCosts.TryGetValue(entity, out OriginalCarCosts original))
                {
                    continue;
                }

                PathfindCarData data = EntityManager.GetComponentData<PathfindCarData>(entity);
                data.m_DrivingCost = original.Driving;
                data.m_ParkingCost = original.Parking;
                data.m_SpawnCost = original.Spawn;
                EntityManager.SetComponentData(entity, data);
            }

            if (m_TrafficSpawnerAISystem != null)
            {
                m_TrafficSpawnerAISystem.Enabled = true;
            }

            m_HasApplied = false;
        }

        internal static void RestoreAll()
        {
            World world = Mod.RuntimeWorld;
            if (world == null || !world.IsCreated)
            {
                return;
            }

            TrafficControlSystem system = world.GetExistingSystemManaged<TrafficControlSystem>();
            if (system != null)
            {
                system.Restore();
            }
        }

        private static PathfindCosts Scale(PathfindCosts costs, float multiplier)
        {
            return new PathfindCosts(
                costs.m_Value.x * multiplier,
                costs.m_Value.y * multiplier,
                costs.m_Value.z * multiplier,
                costs.m_Value.w * multiplier);
        }
    }
}
