using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
namespace MedicalExpansionVaccines
{
    public class CompProperties_VaccineInfo : CompProperties
    {
        public float severityPerDay = 0.01f;
        public CompProperties_VaccineInfo()
        {
            compClass = typeof(CompVaccineInfo);
        }
    }
    public class CompVaccineInfo : ThingComp
    {
        private CompProperties_VaccineInfo Props => (CompProperties_VaccineInfo)props;
        private float? _resolvedSeverityPerDay;
        private bool _severityResolved;
        private float? TryGetSeverityPerDay()
        {
            if (_severityResolved)
                return _resolvedSeverityPerDay;
            _severityResolved = true;
            List<IngestionOutcomeDoer> doers = parent.def.ingestible?.outcomeDoers;
            if (doers != null)
            {
                foreach (IngestionOutcomeDoer doer in doers)
                {
                    HediffDef hediffDef = null;
                    if (doer is IngestionOutcomeDoer_GiveHediffByQuality qualityGiver)
                        hediffDef = qualityGiver.hediffDef;
                    else if (doer is IngestionOutcomeDoer_GiveHediff vanillaGiver)
                        hediffDef = vanillaGiver.hediffDef;
                    if (hediffDef != null)
                    {
                        HediffCompProperties_SeverityPerDay severityComp =
                            hediffDef.CompProps<HediffCompProperties_SeverityPerDay>();
                        if (severityComp != null)
                        {
                            _resolvedSeverityPerDay = Mathf.Abs(severityComp.severityPerDay);
                            return _resolvedSeverityPerDay;
                        }
                        break;
                    }
                }
            }
            _resolvedSeverityPerDay = null;
            return null;
        }
        public override string CompInspectStringExtra()
        {
            float? severityPerDay = TryGetSeverityPerDay();
            if (severityPerDay == null)
                return null;
            CompQuality cq = parent.TryGetComp<CompQuality>();
            if (cq == null)
            {
                float days = 1.0f / severityPerDay.Value;
                return "Protection duration: ~" + days.ToString("F0") + " days";
            }
            float multiplier = QualityMultiplierFor(cq.Quality);
            float daysWithQuality = multiplier / severityPerDay.Value;
            return "Protection duration: ~" + daysWithQuality.ToString("F0") + " days (" + cq.Quality.GetLabel().CapitalizeFirst() + " quality)";
        }
        private static float QualityMultiplierFor(QualityCategory quality)
        {
            switch (quality)
            {
                case QualityCategory.Awful:      return 0.6f;
                case QualityCategory.Poor:       return 0.8f;
                case QualityCategory.Normal:     return 1.0f;
                case QualityCategory.Good:       return 1.2f;
                case QualityCategory.Excellent:  return 1.4f;
                case QualityCategory.Masterwork: return 1.7f;
                case QualityCategory.Legendary:  return 2.0f;
                default:                         return 1.0f;
            }
        }
    }
}