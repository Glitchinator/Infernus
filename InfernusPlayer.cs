using Infernus.Buffs;
using Infernus.Buffs.Whip_Debuffs;
using Infernus.Items.Accesories;
using Infernus.Items.Materials;
using Infernus.Items.Tools;
using Infernus.Items.Weapon.HardMode.Accessories;
using Infernus.Level;
using Infernus.NPCs;
using Infernus.Projectiles;
using Infernus.Projectiles.Temporal_Glow_Squid;
using Infernus.Projectiles.Temporal_Glow_Squid.Drops;
using Microsoft.Win32.SafeHandles;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using Terraria.WorldBuilding;
using static System.Net.Mime.MediaTypeNames;

namespace Infernus
{
    public class InfernusPlayer : ModPlayer
    {
        // Doom Guy dash variables
        public const int DashRight = 2;
        public const int DashLeft = 3;
        public const int DashCooldown = 65;
        public const int DashDuration = 20;
        public const float DashVelocity = 14f;
        public int DashDir = -1;
        public bool DoomDash;
        public int DashDelay = 0;
        public int DashTimer = 0;

        // stress variables
        public float Stress_Current;
        public const float DefaultStress_Max = 5f;
        public float Stress_Amount_To_Gain;
        public float Stress_Max2;
        public static readonly Color GainXP_Resource = new(247, 171, 72);
        public bool Stress_Buff_1 = false;
        public bool Stress_Buff_2 = false;


        public bool Deplete_Stress = false;
        public int Stress_DOT = 0;
        public int Stress_DOT_Gain_Timer = 0;
        public int Hit_Timer = 1;
        public int Hit_Gain_Timer = 0;
        public bool Stress_Full = false;
        public bool Stress_Full_Sound = false;

        public bool Stress_Bleed = false;
        public int Stress_Bleed_Amount = 0;
        public int Stress_Gain_Amount = 17;

        /*
        public int Stress_Current;
        public const int DefaultStress_Max = 8;
        public int Stress_Max;
        public int Stress_Max2;
        public static readonly Color GainXP_Resource = new(247, 171, 72);
        public bool Stress_Buff_1 = false;
        public bool Stress_Buff_2 = false;
        */

        // Ink Storm Variable
        public bool Ink_Storm_Equipped = false;

        // aeritite armor variables
        public bool Aeritite_Equipped = false;

        // aeritite shield variables
        public bool Aeritite_Shield_Equipped = false;
        public float Aeritite_DR = 0.33f;

        // equite armor variables
        public bool Equite_Equipped = false;
        public static int Max_Equite_Amount = 4;
        public int Equite_Amount = 0;
        public int Equite_Regen = 140;
        public bool Equite_Hit = false;
        public int Equite_Cooldown = 0;
        public NPC Equite_Target;

        public bool Equite_Emblem_Equipped = false;
        public bool Equite_Charm_Equipped = false;
        public bool Equite_Knuckles_Equipped = false;
        public bool Equite_Quiver_Equipped = false;

        // Boulder Expert Variable
        public bool Boulder_Equipped = false;
        public int Boulder_Timer = 0;

        // Meteor ring variables
        public bool Meteor_Storm_Active = false;

        // Snowfall tiara variables
        public bool Tiara_Equipped = false;

        // mechanical mind equipped
        public bool Mech_Equipped = false;
        public int Mech_Timer = 0;

        // chipped whetstone
        public bool NPC_Bleeding = false;

        public bool Meteor_Whetstone = false;

        // Condensed iceicle
        public bool NPC_Iced = false;

        // quiver
        public bool Quiver_Equipped = false;

        // radinat squid heart
        public bool Squid_Heart = false;

        // whip heads
        public bool Ice_Whiphead = false;
        public bool Basalt_Whiphead = false;
        public bool Defiled_Whiphead = false;
        public bool Ancient_Whiphead = false;

        // Soul drinker
        public bool Soul_Drinker = false;

        // lectric'
        public bool Lectric = false;

        // Hellion spite
        public bool Hellion_Spite = false;
        public bool Rage = false;
        public int life_steal_timer = 0;

        // phantom blade
        public bool Phantom_Blade = false;

        // Magic Pouch
        public bool Magic_Pouch = false;

        // cryo Gauntlet
        public bool Cryo_Gauntlet = false;

        // Sentinel Battery
        public bool Sentinel_Battery = false;

        // Aerodynamics
        public bool Aerodynamics = false;

        // Corrupted Mask
        public bool Corrupted_Mask_Equipped = false;

        // Mana Syphoner
        public bool Mana_Syphoner = false;

        // Bayonett
        public bool Bayonett = false;
        public bool Cursed_Bayonett = false;

        // Iceicle Necklace
        public bool Iceicle_Necklace = false;
        public int Iceicle_Necklace_Timer = 0;

        // Plasma Splash
        public bool Plasma_Splash = false;
        public int Plasma_Splash_Timer = 0;

        // Burning Grasp
        public bool Burning_Grasp = false;
        public int Burning_Grasp_Timer = 0;

        // enchanted femur
        public bool Enchanted_Femur = false;

