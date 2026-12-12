using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(PogoPractice.Core), "PogoPractice", "1.0.0", "chufran")]
[assembly: MelonGame(null, null)]

namespace PogoPractice
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("PogoPractice cargado");
        }
    }

    [HarmonyPatch(typeof(MedallionsManager), "LoadMedalsFromSave")]
    public static class SkipMedalLoad
    {
        public static bool Prefix() => false;
    }

    [HarmonyPatch(typeof(BonusDoor), "ActivateFromSave")]
    public static class SkipDoorLoad
    {
        public static bool Prefix() => false;
    }
}
