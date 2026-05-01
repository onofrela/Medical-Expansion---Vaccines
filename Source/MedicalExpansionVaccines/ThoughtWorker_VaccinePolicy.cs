using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    public class ThoughtWorker_VaccinePolicy_Vaccinated : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            string preceptName = def.defName.Replace("_Vaccinated", "");
            if (!VaccineUtils.HasPrecept(p, preceptName)) return ThoughtState.Inactive;
            int count = VaccineUtils.CountVaccineHediffs(p);
            if (count <= 0) return ThoughtState.Inactive;
            if (count == 1) return ThoughtState.ActiveAtStage(0);
            if (count == 2) return ThoughtState.ActiveAtStage(1);
            return ThoughtState.ActiveAtStage(2);
        }
    }
    public class ThoughtWorker_VaccinePolicy_Unvaccinated : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (!VaccineUtils.HasPrecept(p, "VaccinePolicy_Required"))
                return ThoughtState.Inactive;
            return VaccineUtils.CountVaccineHediffs(p) == 0
                ? ThoughtState.ActiveDefault
                : ThoughtState.Inactive;
        }
    }
    public class ThoughtWorker_VaccinePolicy_ColonyUnvaccinated : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (!VaccineUtils.HasPrecept(p, "VaccinePolicy_Required"))
                return ThoughtState.Inactive;
            if (p.Map == null) return ThoughtState.Inactive;
            foreach (Pawn other in p.Map.mapPawns.FreeColonistsSpawned)
            {
                if (other != p && VaccineUtils.CountVaccineHediffs(other) == 0)
                    return ThoughtState.ActiveDefault;
            }
            return ThoughtState.Inactive;
        }
    }
    public class ThoughtWorker_VaccinePolicy_ColonyVaccinated : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (!VaccineUtils.HasPrecept(p, "VaccinePolicy_Prohibited"))
                return ThoughtState.Inactive;
            if (p.Map == null) return ThoughtState.Inactive;
            foreach (Pawn other in p.Map.mapPawns.FreeColonistsSpawned)
            {
                if (other != p && VaccineUtils.CountVaccineHediffs(other) > 0)
                    return ThoughtState.ActiveDefault;
            }
            return ThoughtState.Inactive;
        }
    }
    public class ThoughtWorker_VaccinePolicy_Required_Social : ThoughtWorker
    {
        protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn otherPawn)
        {
            if (!VaccineUtils.HasPrecept(p, "VaccinePolicy_Required"))
                return ThoughtState.Inactive;
            return VaccineUtils.CountVaccineHediffs(otherPawn) == 0
                ? ThoughtState.ActiveDefault
                : ThoughtState.Inactive;
        }
    }
    public class ThoughtWorker_VaccinePolicy_Prohibited_Social : ThoughtWorker
    {
        protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn otherPawn)
        {
            if (!VaccineUtils.HasPrecept(p, "VaccinePolicy_Prohibited"))
                return ThoughtState.Inactive;
            return VaccineUtils.CountVaccineHediffs(otherPawn) > 0
                ? ThoughtState.ActiveDefault
                : ThoughtState.Inactive;
        }
    }
}