using RimWorld;
using Verse;
using System.Linq;
namespace MedicalExpansionVaccines
{
    public class IngestionOutcomeDoer_GiveHediffByQuality : IngestionOutcomeDoer
    {
        public HediffDef hediffDef;
        public float baseSeverity = 1.0f;
        public BodyPartDef bodyPartDef;
        protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            float severity = baseSeverity * QualityMultiplierFor(ingested);
            BodyPartRecord bodyPart = bodyPartDef != null
                ? pawn.RaceProps.body.AllParts.FirstOrDefault(p => p.def == bodyPartDef)
                : null;
            Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(hediffDef);
            if (existing != null)
            {
                if (severity > existing.Severity)
                    existing.Severity = severity;
            }
            else
            {
                Hediff hediff = HediffMaker.MakeHediff(hediffDef, pawn, bodyPart);
                hediff.Severity = severity;
                pawn.health.AddHediff(hediff);
            }
        }
        private static float QualityMultiplierFor(Thing thing)
        {
            if (VaccinesMod.Settings == null || !VaccinesMod.Settings.enableQualityVariance)
            {
                return 1f;
            }
            CompQuality comp = thing?.TryGetComp<CompQuality>();
            if (comp == null) return 1f;
            switch (comp.Quality)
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