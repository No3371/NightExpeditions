namespace NightExpeditionsReborn
{
    // The game loads only mods that ship a DLL with an IMod class. Everything else is data for the Expedition Framework.
    public class ModEntry : IMod
    {
        public void Init(ModManifest manifest) { }
        public void OnEnable() { }
        public void OnDisable() { }
    }
}
