using System.Threading;
using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Unity.Entities;

namespace NoTrafficJams
{
    /// <summary>
    /// Entry point of the mod. Registers settings, localization and the simulation system.
    /// </summary>
    public class Mod : IMod
    {
        public static readonly ILog log = LogManager
            .GetLogger($"{nameof(NoTrafficJams)}.{nameof(Mod)}")
            .SetShowsErrorsInUI(false);

        public static Setting Setting { get; private set; }

        internal static World RuntimeWorld { get; private set; }

        private static int s_ApplyRequested;

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
            {
                log.Info($"Current mod asset at {asset.path}");
            }

            RuntimeWorld = updateSystem.World;

            Setting = new Setting(this);
            Setting.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(Setting));
            AssetDatabase.global.LoadSettings(nameof(NoTrafficJams), Setting, new Setting(this));
            RequestApply();

            updateSystem.UpdateAt<TrafficControlSystem>(SystemUpdatePhase.GameSimulation);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));

            // Put the game's car pathfinding costs and the dummy traffic spawner back
            // to their vanilla state when the mod is unloaded or disabled.
            TrafficControlSystem.RestoreAll();

            if (Setting != null)
            {
                Setting.UnregisterInOptionsUI();
                Setting = null;
            }

            RuntimeWorld = null;
        }

        internal static void RequestApply()
        {
            Interlocked.Exchange(ref s_ApplyRequested, 1);
        }

        internal static bool ConsumeApplyRequest()
        {
            return Interlocked.Exchange(ref s_ApplyRequested, 0) != 0;
        }
    }
}
