using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;
namespace MedicalExpansionVaccines
{
    public class VaccineFridge : DefModExtension { }
    public class FridgeCoolingUtility
    {
        public static Dictionary<int, FridgeCoolingUtility> Cache = new Dictionary<int, FridgeCoolingUtility>();
        public List<CompPowerTrader> FridgeCache = new List<CompPowerTrader>();
        public bool[] FridgeGrid;
        private Map map;
        private static SimpleCurve powerCurve = new SimpleCurve
        {
            new CurvePoint(0f,  -0.1f),
            new CurvePoint(15f, -1f),
        };
        public FridgeCoolingUtility(Map map)
        {
            this.map = map;
            if (!Cache.ContainsKey(map.uniqueID))
                Cache.Add(map.uniqueID, this);
            FridgeGrid = new bool[map.info.NumCells];
        }
        public bool IsFridgeCell(IntVec3 c)
        {
            int index = c.z * map.info.Size.x + c.x;
            return index > -1 && index < FridgeGrid.Length && FridgeGrid[index];
        }
        public void UpdateFridgeGrid(CompPowerTrader trader)
        {
            CellRect rect = GenAdj.OccupiedRect(
                ((ThingComp)trader).parent.Position,
                ((ThingComp)trader).parent.Rotation,
                ((ThingComp)trader).parent.def.size);
            foreach (IntVec3 cell in rect)
                FridgeGrid[cell.z * map.info.Size.x + cell.x] = trader.PowerOn;
        }
        public void Tick()
        {
            int count = FridgeCache.Count;
            while (count-- > 0)
            {
                CompPowerTrader trader = FridgeCache[count];
                if (map != ((ThingComp)trader).parent.Map)
                {
                    FridgeCache.Remove(trader);
                    continue;
                }
                Room room = RegionAndRoomQuery.GetRoom((Thing)(object)((ThingComp)trader).parent, RegionType.Set_All);
                float temp = (room != null) ? room.Temperature : map.mapTemperature.OutdoorTemp;
                float powerOut = ((CompPower)trader).Props.PowerConsumption * powerCurve.Evaluate(temp);
                AccessTools.Field(typeof(CompPowerTrader), "powerOutputInt").SetValue(trader, powerOut);
                UpdateFridgeGrid(trader);
            }
        }
    }
    [HarmonyPatch(typeof(World), "FinalizeInit")]
    internal class Patch_MEV_World_FinalizeInit
    {
        private static void Postfix()
        {
            FridgeCoolingUtility.Cache = new Dictionary<int, FridgeCoolingUtility>();
        }
    }
    [HarmonyPatch(typeof(Map), "ConstructComponents")]
    internal class Patch_MEV_ConstructComponents
    {
        private static void Postfix(Map __instance)
        {
            if (__instance.uniqueID != -1 && __instance.info != null)
                new FridgeCoolingUtility(__instance);
        }
    }
    [HarmonyPatch(typeof(Game), "DeinitAndRemoveMap")]
    internal class Patch_MEV_DeinitAndRemoveMap
    {
        private static void Postfix(Map map)
        {
            if (map != null)
                FridgeCoolingUtility.Cache.Remove(map.uniqueID);
        }
    }
    [HarmonyPatch(typeof(GenTemperature), "GetTemperatureForCell")]
    [HarmonyPriority(800)]
    internal class Patch_MEV_GetTemperatureForCell
    {
        private static bool Prefix(Map map, IntVec3 c, ref float __result)
        {
            if (FridgeCoolingUtility.Cache.TryGetValue(map?.uniqueID ?? -1, out var utility)
                && utility.IsFridgeCell(c))
            {
                __result = -10f;
                return false;
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(CompPowerTrader), "PostSpawnSetup")]
    internal class Patch_MEV_PostSpawnSetup
    {
        private static void Postfix(CompPowerTrader __instance)
        {
            Map map = ((ThingComp)__instance).parent.Map;
            if (map != null
                && ((ThingComp)__instance).parent.def.HasModExtension<VaccineFridge>()
                && FridgeCoolingUtility.Cache.TryGetValue(map.uniqueID, out var utility))
            {
                utility.FridgeCache.Add(__instance);
                utility.UpdateFridgeGrid(__instance);
            }
        }
    }
    [HarmonyPatch(typeof(CompPowerTrader), "PostDeSpawn")]
    internal class Patch_MEV_PostDeSpawn
    {
        private static void Postfix(CompPowerTrader __instance, Map map)
        {
            if (map != null
                && FridgeCoolingUtility.Cache.TryGetValue(map.uniqueID, out var utility)
                && utility.FridgeCache.Contains(__instance))
            {
                AccessTools.Field(typeof(CompPowerTrader), "powerOnInt").SetValue(__instance, false);
                utility.UpdateFridgeGrid(__instance);
                utility.FridgeCache.Remove(__instance);
            }
        }
    }
    [HarmonyPatch(typeof(GoodwillSituationManager), "RecalculateAll")]
    internal class Patch_MEV_GoodwillSituationManager_RecalculateAll
    {
        private static void Postfix()
        {
            foreach (FridgeCoolingUtility utility in FridgeCoolingUtility.Cache.Values)
                utility.Tick();
        }
    }
}