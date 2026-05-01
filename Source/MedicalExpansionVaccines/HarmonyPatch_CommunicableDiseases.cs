using HarmonyLib;
using Verse;

namespace MedicalExpansionVaccines
{
    // Applied manually in VaccinesStartup — only when ONegative.CommunicableDiseases is loaded.
    // Postfix on HediffGiver_CommunicateDisease.getGermResistance to add disease-specific vaccine protection.
    public static class Patch_CDGermResistance
    {
        public static void Postfix(object __instance, Pawn pawn, ref float __result)
        {
            string diseaseDef = Traverse.Create(__instance).Field("diseaseDef").GetValue<string>();
            if (diseaseDef == null) return;

            float protection = GetVaccineProtection(pawn, diseaseDef);
            if (protection <= 0f) return;

            __result = System.Math.Min(100f, __result + protection);
        }

        private static float GetVaccineProtection(Pawn pawn, string diseaseDef)
        {
            if (HasHediff(pawn, "ArchoVaccinated_" + diseaseDef)) return 100f;
            if (HasHediff(pawn, "NanoVaccinated_"  + diseaseDef)) return 90f;
            if (HasHediff(pawn, "Vaccinated_"      + diseaseDef)) return 75f;
            return 0f;
        }

        private static bool HasHediff(Pawn pawn, string defName)
        {
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(defName);
            return def != null && pawn.health.hediffSet.HasHediff(def);
        }
    }
}
