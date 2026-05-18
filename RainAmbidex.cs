using BepInEx;

namespace RainAmbidex
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "oliveira88.dualthrowing";
        public const string PLUGIN_NAME = "Dual Throwing";
        public const string PLUGIN_VERSION = "1.0.0";
        public bool IsInit;
        public static ModOptions Options;
        public static BepInEx.Logging.ManualLogSource Log { get; private set; }

        public void OnEnable()
        {
            Log = Logger;
            if (IsInit) return;
            IsInit = true;

            Options = new ModOptions();
            MachineConnector.SetRegisteredOI(PLUGIN_GUID, Options);

            InputConfig.Register();
            PlayerHooks.Apply();
            Log.LogInfo($"[{PLUGIN_NAME}] Plugin loaded");
        }

        public void OnDisable()
        {
            if (!IsInit) return;
            IsInit = false;
            PlayerHooks.Unapply();
            Log.LogInfo($"[{PLUGIN_NAME}] Plugin unloaded");
        }
    }
}
