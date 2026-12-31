using System.Collections.Generic;
using Colossal;

namespace NoTrafficJams
{
    /// <summary>
    /// English labels for the settings screen.
    /// </summary>
    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "No Traffic Jams" },

                { m_Setting.GetOptionGroupLocaleID(Setting.kPersonalCarsGroup), "Personal cars" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.NoPersonalCars)), "No personal cars (strong mode)" },
                {
                    m_Setting.GetOptionDescLocaleID(nameof(Setting.NoPersonalCars)),
                    "Car travel costs 50 times more, so residents prefer public transport, walking or cycling. " +
                    "Delivery, service and emergency vehicles keep driving. Cars are still used when no other route exists."
                },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CarCostPercent)), "Car travel cost" },
                {
                    m_Setting.GetOptionDescLocaleID(nameof(Setting.CarCostPercent)),
                    "How expensive car travel is compared with the vanilla game. 100% is vanilla, 2000% makes cars 20 times " +
                    "more expensive. Used when strong mode is off."
                },

                { m_Setting.GetOptionGroupLocaleID(Setting.kBackgroundTrafficGroup), "Background traffic" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReduceDummyTraffic)), "Reduce dummy traffic" },
                {
                    m_Setting.GetOptionDescLocaleID(nameof(Setting.ReduceDummyTraffic)),
                    "Stops random background cars from outside connections. These cars are not tied to residents."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
