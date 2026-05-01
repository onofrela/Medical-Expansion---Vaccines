using Verse;
namespace MedicalExpansionVaccines
{
    public class HediffCompProperties_StabilizerTrigger : HediffCompProperties
    {
        public string hostileHediffDefName;
        public HediffDef processingHediffDef;
        public HediffCompProperties_StabilizerTrigger()
        {
            compClass = typeof(HediffComp_StabilizerTrigger);
        }
    }
    public class HediffComp_StabilizerTrigger : HediffComp
    {
        private HediffCompProperties_StabilizerTrigger Props =>
            (HediffCompProperties_StabilizerTrigger)props;
        public override void CompPostTick(ref float severityAdjustment)
        {
            if (!Pawn.IsHashIntervalTick(100)) return;
            if (Props.hostileHediffDefName.NullOrEmpty() || Props.processingHediffDef == null) return;
            HediffDef hostileDef = DefDatabase<HediffDef>.GetNamedSilentFail(Props.hostileHediffDefName);
            if (hostileDef == null) return;
            if (Pawn.health.hediffSet.GetFirstHediffOfDef(hostileDef) == null) return;
            if (Pawn.health.hediffSet.GetFirstHediffOfDef(Props.processingHediffDef) == null)
            {
                Hediff processing = HediffMaker.MakeHediff(Props.processingHediffDef, Pawn);
                processing.Severity = 1.0f;
                Pawn.health.AddHediff(processing);
            }
            Pawn.health.RemoveHediff(parent);
        }
    }
}