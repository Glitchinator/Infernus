using Infernus.Items.BossSummon;
using Infernus.Items.Weapon.Melee;
using Infernus.Projectiles;
using Infernus.Projectiles.Raiko.Boss;
using Infernus.Projectiles.Temporal_Glow_Squid.Boss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Infernus.NPCs
{
    [AutoloadBossHead]
    public class Raiko : ModNPC
    {
        private Player player;
        //private float speed;
        //npc.ai[1] = speed
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 3;

            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.lifeMax = 5250;
            NPC.damage = 26;
            NPC.defense = 16;
            NPC.knockBackResist = 0.0f;
            NPC.width = 170;
            NPC.height = 170;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.HitSound = SoundID.Item62;
            NPC.DeathSound = SoundID.NPCDeath10;
            NPC.value = 35000;
            NPC.boss = true;
            Music = MusicLoader.GetMusicSlot("Infernus/Music/Provenance_17");
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.npcSlots = 10f;
        }
        bool is_dashing = false;
        int rand_i = 0;
        //int Timer;
        bool looking_at_player = false;
        int Move_Location = 0;
        int Move_X = 0;
        int Move_Y = -410;
        bool should_move = true;
        int Dust_amount = 6;

        bool Dash_Move = false;
        bool Dash_Move_2 = false;
        bool Left = false;
        bool Meteor_Rain_Move = false;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            NPC.TargetClosest();

            if (looking_at_player == false)
            {
                var f = NPC.velocity.ToRotation();
                NPC.rotation = NPC.rotation.AngleTowards(f, 0.6f); 
            }
            else
            {
                Vector2 pos = player.Center - NPC.Center;
                var f = pos.ToRotation();
                NPC.rotation = NPC.rotation.AngleTowards(f, 0.3f);
            }

            if (NPC.target < 0 || NPC.target == 255 || player.dead || !player.active)
            {
                NPC.velocity.Y = NPC.velocity.Y - .3f;
                if (NPC.timeLeft > 20)
                {
                    NPC.timeLeft = 20;
                    return;
                }
            }
            if (is_dashing == true)
            {
                NPC.velocity.X = NPC.velocity.X * 0.988f;
                NPC.velocity.Y = NPC.velocity.Y * 0.988f;
            }
            Move(new Vector2(Move_X, Move_Y));
            if (Move_Location == 0)
            {
                Move_X = 650;
                Move_Y = 450;
            }
            if (Move_Location == 1)
            {
                Move_X = 650;
                Move_Y = -550;
            }
            if (Move_Location == 2)
            {
                Move_X = -450;
                Move_Y = -350;
            }
            if (Move_Location == 3)
            {
                Move_X = -440;
                Move_Y = 350;
            }
            if (Move_Location == 4)
            {
                Move_X = 550;
                Move_Y = -350;
            }
            if (Move_Location == 5)
            {
                Move_X = -450;
                Move_Y = 450;
            }
            if (Meteor_Rain_Move == true)
            {
                Move_X = 0;
                Move_Y = -410;
            }
            if(Dash_Move == true)
            {
                Move_X = 500;
                Move_Y = 0;
            }
            if (Dash_Move_2 == true)
            {
                Move_X = -500;
                Move_Y = 0;
            }
            NPC.ai[0] += 1f;
            {
                
                if (NPC.ai[0] == 160f)
                {
                    looking_at_player = true;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 180f)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 200f)
                {
                    looking_at_player = false;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                /*
                if(Timer == 500)
                {
                    looking_at_player = true;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (Timer == 520)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (Timer == 540)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (Timer == 560)
                {
                    looking_at_player = false;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if(Timer == 600)
                {
                    rand_i = Main.rand.Next(3);
                    is_dashing = true;
                    looking_at_player = true;
                    should_move = false;
                }
                if(Timer == 700)
                {
                    if (rand_i == 0)
                    {
                        looking_at_player = false;
                        SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                        Dash();
                    }
                    if (rand_i == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                        Meteor_Shower();
                    }
                    if (rand_i == 2)
                    {
                        Huge_Meteor();
                    }
                    is_dashing = true;
                    looking_at_player = true;
                    should_move = false;
                }
                if (Timer == 760)
                {
                    if (rand_i == 0)
                    {
                        looking_at_player = false;
                        SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                        Dash();
                    }
                    if (rand_i == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                        Meteor_Shower();
                    }
                    if (rand_i == 2)
                    {
                        Huge_Meteor();
                    }
                    is_dashing = true;
                    looking_at_player = true;
                    should_move = false;
                }
                if (Timer == 820)
                {
                    if (rand_i == 0)
                    {
                        looking_at_player = false;
                        SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                        Dash();
                    }
                    if (rand_i == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                        Meteor_Shower();
                    }
                    if (rand_i == 2)
                    {
                        Huge_Meteor();
                    }
                    is_dashing = true;
                    looking_at_player = true;
                    should_move = false;
                }
                if (Timer == 880)
                {
                    is_dashing = false;
                    looking_at_player = false;
                    should_move = true;
                    Timer = 0;
                }
                */
                
                if (NPC.ai[0] == 360f)
                {
                    is_dashing = true;
                    looking_at_player = true;
                    Vector2 pos = NPC.Center - player.Center;
                    if (pos.X <= 0)
                    {
                        Dash_Move_2 = true;
                        Left = true;
                    }
                    else
                    {
                        Dash_Move = true;
                        Left = false;
                    }
                }
                if(NPC.ai[0] == 440f)
                {
                    PreDash();
                }
                if (NPC.ai[0] == 460f)
                {
                    should_move = false;
                    Dash_Move = false;
                    Dash_Move_2 = false;
                    looking_at_player = false;
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                }
                if (NPC.ai[0] == 510f)
                {
                    is_dashing = true;
                    looking_at_player = true;
                    should_move = true;
                    NPC.ai[1] = 7f;
                    Vector2 pos = NPC.Center - player.Center;
                    if (Left == false)
                    {
                        Dash_Move_2 = true;
                    }
                    else
                    {
                        Dash_Move = true;
                    }
                }
                if (NPC.ai[0] == 590f)
                {
                    PreDash();
                }
                if (NPC.ai[0] == 610f)
                {
                    looking_at_player = false;
                    should_move = false;
                    Dash_Move_2 = false;
                    Dash_Move = false;
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                }
                if (NPC.ai[0] == 660f)
                {
                    is_dashing = false;
                    looking_at_player = false;
                    should_move = true;
                    NPC.ai[1] = 5f;
                }
                if (NPC.ai[0] == 700f)
                {
                    looking_at_player = true;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 720f)
                {
                    looking_at_player = false;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 820f)
                {
                    looking_at_player = false;
                    Meteor_Rain_Move = true;
                    is_dashing = true;
                }
                if (NPC.ai[0] == 860f)
                {
                    SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                    Meteor_Shower();
                }
                if (NPC.ai[0] == 940f)
                {
                    SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                    Meteor_Shower();
                }
                if (NPC.ai[0] == 1020f)
                {
                    SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                    Meteor_Shower();
                }
                if (NPC.ai[0] == 1100f)
                {
                    SoundEngine.PlaySound(SoundID.Item124, NPC.position);
                    Meteor_Shower();
                }
                if (NPC.ai[0] == 1130f)
                {
                    looking_at_player = false;
                    should_move = true;
                    is_dashing = false;
                    Meteor_Rain_Move = false;
                    NPC.ai[1] = 6f;
                }
                if (NPC.ai[0] == 1260f)
                {
                    looking_at_player = true;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 1280f)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 1300f)
                {
                    looking_at_player = false;
                    SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.position);
                    Meteor_Spawner();
                }
                if (NPC.ai[0] == 1400f)
                {
                    looking_at_player = true;
                    should_move = false;
                    is_dashing = true;
                }
                if (NPC.ai[0] >= 1400f)
                {
                    // dust amount = 6
                    if (Main.rand.NextBool(Dust_amount))
                    {
                        Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.SolarFlare, NPC.velocity.X * -0.5f, NPC.velocity.Y * -0.5f, 0, default, 1.7f);
                        Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Torch, NPC.velocity.X * -0.5f, NPC.velocity.Y * -0.5f, 0, default, 1.7f);
                    }
                }
                if(NPC.ai[0] == 1430f)
                {
                    Dust_amount = 5;
                }
                if (NPC.ai[0] == 1450f)
                {
                    Dust_amount = 3;
                }
                if (NPC.ai[0] == 1460f)
                {
                    Dust_amount = 1;
                }
                if (NPC.ai[0] == 1490f)
                {
                    Huge_Meteor();
                    Dust_amount = 6;
                }

                if (NPC.ai[0] == 1520f)
                {
                    Dust_amount = 5;
                }
                if (NPC.ai[0] == 1540f)
                {
                    Dust_amount = 3;
                }
                if (NPC.ai[0] == 1550f)
                {
                    Dust_amount = 1;
                }
                if (NPC.ai[0] == 1580f)
                {
                    Huge_Meteor();
                    Dust_amount = 6;
                }
                if(NPC.ai[0] == 1610f)
                {
                    looking_at_player = false;
                    should_move = true;
                    is_dashing = false;
                    NPC.ai[1] = 5f;
                }
                if(NPC.ai[0] == 1700f)
                {
                    NPC.ai[0] = 0;
                }
                


                /*
                if (Timer == 10001)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                }
                if (Timer == 10061)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                }
                if (Timer == 10121)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                    is_dashing = true;
                }
                if (Timer == 10181)
                {
                    //Dash ends 1
                    Timer = 361;
                    is_dashing = false;
                }


                if (Timer == 11001)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                }
                if (Timer == 11061)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                }
                if (Timer == 11121)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
                    Dash();
                    is_dashing = true;
                }
                if (Timer == 11181)
                {
                    //Dash ends 2
                    Timer = 601;
                    is_dashing = false;
                }
                
                if (Timer >= 12000)
                {
                    is_dashing = true;
                    looking_at_player = true;
                }
                if(Timer == 12100)
                {
                    Tracking();
                }
                if (Timer == 12140)
                {
                    Huge_Meteor();
                }
                if (Timer == 12240)
                {
                    Tracking();
                }
                if (Timer == 12280)
                {
                    Huge_Meteor();
                }
                if (Timer == 12380)
                {
                    Tracking();
                }
                if (Timer == 12420)
                {
                    Huge_Meteor();
                }
                if (Timer == 12600)
                {
                    Timer = 0;
                    is_dashing = false;
                    looking_at_player = false;
                }
                */
            }
        }
        private void Move(Vector2 offset)
        {
            if (should_move == false)
            {
                return;
            }
            if (NPC.ai[0] >= 10000)
            {
                Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.SolarFlare, NPC.velocity.X * -0.5f, NPC.velocity.Y * -0.5f, 0, default, 1.7f);
                Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Torch, NPC.velocity.X * -0.5f, NPC.velocity.Y * -0.5f, 0, default, 1.7f);
                return;
            }
            player = Main.player[NPC.target];
            //speed = 7f;
            Vector2 moveTo = player.Center + offset;
            Vector2 move = moveTo - NPC.Center;
            float magnitude = Magnitude(move);
            if ( magnitude <= 80f)
            {
                Move_Location = Main.rand.Next(6);
                NPC.ai[1] = 6f;
            }
            if(Move_Location == Move_Location)
            {
                NPC.ai[1] += 0.1f;
            }
            if (magnitude > NPC.ai[1])
            {
                move *= NPC.ai[1] / magnitude;
            }
            float turnResistance = 16f;
            move = (NPC.velocity * turnResistance + move) / (turnResistance + 1f);
            magnitude = Magnitude(move);
            if (magnitude > NPC.ai[1])
            {
                move *= NPC.ai[1] / magnitude;
            }
            NPC.velocity = move;
            NPC.netUpdate = true;
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.SyncNPC, NPC.whoAmI);
            }
        }
        private void PreDash()
        {
            player = Main.player[NPC.target];
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.velocity.X *= 2.25f;
                NPC.velocity.Y *= 2.25f;
                {
                    float rotation = (float)Math.Atan2(NPC.Center.Y - player.position.Y, NPC.Center.X - player.position.X);
                    NPC.velocity.X = (float)(Math.Cos(rotation) * 9);
                    NPC.velocity.Y = (float)(Math.Sin(rotation) * 9);
                }
                NPC.netUpdate = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncNPC, NPC.whoAmI);
                }
            }
        }
        private void Dash()
        {
            player = Main.player[NPC.target];
            var distancevec2 = player.position - NPC.position;
            float magnitude = Magnitude(distancevec2);
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.velocity.X *= 2.25f;
                NPC.velocity.Y *= 2.25f;
                {
                    float rotation = (float)Math.Atan2(NPC.Center.Y - (player.position.Y + player.velocity.Y * 10), NPC.Center.X - (player.position.X + player.velocity.X * 10));
                    if (magnitude >= 700f)
                    {
                        magnitude = 700;
                    }
                    NPC.velocity.X = (float)(Math.Cos(rotation) * 9 * (magnitude / 230)) * -1;
                    NPC.velocity.Y = (float)(Math.Sin(rotation) * 9 * (magnitude / 230)) * -1;
                }
                NPC.netUpdate = true;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncNPC, NPC.whoAmI);
                }
            }
            for (int i = 0; i < 30; i++)
            {
                var smoke = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
                smoke.velocity *= 1.4f;
            }

            // Spawn a bunch of fire dusts.
            for (int j = 0; j < 20; j++)
            {
                var fireDust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                fireDust.noGravity = true;
                fireDust.velocity *= 7f;
                fireDust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                fireDust.velocity *= 3f;
            }

            // Spawn a bunch of smoke gores.
            for (int k = 0; k < 2; k++)
            {
                float speedMulti = 0.8f;
                if (k == 1)
                {
                    speedMulti = 1.6f;
                }

                var smokeGore = Gore.NewGoreDirect(NPC.GetSource_Death(), NPC.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1));
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity += Vector2.One;
                smokeGore = Gore.NewGoreDirect(NPC.GetSource_Death(), NPC.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1));
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity.X -= 1.2f;
                smokeGore.velocity.Y += 1.2f;
                smokeGore = Gore.NewGoreDirect(NPC.GetSource_Death(), NPC.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1));
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity.X += 1.2f;
                smokeGore.velocity.Y -= 1.2f;
                smokeGore = Gore.NewGoreDirect(NPC.GetSource_Death(), NPC.Center, default, Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1));
                smokeGore.velocity *= speedMulti;
                smokeGore.velocity -= Vector2.One;
            }
        }
        public override void OnKill()
        {
            InfernusSystem.downedRaiko = true;
        }
        private void Tracking()
        {
            player = Main.player[NPC.target];
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 velocity = player.Center - NPC.Center;
                float magnitude = Magnitude(velocity);
                if (magnitude > 0)
                {
                    velocity *= 8f / magnitude;
                }
                else
                {
                    velocity = new Vector2(0f, 5f);
                }

                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Meteor_Tracking>(), 0, NPC.whoAmI);
            }
        }
        private void Huge_Meteor()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                player = Main.player[NPC.target];
                Vector2 velocity = player.Center - NPC.Center;
                float magnitude = Magnitude(velocity);
                if (magnitude > 0)
                {
                    velocity *= 15f / magnitude;
                }
                else
                {
                    velocity = new Vector2(0f, 4.9f);
                }
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Meteor_Huge>(), 16, NPC.whoAmI);
            }
        }
        private void Meteor_Spawner()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                player = Main.player[NPC.target];
                Vector2 velocity = player.Center - NPC.Bottom;
                float magnitude = Magnitude(velocity);
                if (magnitude > 0)
                {
                    velocity *= 5f / magnitude;
                }
                else
                {
                    velocity = new Vector2(0f, 4.9f);
                }
                float rotation = MathHelper.ToRadians(10);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation, -rotation, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Meteor_Heat>(), 14, NPC.whoAmI);
                }
                float rotation2 = MathHelper.ToRadians(32);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation2, -rotation2, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Meteor_Heat>(), 14, NPC.whoAmI);
                }
            }
        }
        private void Meteor_Shower()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(100f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(200f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(400f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(500f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(600f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(700f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-100f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-200f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-300f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-500f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-600f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-700f, Main.rand.Next(new[] { 75f, 150f, 200f }) - 800f), new Vector2(0f, Main.rand.Next(new[] { 5f, 7f, 10f })), ModContent.ProjectileType<Meteor_Storm>(), 13, NPC.whoAmI);
            }
        }
        private float Magnitude(Vector2 mag)
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }
        public override void FindFrame(int frameHeight)
        {
            int startFrame = 0;
            int finalFrame = 2;

            int frameSpeed = 8;
            NPC.frameCounter += 0.7f;
            NPC.frameCounter += NPC.velocity.Length() / 13f;
            if (NPC.frameCounter > frameSpeed)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;

                if (NPC.frame.Y > finalFrame * frameHeight)
                {
                    NPC.frame.Y = startFrame * frameHeight;
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.SinglePlayer)
                {
                    Main.NewText("Meteors storm the upper atmosphere. Burning before they touch ground, such a sight to see.", 239, 106, 15);
                }
                if (Main.netMode == NetmodeID.Server)
                {
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral("Meteors storm the upper atmosphere. Burning before they touch ground, such a sight to see."), new(239, 106, 15), -1);
                }
            }

            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            if (NPC.life <= 0)
            {
                for (int k = 0; k < 16; k++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, 4f, -2.5f, 0, default, 1f);
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Meteorite, 4f, -2.5f, 0, default, 1f);
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.SolarFlare, 4f, -2.5f, 0, default, 1f);
                }
                for (int i = 0; i < 1; i++)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, new Vector2(Main.rand.Next(-6, 7), Main.rand.Next(-6, 7)), Mod.Find<ModGore>("Raiko_Head").Type);
                }
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)/* tModPorter Note: bossLifeScale -> balance (bossAdjustment is different, see the docs for details) */
        {
            NPC.damage = (int)(NPC.damage * 1.15f);
            NPC.lifeMax = (int)(NPC.lifeMax = 6860 * (int)balance);

            if (Main.masterMode == true)
            {
                NPC.lifeMax = (int)(NPC.lifeMax = 7980 * (int)balance);
                NPC.life = (int)(NPC.lifeMax = 7980 * (int)balance);
                NPC.damage = ((NPC.damage / 2) * 3);
            }
            if (Main.getGoodWorld == true)
            {
                NPC.scale = 1.1f;
                NPC.lifeMax = (int)(NPC.lifeMax = 8750 * (int)balance);
                NPC.life = (int)(NPC.lifeMax = 8750 * (int)balance);
                NPC.damage = ((NPC.damage / 10) * 13);
            }
        }
        public override void BossLoot(ref string name, ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            scale = 1.5f;
            return null;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
                new FlavorTextBestiaryInfoElement("Conceived from space itself, the vengeful spite meteor is here to get revenge for your actions")
            });
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<Boss1bag>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Tools.Day>()));

            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Placeable.Trophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Placeable.RaikoRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Items.Pets.RaikoPetItem>()));

            LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.Magic.MeteorEater>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<BoldnBash>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.Ranged.Firebow>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.Summon.Minion>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.Meteor>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Materials.Hot>(), 1, 58, 58));

            npcLoot.Add(notExpertRule);
        }
    }
}