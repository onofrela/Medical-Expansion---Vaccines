using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    public class HediffCompProperties_ArchoTrojanWatcher : HediffCompProperties
    {
        public string hostileHediffDefName;
        public HediffDef beneficialHediffDef;
        public bool removeSelfOnActivation = false;
        public string activationLetterLabelKey;
        public string activationLetterDescKey;
        public LetterDef activationLetterDef;
        public HediffCompProperties_ArchoTrojanWatcher()
        {
            compClass = typeof(HediffComp_ArchoTrojanWatcher);
        }
    }
    public class HediffComp_ArchoTrojanWatcher : HediffComp
    {
        private HediffCompProperties_ArchoTrojanWatcher Props =>
            (HediffCompProperties_ArchoTrojanWatcher)props;
        public override void CompPostTick(ref float severityAdjustment)
        {
            if (!Pawn.IsHashIntervalTick(250)) return;
            TryActivate();
        }
        private void TryActivate()
        {
            if (Props.hostileHediffDefName.NullOrEmpty()) return;
            HediffDef hostileDef = DefDatabase<HediffDef>.GetNamedSilentFail(Props.hostileHediffDefName);
            if (hostileDef == null) return;
            Hediff hostile = Pawn.health.hediffSet.GetFirstHediffOfDef(hostileDef);
            if (hostile == null) return;
            Pawn.health.RemoveHediff(hostile);
            if (Props.beneficialHediffDef != null &&
                Pawn.health.hediffSet.GetFirstHediffOfDef(Props.beneficialHediffDef) == null)
            {
                Hediff integration = HediffMaker.MakeHediff(Props.beneficialHediffDef, Pawn);
                integration.Severity = Props.beneficialHediffDef.initialSeverity;
                Pawn.health.AddHediff(integration);
            }
            if (!Props.activationLetterLabelKey.NullOrEmpty())
            {
                LetterDef letterDef = Props.activationLetterDef ?? LetterDefOf.NegativeEvent;
                string label = Props.activationLetterLabelKey.Translate();
                string desc = Props.activationLetterDescKey.NullOrEmpty()
                    ? ""
                    : Props.activationLetterDescKey.Translate(Pawn.Named("PAWN"));
                Find.LetterStack.ReceiveLetter(label, desc, letterDef, Pawn);
            }
            if (Props.removeSelfOnActivation)
                Pawn.health.RemoveHediff(parent);
        }
    }
}