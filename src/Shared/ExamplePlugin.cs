using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using KKAPI;
using KKAPI.Chara;

namespace ExamplePlugin
{
    [BepInPlugin(GUID, PluginName, Version)]
    // Tell BepInEx that this plugin needs ModdingAPI of at least the specified version.
    // If not found, this plugin will not be loaded and a warning will be shown.
    [BepInDependency(KoikatuAPI.GUID, KoikatuAPI.VersionConst)]
    public class ExamplePlugin : BaseUnityPlugin
    {
        /// <summary>
        /// Human-readable name of the plugin. In general, it should be short and concise.
        /// This is the name that is shown to the users who run BepInEx and to modders that inspect BepInEx logs. 
        /// </summary>
        public const string PluginName = Constants.Name;

        /// <summary>
        /// Unique ID of the plugin. Will be used as the default config file name.
        /// This must be a unique string that contains only characters a-z, 0-9 underscores (_) and dots (.)
        /// When creating Harmony patches or any persisting data, it's best to use this ID for easier identification.
        /// </summary>
        public const string GUID = "org.pluginid";

        /// <summary>
        /// Version of the plugin. Both GUID and Version fields should be public constants, so that other plugins can use them in BepInDependency attributes.
        /// The version is automatically taken from Directory.Build.props, so you only need to change it there.
        /// </summary>
        public const string Version = Constants.Version;

        internal static new ManualLogSource Logger;

        private ConfigEntry<bool> _exampleConfigEntry;

        private void Awake()
        {
            Logger = base.Logger;

            _exampleConfigEntry = Config.Bind("General", "Enable this plugin", true, "If false, this plugin will do nothing");

            if (_exampleConfigEntry.Value)
            {
                // Initialize Harmony and apply all patches in the Hooks class
                Harmony.CreateAndPatchAll(typeof(Hooks), GUID);

                // Register a custom controller using ModdingAPI. Useful for adding custom character-based
                // functionality to the game, especially if you want changes to be saved to the character card.
                CharacterApi.RegisterExtraBehaviour<ExampleCharacterController>(GUID);
            }
        }
    }

    public sealed class ExampleCharacterController : CharaCustomFunctionController
    {
        protected override void OnCardBeingSaved(GameMode currentGameMode)
        {
            throw new System.NotImplementedException();
        }

        protected override void OnReload(GameMode currentGameMode)
        {
            throw new System.NotImplementedException();
        }
    }
}
