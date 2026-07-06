using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Infernus.Items.Weapon.HardMode.Melee
{
    public class Coralcronk : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
        }
        int projs = 0;

        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.DamageType = DamageClass.Melee;
            Item.width = 50;
            Item.height = 60;
            Item.useTime = 36;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.value = 190000;
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item19;
            Item.autoReuse = true;
            Item.scale = 1.5f;
            Item.shoot = ModContent.ProjectileType<Projectiles.Seashell_Energy>();
            Item.shootsEveryUse = true;
            Item.shootSpeed = 12;
        }
        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            string g = projs.ToString();
            spriteBatch.DrawString(FontAssets.MouseText.Value, g, position, drawColor);
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projs < 20 && player.altFunctionUse != 2)
            {
                projs++;
            }
        }
        public override bool AltFunctionUse(Player player)
        {
            if (projs > 0)
            {
                return true;
            }
            return false;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2 && projs > 0)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<Projectiles.SeaShell>(), damage * 2, knockback, player.whoAmI);
                float adjustedItemScale = player.GetAdjustedItemScale(Item) - 0.3f; // Get the melee scale of the player and item.
                Projectile.NewProjectile(source, player.MountedCenter, new Vector2(player.direction, 0f), type, damage, knockback, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax, adjustedItemScale);
                NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI); // Sync the changes in multiplayer.
                projs--;
            }
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.HallowedBar, 12)
            .AddIngredient(ModContent.ItemType<Weapon.Melee.Seashellsword>(), 1)
            .AddTile(TileID.MythrilAnvil)
            .Register();
        }
    }
}