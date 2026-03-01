using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;

namespace Kiyomi_s_Juicy_Harvest
{
    //Harmony patches for fruit tree spacing
    internal class FruitTreePatches
    {

        //Patch to allow fruit trees to be planted next to each other by stopping the original method from checking for nearby trees.
        [HarmonyPatch(typeof(FruitTree), nameof(FruitTree.IsTooCloseToAnotherTree))]


        public class IsTooCloseToAnotherTree_Patch
        {
            //Prefix patch method that always returns false, allowing trees to be planted anywhere
            public static bool Prefix(ref bool __result)
            {
                __result = false; // Trees are never too close
                return false; // Skip original method
            }
        }

        //Patch to prevent growth blocking warnings for fruit trees by stopping the original method from checking for growth blockers.

        [HarmonyPatch(typeof(FruitTree), nameof(FruitTree.IsGrowthBlocked))]
        public class IsGrowthBlocked_Patch
        {
            //Prefix patch method that always returns false, allowing trees to grow anywhere
            public static bool Prefix(ref bool __result)
            {
                __result = false; // Growth is never blocked
                return false; // Skip original method
            }
        }
    }
}
