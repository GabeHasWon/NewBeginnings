using NewBeginnings.Common.Crossmod;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace NewBeginnings.Common.PlayerBackgrounds.Containers;

internal class Warper : PlayerBackgroundContainer
{
    public class WarperPlayer : ModPlayer
    {
        public override void OnRespawn()
        {
            if (SubworldTooling.InSubworld || !Player.GetModPlayer<PlayerBackgroundPlayer>().HasBG("Warper"))
                return;

            Point16 pos = GetWarperSpawn();
            Player.SpawnX = pos.X;
            Player.SpawnY = pos.Y;
            Player.GetModPlayer<PlayerBackgroundPlayer>().SetOriginSpawn(pos);
        }
    }

    public override string LanguageKey => "Mods.NewBeginnings.Origins.Warper";
    public override MiscData Misc => new(100, 20, -1, ItemID.IronBroadsword, ItemID.IronPickaxe, ItemID.IronAxe, stars: 4, special: Language.GetText(LanguageKey + ".Special"));
    public override (int type, int stack)[] Inventory => [(ItemID.Torch, 25)];

    public override bool HasSpecialSpawn() => true;
    public override Point16 GetSpawnPosition() => GetWarperSpawn();

    private static Point16 GetWarperSpawn()
    {
        while (true)
        {
            Point16 pos = new(WorldGen.genRand.Next(Main.offLimitBorderTiles + 20, Main.maxTilesX - Main.offLimitBorderTiles - 20),
                WorldGen.genRand.Next(Main.offLimitBorderTiles + 20, Main.maxTilesY - Main.offLimitBorderTiles - 20));
            bool skip = false;

        skipLabel: for (int i = pos.X - 2; i < pos.X + 3; ++i)
            {
                for (int j = pos.Y - 2; j < pos.Y + 3; ++j)
                {
                    Tile tile = Main.tile[i, j];

                    if (tile.LiquidAmount > 0 && tile.LiquidType is LiquidID.Lava or LiquidID.Shimmer)
                    {
                        skip = true;
                        break skipLabel;
                    }
                }
            }

            if (skip)
                continue;

            if (!Collision.SolidCollision((pos - new Point16(2, 3)).ToWorldCoordinates(), 5 * 16, 7 * 6) && Collision.SolidCollision((pos - new Point16(0, -3)).ToWorldCoordinates(), 2 * 16, 2 * 16))
                return pos;
        }
    }
}
