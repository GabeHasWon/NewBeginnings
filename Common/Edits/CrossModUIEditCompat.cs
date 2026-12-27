using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using NewBeginnings.Common.PlayerBackgrounds;
using NewBeginnings.Common.UI;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace NewBeginnings.Common.Edits;

internal class CrossModUIEditCompat
{
    private const string PlaguesCharUIName = "MrPlagueRaces.Common.UI.States.MrPlagueUICharacterCreation";
    private const string OnePieceCharUIName = "GumGum.UI.States.OnePieceUICharacterCreation";
    private const string DragonBallCharUIName = "DBT.Source.Core.Types.UI.States.CharacterCreation";
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    
    public static LocalizedText NoticeText;
    public static FieldInfo MrPlaguesInternalPlayerField;
    public static FieldInfo OnePieceInternalPlayerField;
    public static FieldInfo DragonBallInternalPlayerField;

    static bool hover = false;

    static Vector2 OpenTextPosition => new(Main.screenWidth / 2f, Main.screenHeight / 2f + ModContent.GetInstance<NewBeginningsClientConfig>().MrPlaguesButtonOffsetY);

    internal static void PostSetupContent()
    {
        if (ModLoader.TryGetMod("MrPlagueRaces", out Mod mod)) // Authentic Races compat
        {
            var charUI = mod.Code.GetType(PlaguesCharUIName);
            MrPlaguesInternalPlayerField = charUI.GetField("_player", Flags);
        }

        if (ModLoader.TryGetMod("GumGum", out Mod onePiece)) // One Piece compat
        {
            var charUI = onePiece.Code.GetType(OnePieceCharUIName);
            OnePieceInternalPlayerField = charUI.GetField("_player", Flags);
        }

        if (ModLoader.TryGetMod("DBT", out Mod dragonBall)) // Dragon Ball compat
        {
            var charUI = dragonBall.Code.GetType(DragonBallCharUIName);
            DragonBallInternalPlayerField = charUI.GetField("player", Flags);
        }

        On_UserInterface.Draw += UserInterface_Draw;
    }

    internal static void AddCharCreationDetour()
    {
        NoticeText = Language.GetText("Mods.NewBeginnings.MrPlaguesCompatLine");

        if (ModLoader.TryGetMod("MrPlagueRaces", out Mod mod))
        {
            var charUI = mod.Code.GetType(PlaguesCharUIName);
            var method = charUI.GetMethod("FinishCreatingCharacter", Flags);
            MonoModHooks.Add(method, CharCreationHijackSaveDetour.CrossmodFinishHookCharacter);
        }

        if (ModLoader.TryGetMod("GumGum", out Mod onePiece))
        {
            var charUI = onePiece.Code.GetType(OnePieceCharUIName);
            var method = charUI.GetMethod("FinishCreatingCharacter", Flags);
            MonoModHooks.Add(method, CharCreationHijackSaveDetour.CrossmodFinishHookCharacter);
        }

        if (ModLoader.TryGetMod("DBT", out Mod dragonBall))
        {
            var charUI = dragonBall.Code.GetType(DragonBallCharUIName);
            var method = charUI.GetMethod("FinishCreatingCharacter", Flags);
            MonoModHooks.Add(method, CharCreationHijackSaveDetour.CrossmodFinishHookCharacter);
        }
    }

    private static Rectangle OpenTextBounds()
    {
        Vector2 size = FontAssets.DeathText.Value.MeasureString(NoticeText.Value) * new Vector2(0.5f);
        return new Rectangle((int)(OpenTextPosition.X - size.X / 2f), (int)(OpenTextPosition.Y - size.Y / 2), (int)size.X, (int)size.Y);
    }

    private static void UserInterface_Draw(On_UserInterface.orig_Draw orig, UserInterface self, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, GameTime time)
    {
        orig(self, spriteBatch, time);

        if (self.CurrentState is not null && self.CurrentState.GetType().FullName is PlaguesCharUIName or OnePieceCharUIName or DragonBallCharUIName)
        {
            var bounds = OpenTextBounds();
            hover = bounds.Contains(Main.MouseScreen.ToPoint());
            bool clickingOnThis = Keyboard.GetState().IsKeyDown(Keys.LeftControl) && Keyboard.GetState().IsKeyDown(Keys.O) || hover && Main.mouseLeft;

            Color col = hover ? Color.Gray : Color.White;
            var pos = OpenTextPosition;
            var font = FontAssets.DeathText.Value;

            if (clickingOnThis)
            {
                FieldInfo fieldToUse = self.CurrentState.GetType().FullName switch
                {
                    PlaguesCharUIName => MrPlaguesInternalPlayerField,
                    OnePieceCharUIName => OnePieceInternalPlayerField,
                    DragonBallCharUIName => DragonBallInternalPlayerField,
                    _ => throw new UnreachableException(),
                };

                var plr = fieldToUse.GetValue(Main.MenuUI.CurrentState) as Player;
                var state = Main.MenuUI.CurrentState;

                if (!plr.GetModPlayer<PlayerBackgroundPlayer>().HasAnyBackground())
                    plr.GetModPlayer<PlayerBackgroundPlayer>().SetBackground(PlayerBackgroundDatabase.playerBackgroundDatas.First());

                Main.MenuUI.SetState(new UIOriginSelection(plr, (evt, listeningElement) => Main.MenuUI.SetState(state)));
            }

            Rectangle copy = bounds;
            copy.Inflate(8, 8);
            copy.Y -= 4;
            Utils.DrawInvBG(spriteBatch, copy);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, NoticeText.Value, pos, col, Color.Black, 0f, bounds.Size() / 2f / 0.5f, new(0.5f));
        }
    }

    internal static void Unload()
    {
        NoticeText = null;
        MrPlaguesInternalPlayerField = null;
        OnePieceInternalPlayerField = null;
        DragonBallInternalPlayerField = null;
    }
}
