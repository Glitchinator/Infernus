using Infernus.Buffs;
using Infernus.Items.Accesories;
using Infernus.NPCs;
using Infernus.Projectiles;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Infernus
{
    public class InfernusItem : GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            if(item.type == ItemID.GolemFist)
            {
                item.damage = 110;
            }
            if (item.type == ItemID.TacticalShotgun)
            {
                item.useTime = 18;
                item.useAnimation = 18;
            }
            if (item.type == ItemID.TheHorsemansBlade)
            {
                item.damage = 210;
            }
            if (item.type == ItemID.ShadowFlameHexDoll)
            {
                item.damage = 44;
            }
            if (item.type == ItemID.Grenade)
            {
                item.ammo = item.type;
            }
        }
        public override void PickAmmo(Item weapon, Item ammo, Player player, ref int type, ref float speed, ref StatModifier damage, ref float knockback)
        {
            if (ammo.type == ItemID.Grenade)
            {
                type = ProjectileID.Grenade;
            }
        }
        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (item.type == ItemID.GolemFist)
            {
                Vector2 newVelocity = velocity.RotatedByRandom(MathHelper.ToRadians(13));
                int i = Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), position, newVelocity * 0.8f, type, damage, knockback);
                Main.projectile[i].usesLocalNPCImmunity = true;
                Main.projectile[i].usesIDStaticNPCImmunity = false;
                Main.projectile[i].localNPCHitCooldown = 12;
            }
        }
        public override bool? UseItem(Item item, Player player)
        {
            if (item.type == ItemID.HealingPotion || item.type == ItemID.LesserHealingPotion || item.type == ItemID.GreaterHealingPotion || item.type == ItemID.SuperHealingPotion || item.type == ItemID.StrangeBrew || item.type == ItemID.RestorationPotion)
            {
                if (player.GetModPlayer<InfernusPlayer>().Sparkling_Mixture == true)
                {
                    player.AddBuff(ModContent.BuffType<Sparkling_Mixture_Buff>(), 720);
                }
                if (player.GetModPlayer<InfernusPlayer>().Morning_Dew == true)
                {
                    if (player.HasBuff(BuffID.OnFire))
                    {
                        player.ClearBuff(BuffID.OnFire);
                    }
                    if (player.HasBuff(BuffID.OnFire3))
                    {
                        player.ClearBuff(BuffID.OnFire3);
                    }
                    if (player.HasBuff(BuffID.Poisoned))
                    {
                        player.ClearBuff(BuffID.Poisoned);
                    }
                    if (player.HasBuff(BuffID.Frostburn))
                    {
                        player.ClearBuff(BuffID.Frostburn);
                    }
                    if (player.HasBuff(BuffID.Frostburn2))
                    {
                        player.ClearBuff(BuffID.Frostburn2);
                    }
                    if (player.HasBuff(BuffID.CursedInferno))
                    {
                        player.ClearBuff(BuffID.CursedInferno);
                    }
                    if (player.HasBuff(BuffID.Venom))
                    {
                        player.ClearBuff(BuffID.Venom);
                    }
                }
            }
            if (item.type == ItemID.ManaPotion || item.type == ItemID.LesserManaPotion || item.type == ItemID.GreaterManaPotion || item.type == ItemID.SuperManaPotion || item.type == ItemID.StrangeBrew)
            {
                if (player.GetModPlayer<InfernusPlayer>().Ice_Scroll == true)
                {
                    player.AddBuff(ModContent.BuffType<Ice_Scroll_Buff>(), 480);
                }
                if (player.GetModPlayer<InfernusPlayer>().Ice_Banner == true)
                {
                    player.AddBuff(ModContent.BuffType<Ice_Banner_Buff>(), 480);
                }
                if (player.GetModPlayer<InfernusPlayer>().Squid_Sroll == true && player.GetModPlayer<InfernusPlayer>().Squid_Scroll_Amount >= 10)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<Magic_Ink_Typhoon>(), 25, 2f);
                    player.GetModPlayer<InfernusPlayer>().Squid_Scroll_Amount = 0;
                }
                if (player.GetModPlayer<InfernusPlayer>().Demonic_Script == true)
                {
                    player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(player.name + " was consumed by demonic energy.")), 30, 0, false, false, -1, false, 1f, 1f, 0f);
                }
            }

            return base.UseItem(item, player);
        }
        public override void UpdateEquip(Item item, Player player)
        {
            if (item.type == ItemID.RubyRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Ruby_Robe = true;
            }
            if (item.type == ItemID.EmeraldRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Emerald_Robe = true;
            }
            if (item.type == ItemID.DiamondRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Diamond_Robe = true;
            }
            if (item.type == ItemID.AmberRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Amber_Robe = true;
            }
            if (item.type == ItemID.AmethystRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Amethyst_Robe = true;
            }
            if (item.type == ItemID.TopazRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Topaz_Robe = true;
            }
            if (item.type == ItemID.SapphireRobe)
            {
                Main.LocalPlayer.GetModPlayer<InfernusPlayer>().Sapphire_Robe = true;
            }
        }
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == ItemID.RubyRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Ruby Staff costs 0 mana"));
            }
            if (item.type == ItemID.EmeraldRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Emerald Staff costs 0 mana"));
            }
            if (item.type == ItemID.DiamondRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Diamond Staff costs 0 mana"));
            }
            if (item.type == ItemID.AmberRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Amber Staff costs 0 mana"));
            }
            if (item.type == ItemID.AmethystRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Amethyst Staff costs 0 mana"));
            }
            if (item.type == ItemID.SapphireRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Sapphire Staff costs 0 mana"));
            }
            if (item.type == ItemID.TopazRobe)
            {
                tooltips.Add(new(Mod, "Gem Robe Combo", "Topaz Staff costs 0 mana"));
            }
        }
    }
}
