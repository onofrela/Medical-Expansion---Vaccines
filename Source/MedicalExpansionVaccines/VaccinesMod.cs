using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
namespace MedicalExpansionVaccines
{
    public class VaccinesModSettings : ModSettings
    {
        public bool enableQualityVariance = false;
        public override void ExposeData()
        {
            Scribe_Values.Look(ref enableQualityVariance, "enableQualityVariance", false);
            base.ExposeData();
        }
    }
    public class VaccinesMod : Mod
    {
        public static VaccinesModSettings Settings;
        public VaccinesMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<VaccinesModSettings>();
        }
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled(
                "MEV_EnableQualityVariance".Translate(),
                ref Settings.enableQualityVariance,
                "MEV_EnableQualityVarianceDesc".Translate()
            );
            listing.End();
        }
        public override string SettingsCategory() => "Medical Expansion - Vaccines";
        public override void WriteSettings()
        {
            base.WriteSettings();
            ApplyQualitySettings();
        }
        internal static void ApplyQualitySettings()
        {
            bool enabled = Settings?.enableQualityVariance == true;
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
            {
                if (!IsVaccineDef(def)) continue;
                CompProperties existing = def.comps?.Find(c => c.compClass == typeof(CompQuality));
                if (enabled && existing == null)
                {
                    def.comps.Add(new CompProperties { compClass = typeof(CompQuality) });
                }
                else if (!enabled && existing != null)
                {
                    def.comps.Remove(existing);
                }
            }
        }
        private static bool IsVaccineDef(ThingDef def)
        {
            return def.defName != null
                && (def.defName.StartsWith("Vaccine_")
                    || def.defName.StartsWith("NanoVaccine_")
                    || def.defName.StartsWith("NanoNeutralizer_")
                    || def.defName.StartsWith("AnimalVaccine_")
                    || def.defName.StartsWith("MEV_MechaniteStabilizer_"));
        }
    }
    [StaticConstructorOnStartup]
    public static class VaccinesStartup
    {
        static VaccinesStartup()
        {
            var harmony = new Harmony("onofre150.me.vaccines");
            harmony.PatchAll();
            VaccinesMod.ApplyQualitySettings();
            TryPatchCommunicableDiseases(harmony);
        }

        private static void TryPatchCommunicableDiseases(Harmony harmony)
        {
            if (!ModsConfig.IsActive("ONegative.CommunicableDiseases")) return;

            var cdType = AccessTools.TypeByName("CommunicableDiseases.HediffGiver_CommunicateDisease");
            if (cdType == null) return;

            var original = AccessTools.Method(cdType, "getGermResistance");
            var postfix  = AccessTools.Method(typeof(Patch_CDGermResistance), nameof(Patch_CDGermResistance.Postfix));
            harmony.Patch(original, postfix: new HarmonyMethod(postfix));
        }
    }
}