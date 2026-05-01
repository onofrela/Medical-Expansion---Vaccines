using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    public class ThoughtWorker_AntiVaccinatorVaccinated : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (p.story?.traits == null)
                return ThoughtState.Inactive;
            if (!p.story.traits.HasTrait(DefDatabase<TraitDef>.GetNamed("AntiVaccinator")))
                return ThoughtState.Inactive;
            var hediffs = p.health?.hediffSet?.hediffs;
            if (hediffs == null)
                return ThoughtState.Inactive;
            for (int i = 0; i < hediffs.Count; i++)
            {
                string defName = hediffs[i].def.defName;
                if (defName.StartsWith("Vaccinated_") ||
                    defName.StartsWith("NanoVaccinated_") ||
                    defName.StartsWith("ArchoVaccinated_") ||
                    defName.StartsWith("AnimalVaccinated_") ||
                    defName.StartsWith("NanoWatcher_") ||
                    defName.StartsWith("MechaniteIntegration_"))
                    return ThoughtState.ActiveDefault;
            }
            return ThoughtState.Inactive;
        }
    }
}