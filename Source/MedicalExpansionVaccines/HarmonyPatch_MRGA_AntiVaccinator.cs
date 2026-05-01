using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MedicalExpansionVaccines
{
    // Gives MRGA "patriotic rednecks" (K4G_Murica) a 25% chance of spawning with AntiVaccinator.
    // Skips entirely if MRGA is not loaded.
    [HarmonyPatch(typeof(PawnGenerator), nameof(PawnGenerator.GeneratePawn), new[] { typeof(PawnGenerationRequest) })]
    public static class Patch_PawnGenerator_MRGA_AntiVaccinator
    {
        private static readonly bool mrga_active = ModsConfig.IsActive("K4G.Murica");
        private static TraitDef antiVaccinatorDef;
        private static FactionDef muricaFactionDef;

        public static void Postfix(Pawn __result)
        {
            if (!mrga_active) return;
            if (__result?.story?.traits == null) return;

            muricaFactionDef ??= DefDatabase<FactionDef>.GetNamedSilentFail("K4G_Murica");
            if (__result.Faction?.def != muricaFactionDef) return;

            antiVaccinatorDef ??= DefDatabase<TraitDef>.GetNamedSilentFail("AntiVaccinator");
            if (antiVaccinatorDef == null) return;

            if (__result.story.traits.HasTrait(antiVaccinatorDef)) return;
            if (HasConflictingExclusionTag(__result.story.traits.allTraits, antiVaccinatorDef)) return;

            if (Rand.Value < 0.25f)
                __result.story.traits.GainTrait(new Trait(antiVaccinatorDef));
        }

        private static bool HasConflictingExclusionTag(List<Trait> traits, TraitDef def)
        {
            if (def.exclusionTags == null) return false;
            for (int i = 0; i < traits.Count; i++)
            {
                List<string> otherTags = traits[i].def.exclusionTags;
                if (otherTags == null) continue;
                for (int j = 0; j < def.exclusionTags.Count; j++)
                    if (otherTags.Contains(def.exclusionTags[j]))
                        return true;
            }
            return false;
        }
    }
}
