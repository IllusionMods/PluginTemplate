namespace ExamplePlugin
{
    /// <summary>
    /// This class contains all Harmony hooks for the plugin to keep things tidy.
    /// It is marked as partial because the Shared_AI-HS2 and Shared_KK-KKS projects will add additional hooks to this class if the plugin's .csproj includes those shared projects.
    /// </summary>
    internal static partial class Hooks
    {
        // [HarmonyPrefix]
        // [HarmonyPatch(typeof(SomeClass), nameof(SomeClass.SomeInstanceMethod))]
        // private static void SomeMethodPrefix(SomeClass __instance, int someParameter, ref int __result)
        // {
        //     ...
        // }
    }
}