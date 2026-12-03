namespace PluginCode
{
    /// <summary>
    /// These hooks will only be included if the plugin's .csproj includes this shared project.
    /// </summary>
    internal static partial class Hooks
    {
        // [HarmonyPrefix]
        // [HarmonyPatch(typeof(SomeClass), nameof(SomeClass.SomeInstanceMethod))]
        // private static void SomeMethodPrefix(SomeClass __instance, int someParameter, ref int __result)
        // {
        //     ...
        // }

#if KKS
        // This patch will only be included for KKS-ExamplePlugin because of the KKS conditional compilation symbol (the symbol is defined in Directory.Build.props at line 51)
        // [HarmonyPrefix]
        // [HarmonyPatch(typeof(SomeClass), nameof(SomeClass.SomeInstanceMethod))]
        // private static void SomeMethodPrefix(SomeClass __instance, int someParameter, ref int __result)
        // {
        //     ...
        // } 
#endif
    }
}