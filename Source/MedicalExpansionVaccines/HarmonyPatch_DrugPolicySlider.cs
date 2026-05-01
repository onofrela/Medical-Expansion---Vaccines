using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
namespace MedicalExpansionVaccines
{
    [HarmonyPatch(typeof(Dialog_ManageDrugPolicies), "DoEntryRow")]
    public static class Patch_DrugPolicyFrequencySlider
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (var instr in instructions)
            {
                if (instr.opcode == OpCodes.Ldc_R4 && (float)instr.operand == 25f)
                    yield return new CodeInstruction(OpCodes.Ldc_R4, 120f);
                else
                    yield return instr;
            }
        }
    }
}