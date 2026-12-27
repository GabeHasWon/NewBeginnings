using NewBeginnings.Common.Crossmod;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace NewBeginnings.Common.PlayerBackgrounds;

internal class PlayerBackgroundWorld : ModSystem
{
    public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
    {
        if (Main.LocalPlayer.GetModPlayer<PlayerBackgroundPlayer>().HasAnyBackground()) //Adds an origin's specific worldgen info
        {
            var data = Main.LocalPlayer.GetModPlayer<PlayerBackgroundPlayer>().BackgroundData;
            data.Delegates.ModifyWorldGenTasks(tasks);

            if (data.Delegates.HasSpecialSpawn())
                tasks.Add(new PassLegacy("Special Spawn", SetSpawnOrigin, 0.05f));
        }
    }

    private void SetSpawnOrigin(GenerationProgress progress, GameConfiguration configuration) => SetOriginSpawn(Main.LocalPlayer);

    public static Point16 SetOriginSpawn(Player player)
    {
        if (SubworldTooling.InSubworld)
            return Point16.NegativeOne;

        var data = player.GetModPlayer<PlayerBackgroundPlayer>().BackgroundData;

        if (data.Delegates.GetSpawnPosition is null)
            return Point16.NegativeOne;

        Point16 newSpawn = data.Delegates.GetSpawnPosition();

        if (newSpawn.X <= 0 || newSpawn.Y <= 0)
            return Point16.NegativeOne;

        player.GetModPlayer<PlayerBackgroundPlayer>().SetOriginSpawn(newSpawn);
        return newSpawn;
    }

    public override void PostWorldGen()
    {
        if (Main.LocalPlayer.GetModPlayer<PlayerBackgroundPlayer>().HasAnyBackground() && NPC.AnyNPCs(NPCID.Guide)) //Replaces guide if necessary
        {
            var data = Main.LocalPlayer.GetModPlayer<PlayerBackgroundPlayer>().BackgroundData;
            if (data.Misc.SpecialFirstNPCType != -1)
            {
                NPC npc = Main.npc[NPC.FindFirstNPC(NPCID.Guide)];
                npc.SetDefaults(data.Misc.SpecialFirstNPCType);
            }
        }
    }
}
