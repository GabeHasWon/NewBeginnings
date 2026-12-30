using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NewBeginnings.Common.PlayerBackgrounds;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader.UI;
using Terraria.ModLoader.UI.Elements;
using Terraria.UI;
using Terraria.UI.Chat;

namespace NewBeginnings.Common.UI;

#nullable enable

internal class UICountsAs : UIState
{
    private readonly HashSet<string> CountsAsCollection;
    private readonly Action OnReturn;
    private readonly Player Player;

    private string? _hoverName = null;
    private string? _hover = null;

    public UICountsAs(HashSet<string> countsAsCollection, Player player, Action onReturn)
    {
        CountsAsCollection = countsAsCollection;
        OnReturn = onReturn;
        Player = player;

        Setup();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);

        if (_hover is not null)
        {
            Vector2 pos = Main.MouseScreen + new Vector2(28, 0);
            Vector2 size = ChatManager.GetStringSize(FontAssets.MouseText.Value, _hover, Vector2.One);
            Utils.DrawInvBG(spriteBatch, new Rectangle((int)pos.X - 8, (int)pos.Y - 8, (int)size.X + 16, (int)size.Y + 48), new Color(63, 65, 151, 255) * 0.9f);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, _hoverName, pos, Main.MouseTextColorReal, 0f, Vector2.Zero, new Vector2(0.6f));
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, _hover, pos + new Vector2(0, 36), Main.MouseTextColorReal, 0f, Vector2.Zero, Vector2.One);
        }

        _hover = null;
    }

    private void Setup()
    {
        const int TopHeight = 80;

        var panel = new UIPanel()
        {
            Width = StyleDimension.FromPixels(720),
            Height = StyleDimension.FromPixels(260),
            HAlign = 0.5f,
            VAlign = 0.5f,
        };
        Append(panel);

        UIOriginSelection.AddCharacterPreview(panel, Player);

        var back = new UIButton<string>(Language.GetTextValue("UI.Back"), 0.7f, true)
        {
            Width = StyleDimension.FromPixels(100),
            Height = StyleDimension.FromPixels(60),
            HAlign = 0.5f,
            VAlign = 0.5f,
            Top = StyleDimension.FromPixels(164)
        };

        back.OnLeftClick += (_, _) => OnReturn();
        Append(back);

        var gridPanel = new UIPanel()
        {
            Width = StyleDimension.FromPixelsAndPercent(-28, 1),
            Height = StyleDimension.FromPixelsAndPercent(-TopHeight, 1f),
            VAlign = 1,
        };

        panel.Append(gridPanel);

        var grid = new UIGrid()
        {
            Width = StyleDimension.Fill,
            Height = StyleDimension.Fill,
        };
        gridPanel.Append(grid);

        PopulateList(grid, false);

        var scroll = new UIScrollbar()
        {
            Width = StyleDimension.FromPixels(20),
            Height = StyleDimension.FromPixelsAndPercent(-TopHeight, 1),
            HAlign = 1f,
            VAlign = 1f
        };
        grid.SetScrollbar(scroll);
        panel.Append(scroll);

        panel.Append(new UIText(Language.GetText("Mods.NewBeginnings.UI.Mimicry.Title"), 0.8f, true) { HAlign = 0.5f });
        panel.Append(new UIText(Language.GetText("Mods.NewBeginnings.UI.Mimicry.Description")) 
        { 
            HAlign = 0.5f, 
            Top = StyleDimension.FromPixels(44) 
        });
    }

    private void PopulateList(UIGrid grid, bool hasSpecial)
    {
        List<UIElement> elements = [];

        foreach (var origin in PlayerBackgroundDatabase.playerBackgroundDatas)
        {
            const int GrayOutMax = 150;
            const int GrayOutMin = 40;

            if (origin.Identifier == "Random" || origin.Identifier == "Default" || origin.Identifier == "Unloaded")
                continue;

            if (origin.Misc.SpecialEffect is null != hasSpecial)
                continue;

            var image = new UIImage(PlayerBackgroundDatabase.backgroundIcons[PlayerBackgroundDatabase.backgroundIcons.ContainsKey(origin.Identifier) ? origin.Identifier : "Default"])
            {
                Width = StyleDimension.FromPixels(32),
                Height = StyleDimension.FromPixels(32),
                Color = origin.Misc.SpecialEffect is null ? new Color(GrayOutMax, GrayOutMax, GrayOutMax) : Color.White
            };

            image.OnLeftClick += (_, _) =>
            {
                if (CountsAsCollection.Contains(origin.Identifier))
                {
                    CountsAsCollection.Remove(origin.Identifier);
                    image.Color = origin.Misc.SpecialEffect is null ? new Color(GrayOutMax, GrayOutMax, GrayOutMax) : Color.White;
                }
                else
                {
                    CountsAsCollection.Add(origin.Identifier);
                    image.Color = origin.Misc.SpecialEffect is null ? new Color(GrayOutMin, GrayOutMin, GrayOutMin) : Color.Gray;
                }
            };

            if (origin.Misc.SpecialEffect is not null)
            {
                image.OnUpdate += (_) =>
                {
                    if (image.ContainsPoint(Main.MouseScreen))
                    {
                        _hoverName = origin.Name.Value;
                        _hover = origin.Misc.SpecialEffect.Value;
                    }
                };
            }

            elements.Add(image);
        }

        grid.AddRange(elements);
    }
}
