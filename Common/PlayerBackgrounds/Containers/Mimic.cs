using Terraria.ID;

namespace NewBeginnings.Common.PlayerBackgrounds.Containers;

internal class Mimic : PlayerBackgroundContainer
{
    public override string LanguageKey => "Mods.NewBeginnings.Origins.Mimic";
    public override (int type, int stack)[] Inventory => [(ItemID.Torch, 15)];
}
