namespace NightExpeditions
{
    // The game loads only mods that ship a DLL with an IMod class. Everything that makes this mod what it is, is data for
    // the Expedition Framework; the code here only adds the debug panel's self-tests.
    public partial class ModEntry : IMod
    {
        public const string ModId = "night_expeditions";

        internal static ModLog Log;

        public void Init(ModManifest manifest)
        {
            Log = new ModLog(manifest);
        }

        public void OnEnable()
        {
#if SELFTEST
            LoadLog.Start();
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

#if SELFTEST
    // The framework calls this as it loads the packs, and the self-test buttons go in Night Expeditions' window of the debug
    // panel. Only a self-test build implements it, so an ordinary build needs nothing of the framework's but its data.
    public partial class ModEntry : ExpeditionFramework.Api.IExpeditionExtension
    {
        public void RegisterExpeditions(ExpeditionFramework.Api.IExpeditionRegistrar registrar)
        {
            try
            {
                SelfTest.Register(registrar);
            }
            catch (System.MissingMethodException)
            {
                // A framework older than its debug windows has no AddDebugAction: the buttons go in the Modding panel itself.
                SelfTest.RegisterInPanel();
            }
        }
    }
#endif
}
