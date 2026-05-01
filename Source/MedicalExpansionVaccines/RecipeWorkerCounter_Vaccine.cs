using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
namespace MedicalExpansionVaccines
{
    [HarmonyPatch(typeof(RecipeWorkerCounter), nameof(RecipeWorkerCounter.CountProducts))]
    static class Patch_RecipeWorkerCounter_CountProducts
    {
        static void Postfix(Bill_Production bill, ref int __result)
        {
            if (bill?.recipe?.products == null || bill.recipe.products.Count == 0)
                return;
            ThingDef productDef = bill.recipe.products[0].thingDef;
            if (productDef?.thingCategories == null)
                return;
            bool isVaccine = false;
            foreach (ThingCategoryDef cat in productDef.thingCategories)
            {
                ThingCategoryDef current = cat;
                while (current != null)
                {
                    if (current.defName == "MEV_VaccinesCategory")
                    {
                        isVaccine = true;
                        break;
                    }
                    current = current.parent;
                }
                if (isVaccine) break;
            }
            if (!isVaccine) return;
            Map map = bill.Map;
            if (map == null) return;
            __result = map.listerThings.ThingsOfDef(productDef).Sum(t => t.stackCount);
        }
    }
}