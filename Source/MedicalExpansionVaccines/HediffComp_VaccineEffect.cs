using RimWorld;
using UnityEngine;
using Verse;
namespace MedicalExpansionVaccines
{
    public class HediffCompProperties_VaccineEffect : HediffCompProperties
    {
        public float immunityBoostFactor = 5f;
        public float directSeverityDecayPerDay = 0.3f;
        public float maxDiseaseSeverity = 0.5f;
        public float nonImmunityTickMultiplier = 0.1f;
        public string linkedDiseaseDefName = null;
        public bool forceDirectDecay = false;
        public HediffCompProperties_VaccineEffect()
        {
            compClass = typeof(HediffComp_VaccineEffect);
        }
    }
    public class HediffComp_VaccineEffect : HediffComp
    {
        private HediffCompProperties_VaccineEffect Props =>
            (HediffCompProperties_VaccineEffect)props;
        private HediffDef _linkedDiseaseDef;
        private bool _linkedDiseaseResolved;
        private HediffDef LinkedDiseaseDef
        {
            get
            {
                if (_linkedDiseaseResolved)
                    return _linkedDiseaseDef;
                _linkedDiseaseResolved = true;
                string lookup = Props.linkedDiseaseDefName;
                if (lookup.NullOrEmpty())
                {
                    string defName = parent.def.defName;
                    string[] prefixes = { "NanoVaccinated_", "AnimalVaccinated_", "ArchoVaccinated_", "Vaccinated_" };
                    foreach (string prefix in prefixes)
                    {
                        if (defName.StartsWith(prefix))
                        {
                            lookup = defName.Substring(prefix.Length);
                            break;
                        }
                    }
                }
                if (!lookup.NullOrEmpty())
                    _linkedDiseaseDef = DefDatabase<HediffDef>.GetNamedSilentFail(lookup);
                return _linkedDiseaseDef;
            }
        }
        public override void CompPostTick(ref float severityAdjustment)
        {
            Pawn pawn = parent.pawn;
            HediffDef diseaseDef = LinkedDiseaseDef;
            if (diseaseDef == null || pawn?.health?.hediffSet == null)
                return;
            Hediff diseaseHediff = pawn.health.hediffSet.GetFirstHediffOfDef(diseaseDef);
            if (diseaseHediff == null)
                return;
            if (diseaseHediff.Severity > Props.maxDiseaseSeverity)
                diseaseHediff.Severity = Props.maxDiseaseSeverity;
            bool hasImmunity = diseaseDef.CompProps<HediffCompProperties_Immunizable>() != null;
            if (!hasImmunity || Props.forceDirectDecay)
            {
                if (Props.directSeverityDecayPerDay > 0f)
                {
                    float decayThisTick = Props.directSeverityDecayPerDay / 60000f;
                    diseaseHediff.Severity = Mathf.Max(0f, diseaseHediff.Severity - decayThisTick);
                }
                float m = Props.nonImmunityTickMultiplier;
                if (m > 0f && m < 1f)
                {
                    HediffComp_Disappears disappears = diseaseHediff.TryGetComp<HediffComp_Disappears>();
                    if (disappears != null && disappears.ticksToDisappear > 0)
                    {
                        int extraTicks = Mathf.RoundToInt((1f / m) - 1f);
                        disappears.ticksToDisappear = Mathf.Max(0, disappears.ticksToDisappear - extraTicks);
                    }
                }
                if (!hasImmunity) return;
            }
            if (Props.immunityBoostFactor <= 1f)
                return;
            ImmunityHandler immunity = pawn.health.immunity;
            if (immunity == null)
                return;
            ImmunityRecord record = immunity.GetImmunityRecord(diseaseDef);
            if (record == null)
                return;
            HediffCompProperties_Immunizable immunProps =
                diseaseDef.CompProps<HediffCompProperties_Immunizable>();
            if (immunProps == null)
                return;
            float naturalGainPerDay = immunProps.immunityPerDaySick;
            if (naturalGainPerDay <= 0f)
                return;
            float pawnStatValue = pawn.GetStatValue(StatDefOf.ImmunityGainSpeed);
            float extraPerTick = naturalGainPerDay
                * (Props.immunityBoostFactor - 1f)
                * pawnStatValue
                / 60000f;
            record.immunity = Mathf.Min(1f, record.immunity + extraPerTick);
        }
    }
}