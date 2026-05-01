using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    [StaticConstructorOnStartup]
    public static class MedicalExpansionVaccinesHarmony
    {
        static MedicalExpansionVaccinesHarmony()
        {
            var harmony = new Harmony("onofre150.me.vaccines");
            MethodInfo getOptionsFor = AccessTools.Method(
                typeof(FloatMenuOptionProvider),
                nameof(FloatMenuOptionProvider.GetOptionsFor),
                new[] { typeof(Thing), typeof(FloatMenuContext) });
            if (getOptionsFor != null)
            {
                harmony.Patch(
                    getOptionsFor,
                    postfix: new HarmonyMethod(
                        typeof(Patch_FloatMenuOptionProvider_Ingest_AntiVaccinator),
                        nameof(Patch_FloatMenuOptionProvider_Ingest_AntiVaccinator.Postfix)));
            }
            else
            {
                Log.Error("[MedExpVaccines] Could not find FloatMenuOptionProvider.GetOptionsFor(Thing, FloatMenuContext). AntiVaccinator float-menu patch skipped.");
            }
            harmony.Patch(
                AccessTools.Method(
                    typeof(Pawn_DrugPolicyTracker),
                    nameof(Pawn_DrugPolicyTracker.AllowedToTakeScheduledEver)),
                postfix: new HarmonyMethod(
                    typeof(Patch_DrugPolicyTracker_AntiVaccinator),
                    nameof(Patch_DrugPolicyTracker_AntiVaccinator.Postfix)));
        }
    }
    public static class Patch_FloatMenuOptionProvider_Ingest_AntiVaccinator
    {
        public static void Postfix(FloatMenuOptionProvider __instance,
                                   Thing clickedThing, FloatMenuContext context,
                                   ref IEnumerable<FloatMenuOption> __result)
        {
            if (!(__instance is FloatMenuOptionProvider_Ingest)) return;
            if (!VaccineUtils.IsVaccineDef(clickedThing?.def?.defName)) return;
            Pawn pawn = context?.FirstSelectedPawn;
            if (pawn == null) return;
            string reason = VaccineUtils.GetVaccineBlockReason(pawn, clickedThing?.def);
            if (reason == null) return;
            __result = DisabledOptions(__result, reason);
        }
        private static IEnumerable<FloatMenuOption> DisabledOptions(
            IEnumerable<FloatMenuOption> source, string reason)
        {
            if (source == null) yield break;
            foreach (FloatMenuOption opt in source)
            {
                if (opt != null && opt.action != null)
                    yield return new FloatMenuOption(opt.Label + " (" + reason + ")", null);
                else
                    yield return opt;
            }
        }
    }
    public static class Patch_DrugPolicyTracker_AntiVaccinator
    {
        public static void Postfix(Pawn_DrugPolicyTracker __instance,
                                   ThingDef thingDef, ref bool __result)
        {
            if (!__result) return;
            if (!VaccineUtils.IsVaccineDef(thingDef?.defName)) return;
            Pawn pawn = __instance.pawn;
            if (pawn == null) return;
            if (VaccineUtils.GetVaccineBlockReason(pawn, thingDef) != null)
                __result = false;
        }
    }
    internal static class VaccineUtils
    {
        private static readonly string[] VaccinePrefixes =
        {
            "Vaccine_",
            "NanoVaccine_",
            "AnimalVaccine_",
            "ArchoVaccine_",
            "NanoNeutralizer_",
        };
        private static readonly string[] VaccinatedHediffPrefixes =
        {
            "Vaccinated_",
            "NanoVaccinated_",
            "ArchoVaccinated_",
            "AnimalVaccinated_",
            "NanoNeutralizer_",
            "NanoWatcher_",
            "ArchoTrojan_",
        };
        internal static bool IsVaccineDef(string defName)
        {
            if (defName == null) return false;
            foreach (string prefix in VaccinePrefixes)
                if (defName.StartsWith(prefix)) return true;
            return false;
        }
        internal static int CountVaccineHediffs(Pawn pawn)
        {
            var hediffs = pawn?.health?.hediffSet?.hediffs;
            if (hediffs == null) return 0;
            int count = 0;
            for (int i = 0; i < hediffs.Count; i++)
            {
                string defName = hediffs[i]?.def?.defName;
                if (defName == null) continue;
                foreach (string prefix in VaccinatedHediffPrefixes)
                {
                    if (defName.StartsWith(prefix))
                    {
                        count++;
                        break;
                    }
                }
            }
            return count;
        }
        internal static string GetVaccineBlockReason(Pawn pawn, ThingDef vaccineDef = null)
        {
            if (pawn.story?.traits != null &&
                pawn.story.traits.HasTrait(DefDatabase<TraitDef>.GetNamed("AntiVaccinator")))
                return "anti-vaccinator";
            if (HasProhibitedVaccinePrecept(pawn))
                return "vaccination prohibited";
            string hediffReason = GetHediffBlockReason(pawn, vaccineDef);
            if (hediffReason != null) return hediffReason;
            return null;
        }
        private static string GetHediffBlockReason(Pawn pawn, ThingDef vaccineDef)
        {
            if (vaccineDef == null) return null;
            string defName = vaccineDef.defName;
            if (defName.StartsWith("Vaccine_"))
            {
                string suffix = defName.Substring("Vaccine_".Length);
                if (PawnHasHediff(pawn, "Vaccinated_" + suffix))       return "already vaccinated";
                if (PawnHasHediff(pawn, "NanoVaccinated_" + suffix))    return "superior immunity active";
                if (PawnHasHediff(pawn, "ArchoVaccinated_" + suffix))   return "superior immunity active";
                return null;
            }
            if (defName.StartsWith("NanoVaccine_"))
            {
                string suffix = defName.Substring("NanoVaccine_".Length);
                if (PawnHasHediff(pawn, "NanoVaccinated_" + suffix))    return "already vaccinated";
                if (PawnHasHediff(pawn, "NanoVaccine_" + suffix + "_Disease")) return "already vaccinated";
                if (suffix == "MetalhorrorImplant" && PawnHasHediff(pawn, "NanoShieldWatcher_MetalhorrorImplant")) return "already vaccinated";
                if (PawnHasHediff(pawn, "NanoWatcher_" + suffix))       return "already vaccinated";
                if (PawnHasHediff(pawn, "ArchoVaccinated_" + suffix))   return "superior immunity active";
                if (PawnHasHediff(pawn, "NanoNeutralizer_" + suffix))   return "superior immunity active";
                if (PawnHasHediff(pawn, "ArchoTrojan_" + suffix))       return "superior immunity active";
                return null;
            }
            if (defName.StartsWith("ArchoVaccine_"))
            {
                string suffix = defName.Substring("ArchoVaccine_".Length);
                if (PawnHasHediff(pawn, "ArchoVaccinated_" + suffix))   return "already vaccinated";
                if (defName == "ArchoVaccine_Mechanites" &&
                    (HasAnyHediffWithPrefix(pawn, "ArchoTrojan_") ||
                     HasAnyHediffWithPrefix(pawn, "MEV_ArchoTrojan_")))
                    return "already vaccinated";
                return null;
            }
            if (defName.StartsWith("AnimalVaccine_"))
            {
                string suffix = defName.Substring("AnimalVaccine_".Length);
                if (PawnHasHediff(pawn, "AnimalVaccinated_" + suffix))  return "already vaccinated";
                return null;
            }
            if (defName.StartsWith("NanoNeutralizer_"))
            {
                string suffix = defName.Substring("NanoNeutralizer_".Length);
                if (PawnHasHediff(pawn, "NanoNeutralizer_" + suffix))   return "already vaccinated";
                if (suffix == "MetalhorrorImplant" && PawnHasHediff(pawn, "NanoNeutralizerWatcher_MetalhorrorImplant")) return "already vaccinated";
                if (PawnHasHediff(pawn, "NanoWatcher_" + suffix))       return "superior immunity active";
                if (PawnHasHediff(pawn, "ArchoTrojan_" + suffix))       return "superior immunity active";
                if (HasAnyHediffWithPrefix(pawn, "MEV_ArchoTrojan_"))   return "superior immunity active";
                return null;
            }
            return null;
        }
        private static bool PawnHasHediff(Pawn pawn, string hediffDefName)
        {
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(hediffDefName);
            return def != null && pawn.health.hediffSet.GetFirstHediffOfDef(def) != null;
        }
        private static bool HasAnyHediffWithPrefix(Pawn pawn, string prefix)
        {
            var hediffs = pawn?.health?.hediffSet?.hediffs;
            if (hediffs == null || prefix == null) return false;
            for (int i = 0; i < hediffs.Count; i++)
            {
                string defName = hediffs[i]?.def?.defName;
                if (defName != null && defName.StartsWith(prefix))
                    return true;
            }
            return false;
        }
        private static bool HasProhibitedVaccinePrecept(Pawn pawn)
        {
            return HasPrecept(pawn, "VaccinePolicy_Prohibited");
        }
        internal static bool HasPrecept(Pawn pawn, string preceptDefName)
        {
            if (!ModsConfig.IsActive("Ludeon.RimWorld.Ideology")) return false;
            var ideo = pawn.Ideo;
            if (ideo == null) return false;
            var precepts = ideo.PreceptsListForReading;
            if (precepts == null) return false;
            for (int i = 0; i < precepts.Count; i++)
            {
                if (precepts[i]?.def?.defName == preceptDefName)
                    return true;
            }
            return false;
        }
    }
}