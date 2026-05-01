using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    public class HediffCompProperties_StabilizerProgression : HediffCompProperties
    {
        public string hostileHediffDefName;
        public HediffDef resultHediffDef;
        public float triggerBelowSeverity = 0.05f;
        public HediffCompProperties_StabilizerProgression()
        {
            compClass = typeof(HediffComp_StabilizerProgression);
        }
    }
    public class HediffComp_StabilizerProgression : HediffComp
    {
        private bool triggered = false;
        private HediffCompProperties_StabilizerProgression Props =>
            (HediffCompProperties_StabilizerProgression)props;
        public override void CompPostTick(ref float severityAdjustment)
        {
            if (triggered) return;
            if (parent.Severity + severityAdjustment <= Props.triggerBelowSeverity)
            {
                triggered = true;
                TriggerTransformation();
            }
        }
        private void TriggerTransformation()
        {
            if (Props.hostileHediffDefName.NullOrEmpty()) return;
            HediffDef hostileDef = DefDatabase<HediffDef>.GetNamedSilentFail(Props.hostileHediffDefName);
            if (hostileDef == null) return;
            Hediff hostile = Pawn.health.hediffSet.GetFirstHediffOfDef(hostileDef);
            if (hostile == null) return;
            Pawn.health.RemoveHediff(hostile);
            if (Props.resultHediffDef != null &&
                Pawn.health.hediffSet.GetFirstHediffOfDef(Props.resultHediffDef) == null)
            {
                Hediff result = HediffMaker.MakeHediff(Props.resultHediffDef, Pawn);
                result.Severity = 1.0f;
                Pawn.health.AddHediff(result);
            }
        }
    }
}