using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace NewBeginnings.Common.PlayerBackgrounds.Containers;

internal class Landlord : PlayerBackgroundContainer
{
    public class LandlordPlayer : ModPlayer
    {
        public override void ResetEffects()
        {
            if (Player.GetModPlayer<PlayerBackgroundPlayer>().HasBG("Landlord"))
            {
                Player.moveSpeed *= 0.9f;
                Player.GetDamage(DamageClass.Generic) -= 0.15f;
                Player.jumpSpeed *= 0.95f;
                Player.statLifeMax2 = (int)(Player.statLifeMax2 * 0.9f);
                Player.statManaMax2 = (int)(Player.statManaMax2 * 0.9f);
                Player.statDefense -= 5;
                Player.blockRange--;
            }
        }
    }

    public override string LanguageKey => "Mods.NewBeginnings.Origins.Landlord";
    public override (int type, int stack)[] Inventory => [(ItemID.GoldCoin, 5)];
    public override MiscData Misc => new(100, 20, NPCID.TaxCollector, stars: 4, special: Language.GetText(LanguageKey + ".Special"));

    public override void ModifyWorldGenTasks(List<GenPass> list)
    {
        list.Add(new PassLegacy("Landlord Hut", (progress, _) =>
        {
            Point size = new(WorldGen.genRand.Next(12, 19), WorldGen.genRand.Next(6, 11));
            Point origin = new(Main.spawnTileX - size.X / 2, Main.spawnTileY - size.Y + 2);
            Shapes.Rectangle shape = new(size.X, size.Y);
            ShapeData data = new();

            WorldUtils.Gen(origin, shape, Actions.Chain(new Actions.PlaceWall(WallID.Wood).Output(data), new Actions.ClearTile(true), new Modifiers.Dither(0.6f), new Actions.ClearWall(),
                new Modifiers.Dither(0.1f), new Actions.PlaceTile(TileID.Cobweb)));
            WorldUtils.Gen(origin, new ModShapes.InnerOutline(data), Actions.Chain(new Actions.ClearTile(), new Actions.ClearWall(), new Actions.PlaceTile(TileID.WoodBlock), 
                new Modifiers.Dither(0.5f), new Actions.ClearTile(), new Actions.PlaceTile(TileID.Stone), new Modifiers.Dither(0.3f), new Actions.ClearTile(), 
                new Actions.PlaceTile(TileID.Dirt), new Modifiers.Dither(0.1f), new Actions.ClearTile(), new Modifiers.Dither(0.25f), new Actions.PlaceTile(TileID.PoopBlock)));
        }));
    }
}
