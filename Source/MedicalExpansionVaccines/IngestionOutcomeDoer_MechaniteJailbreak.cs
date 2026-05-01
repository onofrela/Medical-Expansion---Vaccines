using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    public class IngestionOutcomeDoer_MechaniteJailbreak : IngestionOutcomeDoer
    {
        public string hostileHediffDefName;
        public HediffDef beneficialHediffDef;
        public HediffDef watcherHediffDef;
        protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            if (pawn?.health == null) return;
            if (watcherHediffDef != null &&
                pawn.health.hediffSet.GetFirstHediffOfDef(watcherHediffDef) == null)
            {
                Hediff watcher = HediffMaker.MakeHediff(watcherHediffDef, pawn);
                watcher.Severity = 1.0f;
                pawn.health.AddHediff(watcher);
            }
            if (!hostileHediffDefName.NullOrEmpty())
            {
                HediffDef hostileDef = DefDatabase<HediffDef>.GetNamedSilentFail(hostileHediffDefName);
                if (hostileDef != null)
                {
                    Hediff hostile = pawn.health.hediffSet.GetFirstHediffOfDef(hostileDef);
                    if (hostile != null)
                    {
                        pawn.health.RemoveHediff(hostile);
                        if (beneficialHediffDef != null &&
                            pawn.health.hediffSet.GetFirstHediffOfDef(beneficialHediffDef) == null)
                        {
                            Hediff integration = HediffMaker.MakeHediff(beneficialHediffDef, pawn);
                            integration.Severity = beneficialHediffDef.initialSeverity;
                            pawn.health.AddHediff(integration);
                        }
                    }
                }
            }
        }
    }
}