        //meteor core
        public bool Meteor_Core = false;

        // ammo pouch
        public bool Ammo_Pouch = false;

        // ink cartridge 
        public bool Ink_Cartridge = false;

        // Archaic Squid Scroll
        public bool Squid_Sroll = false;
        public int Squid_Scroll_Amount = 0;

        //public bool Crystal string
        public bool Crystal_String = false;

        // Tainted clip
        public bool Tainted_Clip = false;

        // demonic_script
        public bool Demonic_Script = false;

        // ice scroll
        public bool Ice_Scroll = false;
        public bool Ice_Banner = false;

        // Gem Robes
        public bool Ruby_Robe = false;
        public bool Topaz_Robe = false;
        public bool Sapphire_Robe = false;
        public bool Emerald_Robe = false;
        public bool Diamond_Robe = false;
        public bool Amethyst_Robe = false;
        public bool Amber_Robe = false;

        public List<Item> item = [];

        // Sparkling Mixture
        public bool Sparkling_Mixture = false;
        // morning dew
        public bool Morning_Dew = false;

        //
        public bool Deceit_Cloak = false;
        public int Deceit_Cloak_Time = 0;

        public bool Chaos_Cloak = false;

        public bool Raging_Bone = false;

        public bool Blazing_Cloak = false;

        public bool Compound_Uplift = false;

        public bool shadowflame_hex = false;
        public int shadowflame_timer = 0;

        public bool chloro_growth = false;
        public int chloro_timer = 0;

        public bool Manic_Flash = false;

        public bool Chlorophyte_Script = false;

        public bool Cultist_Voodoo_Doll = false;

