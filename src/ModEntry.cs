namespace NightExpeditionsReborn
{
    // The game loads only mods that ship a DLL with an IMod class. Everything that makes this mod what it is, is data for
    // the Expedition Framework; the code here only adds the debug panel's self-tests.
    public class ModEntry : IMod
    {
        public const string ModId = "night_expeditions_reborn";

        internal static ModLog Log;

        public void Init(ModManifest manifest)
        {
            Log = new ModLog(manifest);
        }

        public void OnEnable()
        {
#if SELFTEST
            LoadLog.Start();
            SelfTest.Register();
#endif
        }

        public void OnDisable()
        {
#if SELFTEST
            SelfTest.Unregister();
            LoadLog.Stop();
#endif
        }
    }
}
