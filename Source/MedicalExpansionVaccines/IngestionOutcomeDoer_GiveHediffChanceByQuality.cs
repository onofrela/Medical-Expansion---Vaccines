using RimWorld;
using Verse;
using System.Linq;
namespace MedicalExpansionVaccines
{
    public class IngestionOutcomeDoer_GiveHediffChanceByQuality : IngestionOutcomeDoer
    {
        public HediffDef hediffDef;
        public float baseProbability = 0.08f;
        public float baseSeverity = 0.5f;
        public BodyPartDef bodyPartDef;
        protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            float chance = baseProbability * QualityChanceMultiplierFor(ingested);
            if (chance <= 0f || !Rand.Chance(chance))
                return;
            BodyPartRecord bodyPart = bodyPartDef != null
                ? pawn.RaceProps.body.AllParts.FirstOrDefault(p => p.def == bodyPartDef)
                : null;
            Hediff hediff = HediffMaker.MakeHediff(hediffDef, pawn, bodyPart);
            hediff.Severity = baseSeverity;
            pawn.health.AddHediff(hediff);
        }
        private static float QualityChanceMultiplierFor(Thing thing)
        {
            if (VaccinesMod.Settings == null || !VaccinesMod.Settings.enableQualityVariance)
            {
                return 1f;
            }
            CompQuality comp = thing?.TryGetComp<CompQuality>();
            if (comp == null) return 1f;
            switch (comp.Quality)
            {
                case QualityCategory.Awful:      return 2.5f;
                case QualityCategory.Poor:       return 1.5f;
                case QualityCategory.Normal:     return 1.0f;
                case QualityCategory.Good:       return 0.6f;
                case QualityCategory.Excellent:  return 0.3f;
                case QualityCategory.Masterwork: return 0.1f;
                case QualityCategory.Legendary:  return 0.0f;
                default:                         return 1.0f;
            }
        }
    }
}