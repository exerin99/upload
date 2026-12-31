using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;

namespace NoTrafficJams
{
    /// <summary>
    /// Mod settings. The game shows them in Options -> Mods and saves them in the
    /// mod settings file (ModsData/NoTrafficJams).
    /// </summary>
    [FileLocation(nameof(NoTrafficJams))]
    [SettingsUIGroupOrder(kPersonalCarsGroup, kBackgroundTrafficGroup)]
    [SettingsUIShowGroupName(kPersonalCarsGroup, kBackgroundTrafficGroup)]
    public class Setting : ModSetting
    {
        public const string kPersonalCarsGroup = "PersonalCars";
        public const string kBackgroundTrafficGroup = "BackgroundTraffic";

        // Strong mode: cars become 50 times more expensive than in the vanilla game.
        public const float NoPersonalCarsMultiplier = 50f;

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        [SettingsUISection(kPersonalCarsGroup)]
        public bool NoPersonalCars { get; set; }

        [SettingsUISlider(min = 100, max = 10000, step = 50, scalarMultiplier = 1, unit = Unit.kPercentage)]
        [SettingsUISection(kPersonalCarsGroup)]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(IsCarCostSliderDisabled))]
        public int CarCostPercent { get; set; }

        [SettingsUISection(kBackgroundTrafficGroup)]
        public bool ReduceDummyTraffic { get; set; }

        public bool IsCarCostSliderDisabled => NoPersonalCars;

        public float EffectiveCarCostMultiplier =>
            NoPersonalCars ? NoPersonalCarsMultiplier : CarCostPercent / 100f;

        public override void SetDefaults()
        {
            NoPersonalCars = true;
            CarCostPercent = 2000;
            ReduceDummyTraffic = true;
        }

        public override void Apply()
        {
            base.Apply();
            Mod.RequestApply();
        }
    }
}
