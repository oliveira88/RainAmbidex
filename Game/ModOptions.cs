using Menu.Remix.MixedUI;
using UnityEngine;

namespace RainAmbidex
{
    public class ModOptions : OptionInterface
    {
        public static Configurable<bool> Enabled;

        public ModOptions()
        {
            Enabled = config.Bind("enabled", true, new ConfigurableInfo("Enable independent Dual Throwing", tags: new object[] { "Enable independent Dual Throwing" }));
        }

        public override void Initialize()
        {
            base.Initialize();
            Tabs = new OpTab[]
            {
                new OpTab(this, "Settings")
            };
            var tab = Tabs[0];
            float offsetY = 0f;

            UIQueue.InitializeQueues(tab, 0f, ref offsetY,
                new OpLabel.Queue("Dual Throwing", FLabelAlignment.Center, true),
                new OpCheckBox.Queue(Enabled),
                new OpLabelLong.Queue("Allows independent throwing for left and right hands.", 40f));
        }
    }
}