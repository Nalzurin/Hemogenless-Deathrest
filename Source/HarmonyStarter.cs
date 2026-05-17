using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Hibernation
{
    [StaticConstructorOnStartup]
    public static class HarmonyStarter
    {
        static HarmonyStarter()
        {
            var harmony = new HarmonyLib.Harmony("nalzurin.hibernation");
            harmony.PatchAll();
        }
    }
    [HarmonyPatch]
    public class PatchFoodHibernation
    {
        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Need_Food), "get_IsFrozen");
        }
        public static void Postfix(ref bool __result, Need_Food __instance)
        {
            if (!__result && __instance.pawn.Hibernating())
            {
                __result = true;
            }
        }

    }
}
