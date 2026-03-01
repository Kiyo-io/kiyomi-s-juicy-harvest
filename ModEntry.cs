using System;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.TerrainFeatures;

namespace Kiyomi_s_Juicy_Harvest
{
    public class ModEntry : Mod
    {

        public override void Entry(IModHelper helper)
        {
            // Apply Harmony patches to remove fruit tree spacing restrictions
            var harmony = new Harmony(this.ModManifest.UniqueID);
            harmony.PatchAll(typeof(FruitTreePatches).Assembly);

            this.Monitor.Log("Fruit tree spacing restrictions removed!", LogLevel.Info);

            this.Monitor.Log("Kiyomi's Juicy Harvest loaded successfully!", LogLevel.Info);


            helper.Events.GameLoop.DayStarted += OnDayStarted;
        }


        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            //Loop through all game locations in the game at the start of each day
            foreach (var GameLocation in Game1.locations)
            {
                //Checking Farm location and Greenhouse
                if (GameLocation is Farm || GameLocation.Name == "Greenhouse")
                {
                    foreach (var pair in GameLocation.terrainFeatures.Pairs)
                    {
                        if (pair.Value is StardewValley.TerrainFeatures.FruitTree fruitTree)
                        {
                            //Set fruit trees to produce iridium quality fruit
                            //Quality is calculated from daysUntilMature: -337 or less = iridium (quality 4)
                            fruitTree.daysUntilMature.Value = -337;
                        }
                    }
                }
            }
        }
    }
}
    

