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
            LoggerInstance.Msg("PogoPractice loaded");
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

    [HarmonyPatch(typeof(SaveSystem), "SaveData")]
    public static class DedupMedals
    {
        public static void Prefix(SaveSystem __instance)
        {
            var d = __instance.data;
            if (d == null) return;
            Dedup(d.medallions);
            Dedup(d.deliveredMedals);
        }

        static void Dedup(Il2CppSystem.Collections.Generic.List<int> list)
        {
            if (list == null) return;
            var seen = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < list.Count; i++)
            {
                if (!seen.Add(list[i])) { list.RemoveAt(i); i--; }
            }
        }
    }
}
