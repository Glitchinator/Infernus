using Infernus.Config;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace Infernus.Level
{
    internal class Squid_Intestine_UI : UIState
    {
        private UIText text;
        private UIImage buff;
        private UIElement area;
        public override void OnInitialize()
        {
            area = new UIElement();
            area.Left.Set(-area.Width.Pixels - 950, 1f);
            area.Top.Set(500, 0f);
            area.Width.Set(182, 0f);
            area.Height.Set(60, 0f);

            buff = new UIImage(ModContent.Request<Texture2D>("Infernus/Items/Accesories/Squid_Scroll"));
            buff.Left.Set(62, 0f);
            buff.Top.Set(30, 0f);
            buff.Width.Set(32, 0f);
            buff.Height.Set(14, 0f);

            text = new UIText("", 0.8f);
            text.Width.Set(138, 0f);
            text.Height.Set(34, 0f);
            text.Top.Set(40, 0f);
            text.Left.Set(18, 0f);

            area.Append(text);
            area.Append(buff);
            Append(area);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Squid_Sroll == false)
            {
                return;
            }
            base.Draw(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            if (Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Squid_Sroll == false)
            {
                return;
            }
            var modPlayer = Main.LocalPlayer.GetModPlayer<InfernusPlayer>();

            text.SetText($": {modPlayer.Squid_Scroll_Amount}");

            if(modPlayer.Squid_Scroll_Amount >= 10)
            {
                
            }
            base.Update(gameTime);
        }
    }
}
