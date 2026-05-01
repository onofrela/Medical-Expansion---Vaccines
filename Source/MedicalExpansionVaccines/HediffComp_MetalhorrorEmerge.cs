using RimWorld;
using System;
using System.Reflection;
using Verse;
namespace MedicalExpansionVaccines
{
    public class HediffCompProperties_MetalhorrorEmerge : HediffCompProperties
    {
        public string metalhorrorKindDefName = "Metalhorror";
        public float triggerAtSeverity = 0.97f;
        public string emergenceLetterLabelKey;
        public string emergenceLetterDescKey;
        public HediffCompProperties_MetalhorrorEmerge()
        {
            compClass = typeof(HediffComp_MetalhorrorEmerge);
        }
    }
    public class HediffComp_MetalhorrorEmerge : HediffComp
    {
        private bool triggered = false;
        private HediffCompProperties_MetalhorrorEmerge Props =>
            (HediffCompProperties_MetalhorrorEmerge)props;
        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref triggered, "metalhorrorEmergeTriggered", false);
        }
        public override void CompPostTick(ref float severityAdjustment)
        {
            if (triggered) return;
            if (!Pawn.IsHashIntervalTick(250)) return;
            if (parent.Severity >= Props.triggerAtSeverity)
            {
                triggered = true;
                TriggerEmergence();
            }
        }
        private void TriggerEmergence()
        {
            Pawn pawn = Pawn;
            if (pawn == null || !pawn.Spawned || pawn.Map == null) return;
            if (TryVanillaEmergence(pawn))
            {
                pawn.health.RemoveHediff(parent);
                if (!pawn.Dead)
                    pawn.Kill(new DamageInfo(DamageDefOf.Cut, 99999f, 0f, -1f, null));
                return;
            }
            DirectSpawnMetalhorror(pawn);
            pawn.health.RemoveHediff(parent);
        }
        private bool TryVanillaEmergence(Pawn pawn)
        {
            HediffDef implantDef = DefDatabase<HediffDef>.GetNamedSilentFail("MetalhorrorImplant");
            if (implantDef?.hediffClass == null) return false;
            Hediff tempImplant = HediffMaker.MakeHediff(implantDef, pawn);
            pawn.health.AddHediff(tempImplant);
            MethodInfo emergeMethod = implantDef.hediffClass.GetMethod(
                "Emerge",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (emergeMethod == null)
            {
                pawn.health.RemoveHediff(tempImplant);
                return false;
            }
            try
            {
                ParameterInfo[] parameters = emergeMethod.GetParameters();
                if (parameters.Length == 0)
                    emergeMethod.Invoke(tempImplant, null);
                else if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                    emergeMethod.Invoke(tempImplant, new object[] { "NanoVaccineFailure" });
                else
                {
                    pawn.health.RemoveHediff(tempImplant);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Warning("[MEV] HediffComp_MetalhorrorEmerge: vanilla emerge failed: " + ex.Message);
                pawn.health.RemoveHediff(tempImplant);
                return false;
            }
        }
        private void DirectSpawnMetalhorror(Pawn pawn)
        {
            PawnKindDef kind = PawnKindDef.Named(Props.metalhorrorKindDefName);
            if (kind == null)
            {
                Log.Warning("[MEV] HediffComp_MetalhorrorEmerge: PawnKindDef '" + Props.metalhorrorKindDefName + "' not found.");
                return;
            }
            float immunity = pawn.health.immunity?.GetImmunityRecord(parent.def)?.immunity ?? 0f;
            Faction faction = null;
            foreach (Faction f in Find.FactionManager.AllFactions)
            {
                if (f.def.defName == "Entities") { faction = f; break; }
            }
            PawnGenerationRequest request = new PawnGenerationRequest(
                kind, faction, PawnGenerationContext.NonPlayer,
                -1, forceGenerateNewPawn: true, canGeneratePawnRelations: false);
            Pawn metalhorror = PawnGenerator.GeneratePawn(request);
            metalhorror.ageTracker.AgeBiologicalTicks = 0;
            metalhorror.ageTracker.AgeChronologicalTicks = 0;
            IntVec3 spawnCell = CellFinder.RandomClosewalkCellNear(pawn.Position, pawn.Map, 2, null);
            GenSpawn.Spawn(metalhorror, spawnCell, pawn.Map);
            if (immunity > 0.05f)
            {
                float metalhorrorDamage = immunity * 45f;
                metalhorror.TakeDamage(new DamageInfo(DamageDefOf.Cut, metalhorrorDamage, 1f, -1f, pawn));
            }
            pawn.TakeDamage(new DamageInfo(DamageDefOf.Cut, 12f, 1f, -1f, metalhorror));
            pawn.TakeDamage(new DamageInfo(DamageDefOf.Cut, 9f, 1f, -1f, metalhorror));
            SendEmergenceLetter(pawn);
            if (!pawn.Dead)
                pawn.Kill(new DamageInfo(DamageDefOf.Cut, 99999f, 0f, -1f, metalhorror));
        }
        private void SendEmergenceLetter(Pawn pawn)
        {
            string labelKey = Props.emergenceLetterLabelKey;
            string descKey = Props.emergenceLetterDescKey;
            if (labelKey.NullOrEmpty()) return;
            string label = labelKey.Translate();
            string desc = descKey.NullOrEmpty() ? "" : descKey.Translate(pawn.Named("PAWN"));
            Find.LetterStack.ReceiveLetter(label, desc, LetterDefOf.ThreatBig, pawn);
        }
    }
}