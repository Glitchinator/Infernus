using Infernus.Items.Accesories;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Infernus.Items.Weapon.HardMode.Accessories
{
    public class Cultist_Voodoo_Doll : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 28;
            Item.value = Item.buyPrice(0, 0, 25, 0);
            Item.rare = ItemRarityID.White;
            Item.accessory = true;
        }
        public override void UpdateEquip(Player player)
        {
            Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Cultist_Voodoo_Doll = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.Silk, 30)
            .AddIngredient(ModContent.ItemType<Materials.Cursed_Fragment>(), 5)
            .AddIngredient(ModContent.ItemType<Materials.Martian_Plasma_Core>(), 6)
            .AddTile(TileID.DemonAltar)
            .Register();
        }
    }
}