        public override void ModifyNursePrice(NPC nurse, int health, bool removeDebuffs, ref int price)
        {
            if (Player.statLife < Player.statLifeMax)
            {
                price = 100;
            }
        }
        public override void AnglerQuestReward(float rareMultiplier, List<Item> rewardItems)
        {
            rewardItems.Add(new Item(ItemID.WetBomb));
            base.AnglerQuestReward(rareMultiplier, rewardItems);
        }
        public override void OnEnterWorld()
        {
            Stress_Current = 0;
            Equite_Amount = 0;
            Stress_Full_Sound = false;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.NewText("Welcome to Infernus Mod! If you have any questions the Discord is the place to ask." + "\nYou are playing on Infernus V2.0", GainXP_Resource);
                /*
                if (Joined_Infernus == false)
                {
                    for (int inventoryIndex = 0; inventoryIndex < 49; inventoryIndex++)
                    {
                        if (Player.inventory[inventoryIndex].type == ItemID.None)
                        {
                            Player.inventory[inventoryIndex].SetDefaults(ModContent.ItemType<Items.Consumable.StartingBag>());
                            Joined_Infernus = true;
                            break;
                        }
                        else
                        {
                            if (inventoryIndex == 49)
                            {
                                Item.NewItem(Entity.GetSource_DropAsItem(), Player.Center, ModContent.ItemType<Items.Consumable.StartingBag>(), 1);
                                Joined_Infernus = true;
                            }
                        }
                    }
                }
                */
            }
            if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.SendChatMessageToClient(NetworkText.FromLiteral("Welcome to Infernus Mod! If you have any questions the Discord is the place to ask." + "\nYou are playing on Infernus V1.6.7"), GainXP_Resource, Player.whoAmI);
            }
        }
        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            if (Ruby_Robe == true)
            {
                if(item.type == ItemID.RubyStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            if (Amber_Robe == true)
            {
                if (item.type == ItemID.AmberStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            if (Amethyst_Robe == true)
            {
                if (item.type == ItemID.AmethystStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            if (Diamond_Robe == true)
            {
                if (item.type == ItemID.DiamondStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            if (Emerald_Robe == true)
            {
                if (item.type == ItemID.EmeraldStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            if (Sapphire_Robe == true)
            {
                if (item.type == ItemID.SapphireStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            if (Topaz_Robe == true)
            {
                if (item.type == ItemID.TopazStaff)
                {
                    reduce -= 1f;
                    mult = 1f;
                }
            }
            base.ModifyManaCost(item, ref reduce, ref mult);
        }
        public override bool CanConsumeAmmo(Item weapon, Item ammo)
        {
            if (Ammo_Pouch == true)
            {
                if (Main.rand.Next(8) < 1)
                {
                    return false;
                }
            }
            return base.CanConsumeAmmo(weapon, ammo);
        }
        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Quiver_Equipped == true && item.DamageType == DamageClass.Ranged)
            {
                velocity *= 1.2f;
            }
        }
        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (Ink_Storm_Equipped == true)
            {
                if (Main.rand.Next(3) < 1)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), npc.Center.X, npc.Center.Y, 0, 0, ModContent.ProjectileType<Ink_EmergencyTyphoon>(), 25, 0, 0);
                }
            }
        }
        public override void OnHurt(Player.HurtInfo info)
        {
            /*
            if (Stress_Current > 0 && Deplete_Stress == false && info.Damage >= 10)
            {
                Stress_DOT_Check = true;
                Player.AddBuff(ModContent.BuffType<Stress_Debuff>(), 300);
                SoundEngine.PlaySound(SoundID.Item92, Player.position);
                for (int i = 0; i < 16; i++)
                {
                    var smoke = Dust.NewDustPerfect(Player.Center, DustID.Smoke, null, 0, default, 2f);
                    smoke.color = Color.Pink;
                }
            }
            */
            if (InfernusNPC.Is_Spawned == true && info.Damage >= 1)
            {
               Stress_Amount_To_Gain += 1f;
            }
            if (Aeritite_Shield_Equipped == true && Player.HasBuff(ModContent.BuffType<Aeritite_Timer>()))
            {
                Player.ClearBuff(ModContent.BuffType<Aeritite_Timer>());
            }
            if (Aeritite_Equipped == true)
            {
                Player.AddBuff(ModContent.BuffType<Aeritite_Timer>(), 1800);
            }
            if (Hellion_Spite == true && info.Damage >= 10 && (!Player.HasBuff(ModContent.BuffType<Buffs.Rage_Cooldown>()) && !Player.HasBuff(ModContent.BuffType<Buffs.Rage>())))
            {
                Player.AddBuff(ModContent.BuffType<Buffs.Rage>(), 480);
            }
            if (Enchanted_Femur == true && info.Damage >= 10 && !Player.HasBuff(ModContent.BuffType<Buffs.Enchanted_Femur_Cooldown>()))
            {
                if(Raging_Bone == true)
                {
                    int dam = 0;
                    if(Blazing_Cloak == true)
                    {
                        dam = 120;
                    }
                    else
                    {
                        dam = 60;
                    }
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, Vector2.Zero, ModContent.ProjectileType<Enchanted_Bone>(), dam, 4f);
                }
                else
                {
                    int dam = 0;
                    if(Manic_Flash == true)
                    {
                        dam = 180;
                        Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, Vector2.Zero, ModContent.ProjectileType<Enchanted_Magic>(), dam, 4f);
                    }
                    else
                    {
                        dam = 45;
                        Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, Vector2.Zero, ModContent.ProjectileType<Enchanted_Femur_Explosion>(), dam, 4f);
                    }
                }
                Player.AddBuff(ModContent.BuffType<Buffs.Enchanted_Femur_Cooldown>(), 240);
            }
            if (Meteor_Core == true && info.Damage >= 10)
            {
                Player.AddBuff(ModContent.BuffType<Buffs.Meteor_Core_Buff>(), 480);
            }
            if (Deceit_Cloak == true && info.Damage >= 10)
            {
                Deceit_Cloak_Time += 90;
            }
        }
        public override bool CanHitNPC(NPC target)
        {
            if (target.type == NPCID.CultistArcherBlue || target.type == NPCID.CultistDevote)
            {
                if (Cultist_Voodoo_Doll == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Ink_Cartridge == true && item.DamageType == DamageClass.Ranged)
            {
                if (Main.rand.Next(4) < 1)
                {
                    Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<Ink_Shot>(), (int)(damage * 0.75f), 0, 0);
                }
            }
            if (Iceicle_Necklace == true && item.DamageType == DamageClass.Ranged && Iceicle_Necklace_Timer == 0 && item.useAmmo == AmmoID.Arrow)
            {
                Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<Projectiles.Iceicle_Necklace_Shot>(), 1, 2f, 0);
                Iceicle_Necklace_Timer = 120;
            }
            if (chloro_growth == true && item.DamageType == DamageClass.Ranged && chloro_timer == 0 && item.useAmmo == AmmoID.Arrow)
            {
                Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<Projectiles.Chloro_Arrow>(), 69, 2f, 0);
                chloro_timer = 60;
            }
            if (Burning_Grasp == true && item.DamageType == DamageClass.Ranged && Burning_Grasp_Timer == 0 && item.useAmmo == AmmoID.Bullet)
            {
                Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<Projectiles.Hellfire_Blast>(), (int)(damage * 1.2f), 2f, 0);
                Burning_Grasp_Timer = 180;
            }
            if (shadowflame_hex == true && item.DamageType == DamageClass.Ranged && shadowflame_timer == 0 && item.useAmmo == AmmoID.Bullet)
            {
                Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<Projectiles.Shadowflame_Hex_Homing>(), (int)(damage * 1.2f), 2f);
                shadowflame_timer = 240;
            }
            if (Crystal_String == true && item.DamageType == DamageClass.Ranged && item.useAmmo == AmmoID.Arrow)
            {
                Vector2 newVelocity = velocity.RotatedByRandom(MathHelper.ToRadians(12));
                Projectile.NewProjectile(source, position, newVelocity, ModContent.ProjectileType<Crystal_Arrow>(), (int)(damage * 0.75f), 2f, 0);
            }
            return base.Shoot(item, source, position, velocity, type, damage, knockback);
        }
        public override async void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (InfernusNPC.Is_Spawned == true && Stress_Full == true)
            {
                if (Stress_DOT > 0)
                {
                    Hit_Timer = 30;
                    //Stress_DOT--;
                }
            }
            int heal = (int)(damageDone * 0.07f);
            if (heal < 1)
            {
                heal = 1;
            }
            if (Rage == true && life_steal_timer == 0)
            {
                Player.Heal(heal);
                if(heal > 1)
                {
                    life_steal_timer = 30;
                }
            }
            if(Soul_Drinker == true)
            {
                if (Main.rand.Next(2) < 1)
                {
                    Player.AddBuff(ModContent.BuffType<Souldrinker_Buff>(), 120);
                }
            }
            if (Ice_Whiphead == true && hit.DamageType == DamageClass.SummonMeleeSpeed)
            {
                if (Main.rand.Next(3) < 1)
                {
                    target.AddBuff(BuffID.Frostburn, 120);
                }
            }
            if (Lectric == true && hit.Crit == true)
            {
                for (int i = 0; i < 13; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y, Main.rand.Next(-10, 11), Main.rand.Next(-10, -5), ModContent.ProjectileType<Projectiles.Lectric>(), (int)(damageDone * 1.15f), 0, 0);
                }
            }
            if (Basalt_Whiphead == true && hit.DamageType == DamageClass.SummonMeleeSpeed)
            {
                for (int i = 0; i < 3; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y / 1.35f, Main.rand.Next(-2, 3), Main.rand.Next(-2, 2), ModContent.ProjectileType<Basalt_Whip_Proj>(), (int)(damageDone * 0.5f), 0, 0);
                }
            }
            if (Phantom_Blade == true && hit.DamageType == DamageClass.Melee)
            {
                target.AddBuff(ModContent.BuffType<Phantom_Blade_Debuff>(), 120);
            }
            /*
            if (Ancient_Whiphead == true && hit.DamageType == DamageClass.SummonMeleeSpeed)
            {
                if (Main.rand.Next(5) < 1)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y, Main.rand.Next(-2, 3), Main.rand.Next(-2, -2), ModContent.ProjectileType<Bone_Whip>(), (int)(damageDone * 0.5f), 0, 0);
                }
            }
            */
            if (Defiled_Whiphead == true && hit.DamageType == DamageClass.SummonMeleeSpeed)
            {
                if (Main.rand.Next(5) < 1)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y, 0, 0, ModContent.ProjectileType<Sandstorm_Whip>(), (int)(damageDone * 0.6f), 0, 0);
                }
            }
            if (Magic_Pouch == true && hit.DamageType == DamageClass.Magic)
            {
                if (Main.rand.Next(20) < 1)
                {
                    Item.NewItem(Entity.GetSource_OnHit(target), new Vector2(target.Center.X, target.Center.Y), ItemID.Star, 1);
                }
            }
            if (Meteor_Whetstone == true)
            {
                if (Main.rand.Next(5) < 1)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y, 0, 0, ModContent.ProjectileType<Meteor_Whetstone_Explosion>(), (int)(damageDone * 0.5f), 0, 0);
                }
            }
            if (Equite_Equipped == true && Equite_Amount > 0 && Equite_Cooldown == 0 && target.type != NPCID.TargetDummy)
            {
                if (Equite_Amount > 0)
                {
                    Equite_Hit = true;
                    Equite_Cooldown = 30;
                    Equite_Target = target;
                }
                else 
                {
                    Equite_Hit = false;
                    Equite_Target = null;
                }

            }
            if (Cryo_Gauntlet == true && hit.DamageType == DamageClass.SummonMeleeSpeed)
            {
                if (Main.rand.Next(5) < 1)
                {
                    Player.AddBuff(ModContent.BuffType<Cryo_Buff>(), 180);
                }
            }
            if (Corrupted_Mask_Equipped == true && target.type != NPCID.TargetDummy && target.lifeMax > 10 && Player.HasBuff(ModContent.BuffType<Corrupt_Cooldown>()) == false)
            {
                if (Main.rand.Next(10) < 1)
                {
                    if (target.GetGlobalNPC<EffectNPC>().Haunted_Status.Y == 0 && EffectNPC.Haunted_NPC == null)
                    {
                        Player.AddBuff(ModContent.BuffType<Corrupt_Cooldown>(), 1200);
                        target.GetGlobalNPC<EffectNPC>().Haunted_Status = new Vector2(0, 900);
                        EffectNPC.Haunted_NPC = target;
                    }
                }
            }
            if (Mana_Syphoner == true && hit.DamageType == DamageClass.Magic)
            {
                Vector2 h = Player.Center - target.Center;
                var destnorm = h.SafeNormalize(Vector2.UnitY);
                if (h.Length() <= 300f)
                {
                    Dust.QuickDustLine(Player.Center + destnorm * Player.width, target.Center, target.Center.Length() / 20f, Color.Purple);
                    Player.statMana += (int)(damageDone * 0.1f);
                }
            }
            if (Plasma_Splash == true && hit.DamageType == DamageClass.Ranged && hit.Crit == true && Plasma_Splash_Timer == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y, Main.rand.Next(-10, 11), Main.rand.Next(-10, 11), ModContent.ProjectileType<Ghost_Pistol_Shot>(), (int)(damageDone * 0.5f), 2f, 0);
                }
                Plasma_Splash_Timer = 20;
            }
            if (Squid_Sroll == true && hit.DamageType == DamageClass.Magic && (Main.rand.Next(8) < 1))
            {
                Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), target.Center.X, target.Center.Y, Main.rand.Next(-10, 11), Main.rand.Next(-8, -5), ModContent.ProjectileType<Squid_Scroll_Pickup>(), (int)(damageDone * 0.5f), 2f, 0);
            }
        }
        /*
        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (npc.GetGlobalNPC<EffectNPC>().Haunted == true)
            {
                modifiers.SourceDamage += 0.3f;
            }
        }
        */
        public override void GetHealMana(Item item, bool quickHeal, ref int healValue)
        {
            if (Demonic_Script == true)
            {
                Player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(Player.name + " was consumed by demonic energy.")), 30, 0,false,false, -1,false, 1f, 1f, 0f);
            }
        }
        public override void UpdateBadLifeRegen()
        {
            if (Stress_Bleed == true)
            {
                Stress_Bleed_Amount--;
                if(Player.statLife > 1)
                {
                    Player.statLife--;
                }
                if (Player.statLife == 1)
                {
                    Stress_Bleed_Amount = 0;
                }
                if(Stress_Bleed_Amount == 0)
                {
                    Stress_Bleed = false;
                }
            }
            if (Chlorophyte_Script == true)
            {
                if (Player.HasBuff(BuffID.ManaSickness))
                {
                    Player.lifeRegen = 0;

                    Player.lifeRegen -= 6;
                }
            }
            if (Player.HasBuff(ModContent.BuffType<Stress_Debuff>()))
            {
                if (Player.lifeRegen > 0)
                {
                    Player.lifeRegen = 0;
                }
                int neg_regen = Stress_DOT * 2;
                Player.lifeRegen -= neg_regen;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            /*
            if (target.type == NPCID.CultistArcherBlue)
            {
                modifiers.;
                modifiers.DisableKnockback();
            }
            */
            if (Player.HasBuff(ModContent.BuffType<Stress_Buff>()))
            {

                if ((Stress_Buff_1 == true && Stress_Buff_2 == false) || (Stress_Buff_1 == false && Stress_Buff_2 == true))
                {
                    modifiers.ScalingBonusDamage += 0.66f;
                }
                if (Stress_Buff_1 == true && Stress_Buff_2 == true)
                {
                    modifiers.ScalingBonusDamage += 1f;
                }
                modifiers.ScalingBonusDamage += 0.33f;
            }

            if (NPC_Bleeding == true)
            {
                target.AddBuff(ModContent.BuffType<Buffs.Bleeding_Debuff>(), 180);
            }
            if (Ancient_Whiphead == true && modifiers.DamageType == DamageClass.SummonMeleeSpeed)
            {
                target.AddBuff(ModContent.BuffType<Buffs.Whip_Debuffs.Ancient_Whiphead>(), 300);
            }
            if (Basalt_Whiphead == true && modifiers.DamageType == DamageClass.SummonMeleeSpeed)
            {
                target.AddBuff(ModContent.BuffType<Buffs.Whip_Debuffs.Basalt_Whiphead>(), 300);
            }
            if (Squid_Heart == true && modifiers.DamageType == DamageClass.SummonMeleeSpeed)
            {
                if (Main.rand.Next(6) < 1)
                {
                    for (int k = 0; k < 19; k++)
                    {
                        Vector2 speed = Main.rand.NextVector2Circular(1f, 2f);
                        Dust Sword = Dust.NewDustPerfect(target.Center + speed * 32, DustID.Vortex, speed * 9, Scale: 3f);
                        Sword.noGravity = true;
                    }
                    modifiers.SourceDamage *= 2.1f;
                    target.AddBuff(ModContent.BuffType<Radiant_Squid_Buff>(), 300);
                    SoundEngine.PlaySound(SoundID.Item110, target.position);
                }
            }
        }
        public override void LoadData(TagCompound tag)
        {
            Stress_Buff_1 = tag.GetBool("Stress_Buff_1");
            Stress_Buff_2 = tag.GetBool("Stress_Buff_2");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["Stress_Buff_1"] = Stress_Buff_1;
            tag["Stress_Buff_2"] = Stress_Buff_2;
        }
        public override void Initialize()
        {
            Stress_Max2 = DefaultStress_Max;
        }
        public override void UpdateDead()
        {
            Stress_Current = 0;
            ResetVariables();
            Stress_Current = 0;
        }
        public NPC FindClosestNPC(float maxDetectDistance)
        {
            NPC closestNPC = null;

            float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

            for (int k = 0; k < Main.maxNPCs; k++)
            {
                NPC target = Main.npc[k];
                if (target.CanBeChasedBy())
                {
                    float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, Player.Center);

                    if (sqrDistanceToTarget < sqrMaxDetectDistance)
                    {
                        sqrMaxDetectDistance = sqrDistanceToTarget;
                        closestNPC = target;
                    }
                }
            }

            return closestNPC;
        }
        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            Deplete_Stress = true;
        }
        public override void PostUpdateMiscEffects()
        {
            //
            //
            //
            //
            //
            if (Squid_Sroll == true && Squid_Scroll_Amount >= 10)
            {
                if(Main.rand.NextBool(12))
                {
                    for (int k = 0; k < 12; k++)
                    {
                        Vector2 speed = Main.rand.NextVector2Circular(0.3f, 1f);
                        Dust Sword = Dust.NewDustPerfect(Player.Center + speed * 32, DustID.Wraith, speed * 3, Scale: 1.4f);
                        Sword.noGravity = true;
                    }
                }
            }
            if (Stress_Buff_2 == true)
            {
                Stress_Gain_Amount = 16;
            }
            else
            {
                Stress_Gain_Amount = 17;
            }
            float stress_buff = Stress_Current / 100f;
            Player.moveSpeed += stress_buff;

            if (Mech_Equipped == true)
            {
                float maxDetectRadius = 700f;
                float projSpeed = 19f;
                NPC closestNPC = FindClosestNPC(maxDetectRadius);
                if (closestNPC == null)
                {
                    Mech_Timer = 0;
                    return;
                }
                Mech_Timer++;
                if (Mech_Timer >= 40)
                {
                    int x = Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, (closestNPC.Center - Player.Center).SafeNormalize(Vector2.Zero) * projSpeed, ModContent.ProjectileType<Lazar>(), 80, 9f, Main.myPlayer);
                    Main.projectile[x].DamageType = DamageClass.Generic;
                    Mech_Timer = 0;
                }
            }
            if (Iceicle_Necklace_Timer > 0)
            {
                Iceicle_Necklace_Timer--;
            }
            if(Burning_Grasp_Timer > 0)
            {
                Burning_Grasp_Timer--;
            }
            if(shadowflame_timer > 0)
            {
                shadowflame_timer--;
            }
            if(chloro_timer > 0)
            {
                chloro_timer--;
            }
            if (life_steal_timer > 0)
            {
                life_steal_timer--;
            }
            if(Equite_Cooldown > 0)
            {
                Equite_Cooldown--;
            }
            if (Plasma_Splash_Timer > 0)
            {
                Plasma_Splash_Timer--;
            }
            if (Equite_Equipped == false)
            {
                Equite_Amount = 0;
            }
            if (Squid_Sroll == false)
            {
                Squid_Scroll_Amount = 0;
            }

            if (Aerodynamics == true)
            {
                Player.wingTimeMax += 50;
                Player.jumpSpeedBoost += 2f;
            }

            if(Deceit_Cloak == true)
            {
                if(Deceit_Cloak_Time > 0)
                {
                    Deceit_Cloak_Time--;
                }
                if(Deceit_Cloak_Time % 19 == 1)
                {
                    if (Chaos_Cloak == true)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.Zero) * 30f, ModContent.ProjectileType<Cloak_Chaos_Dagger>(), 100, 6f, Main.myPlayer);
                    }
                    if (Blazing_Cloak == true)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.Zero) * 30f, ModContent.ProjectileType<Blazing_Cloak_Dagger>(), 100, 6f, Main.myPlayer);
                    }
                    if(Blazing_Cloak == false && Chaos_Cloak == false)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.Zero) * 19f, ModContent.ProjectileType<Cloak_Dagger>(), 60, 6f, Main.myPlayer);
                    }
                }
            }

            if (InfernusNPC.Is_Spawned == true)
            {
                Stress_Buffs();
                if (Stress_Current > Stress_Max2)
                {
                    Stress_Current = Stress_Max2;
                }
                /*
                if (Stress_Current == Stress_Max2)
                {
                    if (Stress_Full_Sound == false)
                    {
                        SoundEngine.PlaySound(SoundID.Item84 with
                        {
                            Volume = 1.25f,
                            Pitch = -0.6f,
                            SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest
                        }, Player.position);
                        Stress_Full_Sound = true;
                    }
                }
                */
                if(Stress_Full == true && Stress_DOT_Gain_Timer > 0)
                {
                    Stress_DOT_Gain_Timer--;
                }
                if (Stress_Full == true && Stress_DOT_Gain_Timer == 0)
                {
                    Stress_DOT_Gain_Timer = 48;
                    Stress_DOT++;
                }
                if (Stress_Current < Stress_Amount_To_Gain && Stress_Full == false)
                {
                    Stress_Current += 0.01f;
                }
                if(Stress_Full == true)
                {
                    if (Hit_Timer > 0)
                    {
                        Hit_Timer--;
                        Hit_Gain_Timer++;
                    }
                    if (Hit_Gain_Timer % 10 == 0)
                    {
                        Stress_DOT--;
                    }
                }
                if(Stress_DOT <= 0 && Stress_Full == true)
                {
                    Player.AddBuff(ModContent.BuffType<Stress_Buff>(), 360);
                    if (Player.HasBuff(ModContent.BuffType<Stress_Debuff>()))
                    {
                        Player.ClearBuff(ModContent.BuffType<Stress_Debuff>());
                    }
                    Deplete_Stress = true;
                    Stress_Amount_To_Gain = 0f;
                    Stress_Full = false;
                    SoundEngine.PlaySound(SoundID.Item119 with
                    {
                        Volume = 1.25f,
                        Pitch = -0.2f,
                        SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest
                    }, Player.position);
                }
                
                if(Stress_DOT > 0 && Player.HasBuff(ModContent.BuffType<Stress_Debuff>()) == false && Stress_Full == true)
                {
                    Stress_Bleed_Amount = (int)(Player.statLifeMax2 * 0.25f);
                    if ((Stress_Buff_1 == true && Stress_Buff_2 == false) || (Stress_Buff_1 == false && Stress_Buff_2 == true))
                    {
                        Stress_Bleed_Amount = (int)(Player.statLifeMax2 * 0.35f);
                    }
                    if (Stress_Buff_1 == true && Stress_Buff_2 == true)
                    {
                        Stress_Bleed_Amount = (int)(Player.statLifeMax2 * 0.5f);
                    }
                    Stress_Bleed = true;
                    Deplete_Stress = true;
                    Stress_Amount_To_Gain = 0f;
                    Stress_Full = false;
                    Stress_DOT = 0;
                    SoundEngine.PlaySound(SoundID.NPCDeath50 with
                    {
                        Volume = 1.25f,
                        Pitch = -0.2f,
                        SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest
                    }, Player.position);
                }
                
            }
            else
            {
                Deplete_Stress = true;
                Stress_Full = false;
                Stress_DOT_Gain_Timer = 0;
                Hit_Timer = 1;
                Stress_Amount_To_Gain = 0f;
                if (Player.HasBuff(ModContent.BuffType<Stress_Debuff>()))
                {
                    Player.ClearBuff(ModContent.BuffType<Stress_Debuff>());
                }
            }
            if (Stress_Current <= 0)
            {
                Deplete_Stress = false;
            }
            if (Deplete_Stress == true)
            {
                Stress_Current -= 0.05f;
            }


            //Have_HeartAttack();

            if (Aeritite_Shield_Equipped == true)
            {
                Aeritite_DR = 0.25f;
            }
            else
            {
                Aeritite_DR = 0.33f;
            }

            if (Equite_Equipped == true && Equite_Emblem_Equipped == true)
            {
                Player.maxMinions += 2;
            }

            if(Equite_Amount < Max_Equite_Amount && Equite_Equipped == true)
            {
                Equite_Regen--;
            }
            if(Equite_Regen == 0 && Equite_Equipped == true)
            {
                SoundEngine.PlaySound(SoundID.MaxMana, Player.position);
                for (int k = 0; k < 12; k++)
                {
                    Vector2 speed = Main.rand.NextVector2Circular(0.3f, 1f);
                    Dust Sword = Dust.NewDustPerfect(Player.Center + speed * 32, DustID.SandstormInABottle, speed * 3, Scale: 1.4f);
                    Sword.noGravity = true;
                }
                Equite_Amount++;
                int i = Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Player.Center.X, Player.Center.Y, 0, 0, ModContent.ProjectileType<Equite_Leaf>(), 60, 5f, Player.whoAmI);
                Main.projectile[i].alpha = Equite_Amount;
                Equite_Regen = 140;
            }
        }

        private void ResetVariables()
        {
            Stress_Max2 = DefaultStress_Max;
        }
        public override void ResetEffects()
        {
            ResetVariables();



            DoomDash = false;
            Ink_Storm_Equipped = false;
            Meteor_Storm_Active = false;
            Tiara_Equipped = false;
            Mech_Equipped = false;
            Boulder_Equipped = false;
            Aeritite_Equipped = false;
            Equite_Equipped = false;
            NPC_Bleeding = false;
            Equite_Emblem_Equipped = false;
            Equite_Charm_Equipped = false;
            Equite_Knuckles_Equipped = false;
            Equite_Quiver_Equipped = false;
            Aeritite_Shield_Equipped = false;
            NPC_Iced = false;
            Quiver_Equipped = false;
            Meteor_Whetstone = false;
            Squid_Heart = false;
            Ice_Whiphead = false;
            Basalt_Whiphead = false;
            Defiled_Whiphead = false;
            Ancient_Whiphead = false;
            Soul_Drinker = false;
            Lectric = false;
            Hellion_Spite = false;
            Phantom_Blade = false;
            Rage = false;
            Magic_Pouch = false;
            Cryo_Gauntlet = false;
            Sentinel_Battery = false;
            Aerodynamics = false;
            Corrupted_Mask_Equipped = false;
            Mana_Syphoner = false;
            Bayonett = false;
            Cursed_Bayonett = false;
            Iceicle_Necklace = false;
            Plasma_Splash = false;
            Burning_Grasp = false;
            Enchanted_Femur = false;
            Meteor_Core = false;
            Ammo_Pouch = false;
            Ink_Cartridge = false;
            Squid_Sroll = false;
            Crystal_String = false;
            Tainted_Clip = false;
            Ice_Scroll = false;
            Ice_Banner = false;
            Demonic_Script = false;
            Ruby_Robe = false;
            Topaz_Robe = false;
            Sapphire_Robe = false;
            Emerald_Robe = false;
            Diamond_Robe = false;
            Amethyst_Robe = false;
            Amber_Robe = false;
            Sparkling_Mixture = false;
            Morning_Dew = false;
            Deceit_Cloak = false;
            Chaos_Cloak = false;
            Raging_Bone = false;
            Blazing_Cloak = false;
            Compound_Uplift = false;
            shadowflame_hex = false;
            chloro_growth = false;
            Manic_Flash = false;
            Chlorophyte_Script = false;
            Cultist_Voodoo_Doll = false;

            if (Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[DashRight] < 15)
            {
                DashDir = DashRight;
            }
            else if (Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[DashLeft] < 15)
            {
                DashDir = DashLeft;
            }
            else
            {
                DashDir = -1;
            }
        }
        public override void PostUpdateRunSpeeds()
        {
            //float stress_buff = Stress_Current / 400f;
            //Player.runAcceleration += stress_buff;
            //Player.maxRunSpeed += stress_buff;
            if (Stress_Current >= 2f)
            {
                if (Stress_Buff_1 == true)
                {
                    Player.runAcceleration += .08f;
                    Player.maxRunSpeed += .08f;
                }
                else
                {
                    Player.runAcceleration += .04f;
                    Player.maxRunSpeed += .04f;
                }
            }
        }
        private void Have_HeartAttack()
        {
            if (InfernusSystem.Level_systemON == false)
            {
                return;
            }
            if (Stress_Current >= Stress_Max2)
            {
                Player.lifeRegen -= 200;
                Player.lifeRegenCount = -200;
            }
        }
        private void Stress_Buffs()
        {
            if (InfernusSystem.Level_systemON == false)
            {
                return;
            }
            if (Stress_Current >= 1f)
            {
                if (Stress_Buff_1 == true)
                {
                    Player.GetDamage(DamageClass.Generic) += .20f;
                }
                else
                {
                    Player.GetDamage(DamageClass.Generic) += .1f;
                }
            }
            if (Stress_Current >= 2f)
            {
                if (Stress_Buff_1 == true)
                {
                    Player.statDefense += 16;
                }
                else
                {
                    Player.statDefense += 8;
                }
            }
            if (Stress_Current >= 3f)
            {
                if (Stress_Buff_2 == true)
                {
                    Player.GetCritChance(DamageClass.Generic) += 28;
                    Player.moveSpeed += 0.08f;
                }
                else
                {
                    Player.GetCritChance(DamageClass.Generic) += 14;
                    Player.moveSpeed += 0.04f;
                }
            }
            if (Stress_Current >= 4f)
            {
                if (Stress_Buff_2 == true)
                {
                    Player.endurance += .12f;
                }
                else
                {
                    Player.endurance += .06f;
                }
            }
            if (Stress_Current >= 5f && Stress_Full == false)
            {
                Stress_DOT = 15;
                int Stress_debuff_time = 900;
                //15 sec is 900, 12 is 720, 9 is 540

                if ((Stress_Buff_1 == true && Stress_Buff_2 == false) || (Stress_Buff_1 == false && Stress_Buff_2 == true))
                {
                    Stress_DOT = 16;
                    Stress_debuff_time = 720;
                }
                if(Stress_Buff_1 == true && Stress_Buff_2 == true)
                {
                    Stress_DOT = 18;
                    Stress_debuff_time = 540;
                }

                Player.AddBuff(ModContent.BuffType<Stress_Debuff>(), Stress_debuff_time);
                SoundEngine.PlaySound(SoundID.Item84 with
                {
                    Volume = 1.25f,
                    Pitch = -0.6f,
                    SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest
                }, Player.position);
                Stress_Full = true;
            }
        }

        public override void PreUpdateMovement()
        {
            if (CanUseDash() && DashDir != -1 && DashDelay == 0)
            {
                Vector2 newVelocity = Player.velocity;

                switch (DashDir)
                {
                    case DashLeft when Player.velocity.X > -DashVelocity:
                    case DashRight when Player.velocity.X < DashVelocity:
                        {
                            float dashDirection = DashDir == DashRight ? 1 : -1;
                            newVelocity.X = dashDirection * DashVelocity;
                            break;
                        }
                    default:
                        return;
                }

                DashDelay = DashCooldown;
                DashTimer = DashDuration;
                Player.velocity = newVelocity;

                SoundEngine.PlaySound(SoundID.NPCDeath14, Player.position);

            }

            if (DashDelay > 0)
                DashDelay--;

            if (DashTimer > 0)
            {
                DashTimer--;
            }
        }

        private bool CanUseDash()
        {
            return DoomDash
                && !Player.mount.Active;
        }
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {

            return new[] {
                new Item(ModContent.ItemType<Items.Consumable.StartingBag>(), 1)
            };
        }
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (attempt.inHoney == false && attempt.inLava == false && attempt.playerFishingConditions.BaitItemType == ModContent.ItemType<Items.BossSummon.Squid_BossSummon>() && Player.ZoneBeach == true)
            {
                int npc = ModContent.NPCType<TemporalSquid>();
                if (!NPC.AnyNPCs(npc))
                {
                    npcSpawn = npc;
                    itemDrop = -1;
                    return;
                }
            }
            base.CatchFish(attempt, ref itemDrop, ref npcSpawn, ref sonar, ref sonarPosition);
        }
    }
}