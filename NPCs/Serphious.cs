using Infernus.Projectiles;
using Infernus.Projectiles.Raiko.Boss;
using Infernus.Projectiles.Temporal_Glow_Squid.Boss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Biomes;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Infernus.NPCs
{
    [AutoloadBossHead]
    public class Serphious : ModNPC
    {
        private Player player;
        private float speed = 11f;
        private bool Is_Spinning = false;
        int Spawn_Area;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;

            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Electrified] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
        }

        public override void SetDefaults()
        {
            NPC.lifeMax = 35000;
            NPC.damage = 70;
            NPC.defense = 38;
            NPC.knockBackResist = 0.0f;
            NPC.width = 100;
            NPC.height = 100;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.HitSound = SoundID.NPCHit56;
            NPC.DeathSound = SoundID.NPCDeath1;
            //AnimationType = NPCID.DemonEye;
            NPC.noTileCollide = true;
            NPC.value = Item.buyPrice(gold: 36);
            NPC.boss = true;
            Music = MusicLoader.GetMusicSlot("Infernus/Music/Eye_of_the_Ocean");
            NPC.behindTiles = true;
        }
        int Timer = 0;
        //bool waitingg = true;
        //bool moving = false;
        bool is_dashing = false;
        bool dashed_in_air = false;
        int jump_grace = 0;
        int jumps = 0;
        bool disable_movement = false;
        int air_grace_time = 30;

        bool sand_blast_air = false;
        bool sand_blast_ground = false;

        bool hover = false;
        bool sand_gysers = false;
        bool predictive_dash = false;
        bool sandnado = false;

        float surface = 0f;
        bool surfed = false;
        bool surfaced = false;
        bool dead_surfacing = false;
        float turnresistance = 36f;

        int x = 0;
        int y = 0;

        bool second_phase = false;
        int Move_Location = 0;
        bool sand_smash = false;
        int Move_X = 0;
        int Move_Y = 0;
        bool in_position = false;
        bool check_position = false;
        bool should_track = false;
        bool looking_at_player = false;
        bool once = false;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            NPC.netUpdate = true;
            NPC.TargetClosest(false);
            //NPC.direction = NPC.direction;
            var f = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            var target_distance = NPC.position - player.position;
            float targ_magnitude = Magnitude(target_distance);



            if (dead_surfacing == true)
            {
                Move(Vector2.Zero);
                float rah = player.position.Y - surface;
                player.position.Y -= 16f;
                NPC.damage = 0;
                NPC.alpha = 255;
                NPC.position = player.position;
                if (rah <= 30f)
                {
                    surfaced = true;
                    NPC.dontTakeDamage = false;
                    dead_surfacing = false;
                    dashed_in_air = true;
                    jumps = 67;
                }
                string gg = rah.ToString();
                Main.NewText(gg, 239, 106, 15);
                return;
            }

            if (second_phase == false && check_position == false)
            {
                Timer++;
            }
            if (NPC.life < NPC.lifeMax * 0.5f && second_phase == false)
            {
                y = (int)GenVars.worldSurfaceLow;
                //y = 1;
                x = (int)(NPC.position.X / 16) - 1;
                while (y < Main.worldSurface) 
                {
                    Tile tile = Main.tile[x, y];
                    if (WorldGen.SolidTile(x, y))
                    {
                        surface = y * 16;
                        break;
                    }
                    y++;
                }
                second_phase = true;
            }
            if (second_phase == true)
            {

                Dust.NewDustDirect(new Vector2(x * 16,surface), 1, 1, DustID.GreenTorch, 0f, 0f, 100, default, 1.5f);
                var gyu = player.position - new Vector2(x * 16, surface);
                float maggy = Magnitude(gyu);
                string gy = maggy.ToString();
                Main.NewText(gy, 239, 106, 15);
                if (surfed == false)
                {
                    Move(Vector2.Zero);
                    float rah = player.position.Y - surface;
                    player.velocity.X = 0;
                    NPC.damage = 0;
                    NPC.alpha = 255;
                    NPC.position = player.position;
                    if (rah <= 1f)
                    {
                        surfaced = true;
                        NPC.dontTakeDamage = false;
                        dead_surfacing = false;
                        //dashed_in_air = true;
                        NPC.alpha = 0;
                        surfed = true;
                        player.ClearBuff(BuffID.Shimmer);
                        player.position.Y -= 90f;
                        player.velocity.Y = -16f;
                        //jumps = 67;
                    }
                    return;
                }
            }


            if (hover == false && sandnado == false)
            {
                NPC.rotation = NPC.rotation.AngleTowards(f, 0.6f);
            }
            else if (sandnado == false && hover == true)
            {
                Vector2 pos = player.Center - NPC.Center;
                var face = pos.ToRotation() + MathHelper.PiOver2;
                NPC.rotation = NPC.rotation.AngleTowards(face, 0.3f);
            }
            else if (sandnado == true && hover == true)
            {
                NPC.rotation += 16f;
            }
            if (NPC.velocity.X > 0)
            {
                NPC.spriteDirection = 1;
            }
            else
            {
                NPC.spriteDirection = -1;
            }
            if (jump_grace > 0)
            {
                jump_grace--;
            }
            if(HeadAI_CheckCollisionForDustSpawns() == true || targ_magnitude >= 800)
            {
                if(is_dashing == false || disable_movement == true)
                {
                    Move(new Vector2(0, 0));
                }
            }
            if (HeadAI_CheckCollisionForDustSpawns() == true)
            {
                NPC.noGravity = true;
                if(dashed_in_air == true)
                {
                    //if (dead_surfacing == false)
                    //{
                     //   surface = NPC.position.Y;
                    //}
                    if (sand_blast_ground == true)
                    {
                        Lightning_BOOOM();
                        sand_blast_ground = false;
                    }
                    if (predictive_dash == true)
                    {
                        hover = true;
                        is_dashing = false;
                    }
                    if (jump_grace <= 0)
                    {
                        if (jumps > 0 && air_grace_time > 0)
                        {
                            air_grace_time = 0;
                        }
                        if(jumps > 0)
                        {
                            jumps--;
                            rand_jump();
                            jump_grace = 30;
                        }
                    }
                    else if (air_grace_time <= 0)
                    {
                        NPC.velocity.Y = 0;
                        NPC.velocity.X = 0;
                    }
                    if (jumps <= 0 && air_grace_time <= 0)
                    {
                        is_dashing = false;
                        dashed_in_air = false;
                    }
                    //Timer += 10;
                    //NPC.velocity.X = 0;
                    //NPC.velocity.Y = 0;
                }
                if (jumps == 0)
                {
                    jump_grace = 0;
                    if (targ_magnitude < 800f && hover == false)
                    {
                        if(second_phase == true)
                        {
                            Timer++;
                        }
                    }
                }
            }
            else
            {
                //if (dead_surfacing == false)
                //{
                    //surface = NPC.position.Y;
                //}
                if (is_dashing == true)
                {
                    dashed_in_air = true;
                    if (sand_blast_air == true)
                    {
                        Lightning_BOOOM();
                        sand_blast_air = false;
                    }
                    if(air_grace_time > 0)
                    {
                        air_grace_time--;
                    }
                }
                if (hover == true)
                {
                    NPC.velocity.X = 0;
                    NPC.velocity.Y = 0;
                    NPC.noGravity = true;
                    if (second_phase == true)
                    {
                        Timer++;
                    }
                }
                else
                {
                    NPC.noGravity = false;
                }
            }
            if (is_dashing == true)
            {
                NPC.velocity.X = NPC.velocity.X * 0.988f;
                NPC.velocity.Y = NPC.velocity.Y * 0.988f;
            }
            if (second_phase == true)
            {
                if (Timer == 200)
                {
                    disable_movement = true;
                    NPC.velocity.Y = 44;
                }
                if (Timer == 230)
                {
                    is_dashing = true;
                    air_grace_time = 30;
                    disable_movement = false;
                    Dash();
                    //jumps = Main.rand.Next(6, 9);
                    Timer = 231;
                }
                if (Timer == 330)
                {
                    disable_movement = true;
                    NPC.velocity.Y = 44;
                }
                if (Timer == 360)
                {
                    is_dashing = true;
                    air_grace_time = 30;
                    disable_movement = false;
                    Dash();
                    //jumps = Main.rand.Next(6, 9);
                    Timer = 361;
                }
                if (Timer == 500)
                {
                    disable_movement = true;
                    NPC.velocity.Y = 44;
                }
                if (Timer == 530)
                {
                    sand_blast_ground = true;
                    sand_blast_air = true;
                    is_dashing = true;
                    air_grace_time = 30;
                    disable_movement = false;
                    Dash();
                    jumps = Main.rand.Next(6, 9);
                    Timer = 531;
                }
                if (Timer == 680)
                {
                    hover = true;
                }
                if (Timer == 740)
                {
                    sand_gysers = true;
                }
                if (sand_gysers == true)
                {
                    if ((Timer % 37 == 0))
                    {
                        Sand_Gyhsers();
                    }
                }
                if (Timer == 1100)
                {
                    hover = false;
                    sand_gysers = false;
                }
                if (Timer == 1150)
                {
                    disable_movement = true;
                    NPC.velocity.Y = 44;
                }
                if (Timer == 1180)
                {
                    sand_blast_ground = true;
                    sand_blast_air = true;
                    is_dashing = true;
                    air_grace_time = 30;
                    disable_movement = false;
                    Dash();
                    jumps = Main.rand.Next(6, 9);
                    Timer = 1181;
                }
                if (Timer == 1300)
                {
                    hover = true;
                }
                if (Timer == 1340)
                {
                    predictive_dash = true;
                }
                if (predictive_dash == true && is_dashing == false)
                {
                    Tracking();
                    hover = true;
                }
                if (Timer == 1400)
                {
                    is_dashing = true;
                    hover = false;
                    air_grace_time = 30;
                    Dash_Flash();
                    Timer = 1401;
                }
                if (Timer == 1460)
                {
                    is_dashing = true;
                    hover = false;
                    air_grace_time = 30;
                    Dash_Flash();
                    Timer = 1461;
                }
                if (Timer == 1520)
                {
                    is_dashing = true;
                    hover = false;
                    air_grace_time = 30;
                    predictive_dash = false;
                    jumps = Main.rand.Next(6, 9);
                    Dash_Flash();
                    Timer = 1521;
                }
                if (Timer == 1700)
                {
                    hover = true;
                }
                if (Timer == 1740)
                {
                    sandnado = true;
                }
                if (sandnado == true)
                {
                    if (Timer == 1940)
                    {
                        SoundEngine.PlaySound(SoundID.Item95, NPC.position);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(-10, -10), ModContent.ProjectileType<Shark_Typhoon>(), 19, NPC.whoAmI);
                    }
                    if (Timer == 2140)
                    {
                        SoundEngine.PlaySound(SoundID.Item95, NPC.position);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(10, -10), ModContent.ProjectileType<Shark_Typhoon>(), 19, NPC.whoAmI);
                        hover = false;
                        Timer = 0;
                        sandnado = false;
                    }
                }
                if (Timer == 2300)
                {
                    Timer = 0;
                    //NPC.velocity.Y = 8;
                }
                return;
            }
            //first phase
            if (Move_Location == 0)
            {
                Move_X = 0;
                Move_Y = 0;
            }
            if (Move_Location == 1)
            {
                Move_X = 400;
                Move_Y = 400;
            }
            if (Move_Location == 2)
            {
                Move_X = -400;
                Move_Y = -400;
            }
            if (Move_Location == 3)
            {
                Move_X = 400;
                Move_Y = -400;
            }
            if (Move_Location == 4)
            {
                Move_X = -400;
                Move_Y = 400;
            }
            Move(new Vector2(Move_X, Move_Y));

            if (Timer == 240)
            {
                Move_Location = 1;
                check_position = true;
            }
            if (Timer == 260)
            {
                is_dashing = true;
                Dash();
            }
            if (Timer == 310)
            {
                is_dashing = false;
                Move_Location = 2;
                check_position = true;
            }
            if (Timer == 330)
            {
                is_dashing = true;
                Dash();
            }
            if (Timer == 380)
            {
                is_dashing = false;
                Move_Location = 3;
                check_position = true;
            }
            if (Timer == 400)
            {
                is_dashing = true;
                Dash();
            }
            if (Timer == 420)
            {
                is_dashing = false;
                Move_Location = 4;
                check_position = true;
            }
            if (Timer == 470)
            {
                is_dashing = false;
                Move_Location = 0;
            }
            if (Timer == 560)
            {
                Timer = 0;
            }
        }
        public override bool CheckDead()
        {
            dead_surfacing = true;
            NPC.life = 1000;
            NPC.dontTakeDamage = true;
            if (surfaced == true)
            {
                return true;
            }
            return false;
        }
        private bool HeadAI_CheckAirCollision()
        {
            int minTilePosX = (int)(NPC.Left.X / 16) - 1;
            int maxTilePosX = (int)(NPC.Right.X / 16) + 2;
            int minTilePosY = (int)(NPC.Top.Y / 16) - 1;
            int maxTilePosY = (int)(NPC.Bottom.Y / 16) + 2;

            // Ensure that the tile range is within the world bounds
            if (minTilePosX < 0)
                minTilePosX = 0;
            if (maxTilePosX > Main.maxTilesX)
                maxTilePosX = Main.maxTilesX;
            if (minTilePosY < 0)
                minTilePosY = 0;
            if (maxTilePosY > Main.maxTilesY)
                maxTilePosY = Main.maxTilesY;

            bool collision = false;

            // This is the initial check for collision with tiles.
            for (int i = minTilePosX; i < maxTilePosX; ++i)
            {
                for (int j = minTilePosY; j < maxTilePosY; ++j)
                {
                    Tile tile = Main.tile[i, j];

                    // If the tile is solid or is considered a platform, then there's valid collision
                    if (Main.tileSolid[tile.TileType] == false)
                    {
                        Vector2 tileWorld = new Point16(i, j).ToWorldCoordinates(0, 0);

                        if (NPC.Right.X > tileWorld.X && NPC.Left.X < tileWorld.X + 16 && NPC.Bottom.Y > tileWorld.Y && NPC.Top.Y < tileWorld.Y + 16)
                        {
                            // Collision found
                            collision = true;
                        }
                    }
                }
            }

            return collision;
        }
        private bool HeadAI_CheckCollisionForDustSpawns()
        {
            int minTilePosX = (int)(NPC.Left.X / 16) - 1;
            int maxTilePosX = (int)(NPC.Right.X / 16) + 2;
            int minTilePosY = (int)(NPC.Top.Y / 16) - 1;
            int maxTilePosY = (int)(NPC.Bottom.Y / 16) + 2;

            // Ensure that the tile range is within the world bounds
            if (minTilePosX < 0)
                minTilePosX = 0;
            if (maxTilePosX > Main.maxTilesX)
                maxTilePosX = Main.maxTilesX;
            if (minTilePosY < 0)
                minTilePosY = 0;
            if (maxTilePosY > Main.maxTilesY)
                maxTilePosY = Main.maxTilesY;

            bool collision = false;

            // This is the initial check for collision with tiles.
            for (int i = minTilePosX; i < maxTilePosX; ++i)
            {
                for (int j = minTilePosY; j < maxTilePosY; ++j)
                {
                    Tile tile = Main.tile[i, j];

                    // If the tile is solid or is considered a platform, then there's valid collision
                    if (tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType] && tile.TileFrameY == 0) || tile.LiquidAmount > 64)
                    {
                        Vector2 tileWorld = new Point16(i, j).ToWorldCoordinates(0, 0);

                        if (NPC.Right.X > tileWorld.X && NPC.Left.X < tileWorld.X + 16 && NPC.Bottom.Y > tileWorld.Y && NPC.Top.Y < tileWorld.Y + 16)
                        {
                            // Collision found
                            collision = true;

                            if (Main.rand.NextBool(100))
                                WorldGen.KillTile(i, j, fail: true, effectOnly: true, noItem: false);
                        }
                    }
                }
            }

            return collision;
        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            scale = 1.5f;
            return null;
        }
        public override void BossLoot(ref string name, ref int potionType)
        {
            potionType = ItemID.GreaterHealingPotion;
        }
        private void rand_jump()
        {
            NPC.velocity.Y = Main.rand.Next(-7, -2);
            NPC.velocity.X = Main.rand.Next(-3, 3);
        }
        private void rand_burrow()
        {
            NPC.velocity.Y = Main.rand.Next(2, 7);
            NPC.velocity.X = Main.rand.Next(-3, 3);
        }
        private void Teleport_Up_Center()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 position = player.Center + new Vector2(0f, -400f);
                NPC.Center = position;
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }
        }
        private void Teleport_Up_Center_Lightning()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 position = player.Center + new Vector2(0f, -700f);
                NPC.Center = position;
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }
        }
        private void Teleport_Up_Left()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 position = player.Center + new Vector2(500f, -400f);
                NPC.Center = position;
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }
        }
        private void Teleport_Up_Right()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 position = player.Center + new Vector2(-500f, -400f);
                NPC.Center = position;
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }
        }
        private void Teleport_Down_Left()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 position = player.Center + new Vector2(500f, 700f);
                NPC.Center = position;
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }
        }
        private void Teleport_Down_Right()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 position = player.Center + new Vector2(-500f, 700f);
                NPC.Center = position;
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;

            Rectangle frame;

            SpriteEffects sprite = SpriteEffects.FlipHorizontally;
            if (NPC.spriteDirection == 1)
            {
                sprite = SpriteEffects.FlipHorizontally;
            }
            else
            {
                sprite = SpriteEffects.None;
            }


                frame = texture.Frame();

            Vector2 frameOrigin = frame.Size() / 2f;
            Vector2 offset = new(NPC.width / 2 - frameOrigin.X, NPC.height * 1.5f - frame.Height);
            Vector2 drawPos = NPC.position - Main.screenPosition + frameOrigin + offset;

            Main.EntitySpriteDraw(texture, drawPos, frame, drawColor, NPC.rotation, frameOrigin, NPC.scale, sprite, 0);
            return false;
        }
        private void Lightning_Slug()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                player = Main.player[NPC.target];
                Vector2 velocity = player.Center - NPC.Bottom;
                float magnitude = Magnitude(velocity);
                if (magnitude > 0)
                {
                    velocity *= 7f / magnitude;
                }
                else
                {
                    velocity = new Vector2(0f, 6f);
                }
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                float rotation = MathHelper.ToRadians(12);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation, -rotation, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
                float rotation2 = MathHelper.ToRadians(24);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation2, -rotation2, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
                float rotation3 = MathHelper.ToRadians(36);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation3, -rotation3, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
                float rotation4 = MathHelper.ToRadians(48);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation4, -rotation4, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
            }
        }
        private void Shower()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                {
                    Vector2 velocity = new(0f, -8f);
                    float magnitude = Magnitude(velocity);
                    if (magnitude > 0)
                    {
                        velocity *= 4.5f / magnitude;
                    }

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Ice_Bolt>(), 18, NPC.whoAmI);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Tracking>(), 0, NPC.whoAmI);
                }
                {
                    Vector2 velocity = new(4f, 8f);
                    float magnitude = Magnitude(velocity);
                    if (magnitude > 0)
                    {
                        velocity *= 4.5f / magnitude;
                    }

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Ice_Bolt>(), 18, NPC.whoAmI);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Tracking>(), 0, NPC.whoAmI);
                }
                {
                    Vector2 velocity = new(-4f, 8f);
                    float magnitude = Magnitude(velocity);
                    if (magnitude > 0)
                    {
                        velocity *= 4.5f / magnitude;
                    }

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Ice_Bolt>(), 18, NPC.whoAmI);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Tracking>(), 0, NPC.whoAmI);
                }
                {
                    Vector2 velocity = new(-8f, 8f);
                    float magnitude = Magnitude(velocity);
                    if (magnitude > 0)
                    {
                        velocity *= 4.5f / magnitude;
                    }

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Ice_Bolt>(), 18, NPC.whoAmI);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Tracking>(), 0, NPC.whoAmI);
                }
                {
                    Vector2 velocity = new(8f, 8f);
                    float magnitude = Magnitude(velocity);
                    if (magnitude > 0)
                    {
                        velocity *= 4.5f / magnitude;
                    }

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Ice_Bolt>(), 18, NPC.whoAmI);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Tracking>(), 0, NPC.whoAmI);
                }
            }
        }
        private void Lightning_BOOOM()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(0f, 0f), ModContent.ProjectileType<Lightning_Boom>(), 24, NPC.whoAmI);
            }
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                player = Main.player[NPC.target];
                Vector2 velocity = player.Center - NPC.Bottom;
                float magnitude = Magnitude(velocity);
                if (magnitude > 0)
                {
                    velocity *= 7f / magnitude;
                }
                else
                {
                    velocity = new Vector2(0f, 6f);
                }
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                float rotation = MathHelper.ToRadians(12);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation, -rotation, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
                float rotation2 = MathHelper.ToRadians(24);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation2, -rotation2, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
                float rotation3 = MathHelper.ToRadians(36);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation3, -rotation3, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
                float rotation4 = MathHelper.ToRadians(48);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(rotation4, -rotation4, i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, perturbedSpeed, ModContent.ProjectileType<Lightning_Bolt>(), 14, NPC.whoAmI);
                }
            }
            SoundEngine.PlaySound(SoundID.NPCHit53, NPC.position);
            PunchCameraModifier modifier = new PunchCameraModifier(NPC.Center, (Main.rand.NextFloat() * ((float)Math.PI * 2f)).ToRotationVector2(), 20f, 6f, 20, 1000f, FullName);
            Main.instance.CameraModifiers.Add(modifier);
        }
        private void Sand_Gyhsers()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                var proj = ModContent.ProjectileType<Serphious_Sand_Gyser>();
                var damage = 24;
                float spawnarea = player.velocity.X * 45;
                Vector2 position = new Vector2(spawnarea + player.Center.X, NPC.Center.Y + 20);
                Vector2 position2 = new Vector2(player.Center.X, NPC.Center.Y + 20);

                Projectile.NewProjectile(NPC.GetSource_FromAI(), position, -Vector2.UnitY * 13, proj, damage, 6f, Main.myPlayer);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), position2, -Vector2.UnitY * 13, proj, damage, 6f, Main.myPlayer);
                for (int i = 0; i < 4; i++)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(player.Center.X - Main.rand.Next(-300, 300), NPC.Center.Y + 20), -Vector2.UnitY * 13, proj, damage, 6f, Main.myPlayer);
                }
            }
            SoundEngine.PlaySound(SoundID.Item94, NPC.position);
        }
        private void Lightning_Side_Right()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                var proj = ModContent.ProjectileType<Lightning_Bolt>();
                var damage = 24;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, 420f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, 280f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, 210f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, 140f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, 70f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, 0f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj,  damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, -140f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, -210f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, -280f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(Main.rand.Next(new[] { 75f, 150f, 200f }) + 1200f, -420f), new Vector2(Main.rand.Next(new[] { -3f, -5f, -7f }), 0f), proj, damage, NPC.whoAmI);
            }
            SoundEngine.PlaySound(SoundID.Item94, NPC.position);
        }
        private void Move(Vector2 offset)
        {
            if (is_dashing == true)
            {
                return;
            }
            player = Main.player[NPC.target];
            turnresistance = 36f;
            /*
            if (Timer >= 7000)
            {
                speed = 22f;
            }
            if (player.ZoneBeach == false)
            {
                speed = 22f;
            }
            else if (Main.expertMode == true)
            {
                speed = 11.8f;
            }
            */

            Vector2 moveTo = player.Center - offset;
            Vector2 move = moveTo - NPC.Center;
            float magnitude = Magnitude(move);
            if (second_phase == true && surfed == false && magnitude < 100f)
            {
                player.position.Y -= 16f;
                player.velocity.Y = 64f;
                player.AddBuff(BuffID.Shimmer, 60);
            }
            if (second_phase == false)
            {
                if (magnitude <= 200f)
                {
                    check_position = false;
                }
            }
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }
            move = (NPC.velocity * turnresistance + move) / (turnresistance + 1f);
            magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }
            NPC.velocity = move;
        }
        private void Tracking()
        {
            player = Main.player[NPC.target];
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 velocity = player.Center - NPC.Center;

                float rotation = (float)Math.Atan2(NPC.Center.Y - (player.position.Y + player.velocity.Y * 10), NPC.Center.X - (player.position.X + player.velocity.X * 10));
                velocity.X = (float)(Math.Cos(rotation) * 52) * -1;
                velocity.Y = (float)(Math.Sin(rotation) * 52) * -1;

                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<Lightning_Tracking>(), 0, NPC.whoAmI);
            }
        }
        private void Lightning_Trail()
        {
            player = Main.player[NPC.target];
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                var entitySource = NPC.GetSource_FromAI();
                Vector2 velocity = player.Center - NPC.Center;
                float magnitude = Magnitude(velocity);
                if (magnitude > 0)
                {
                    velocity *= 6f / magnitude;
                }
                else
                {
                    velocity = new Vector2(0f, 5f);
                }

                Projectile.NewProjectile(entitySource, NPC.Center, velocity, ModContent.ProjectileType<Lightning_Ball>(), 20, NPC.whoAmI);
            }
        }
        private void Bubbles_Square()
        {
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X - 140 , (int)NPC.Center.Y - 140, NPCID.DetonatingBubble, NPC.whoAmI);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X - 140, (int)NPC.Center.Y + 140, NPCID.DetonatingBubble, NPC.whoAmI);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 140, (int)NPC.Center.Y - 140, NPCID.DetonatingBubble, NPC.whoAmI);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 140, (int)NPC.Center.Y + 140, NPCID.DetonatingBubble, NPC.whoAmI);
        }
        private void Bubbles_Plus()
        {
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X - 0, (int)NPC.Center.Y - 140, NPCID.DetonatingBubble, NPC.whoAmI);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X - 140, (int)NPC.Center.Y + 0, NPCID.DetonatingBubble, NPC.whoAmI);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 140, (int)NPC.Center.Y - 0, NPCID.DetonatingBubble, NPC.whoAmI);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 0, (int)NPC.Center.Y + 140, NPCID.DetonatingBubble, NPC.whoAmI);
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)/* tModPorter Note: bossLifeScale -> balance (bossAdjustment is different, see the docs for details) */
        {
            NPC.damage = (int)(NPC.damage * 1.1f);
            NPC.lifeMax = (int)(NPC.lifeMax = 48000 * (int)balance);

            if (Main.masterMode == true)
            {
                NPC.lifeMax = (int)(NPC.lifeMax = 52000 * (int)balance);
                NPC.life = (int)(NPC.lifeMax = 52000 * (int)balance);
                NPC.damage = ((NPC.damage / 2) * 3);
            }
            if (Main.getGoodWorld == true)
            {
                NPC.scale = .6f;
                NPC.lifeMax = (int)(NPC.lifeMax = 56500 * (int)balance);
                NPC.life = (int)(NPC.lifeMax = 56500 * (int)balance);
                NPC.damage = ((NPC.damage / 10) * 13);
            }
        }
        public override void OnKill()
        {
            InfernusSystem.downedTigerShark = true;
        }
        private float Magnitude(Vector2 mag)
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }
        private void Dash()
        {
            player = Main.player[NPC.target];
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.velocity.X *= 1.8f;
                NPC.velocity.Y *= 1.8f;
                if (Main.expertMode == true)
                {
                    NPC.velocity.X *= 2.9f;
                    NPC.velocity.Y *= 2.9f;
                }
                {
                    float rotation = (float)Math.Atan2(NPC.Center.Y - (player.position.Y + player.height), NPC.Center.X - (player.position.X + player.width));
                    NPC.velocity.X = (float)(Math.Cos(rotation) * 18) * -1;
                    NPC.velocity.Y = (float)(Math.Sin(rotation) * 18) * -1;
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
                var fireDust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.WaterCandle, 0f, 0f, 100, default, 2f);
                fireDust.noGravity = true;
                fireDust.velocity *= 7f;
                fireDust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IcyMerman, 0f, 0f, 100, default, 1.5f);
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
            SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
        }
        private void Dash_Flash()
        {
            player = Main.player[NPC.target];
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.velocity.X *= 6f;
                NPC.velocity.Y *= 6f;
                {
                    float rotation = (float)Math.Atan2(NPC.Center.Y - (player.position.Y + player.velocity.Y * 10), NPC.Center.X - (player.position.X + player.velocity.X * 10));
                    NPC.velocity.X = (float)(Math.Cos(rotation) * 38) * -1;
                    NPC.velocity.Y = (float)(Math.Sin(rotation) * 38) * -1;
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
                var fireDust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.WaterCandle, 0f, 0f, 100, default, 2f);
                fireDust.noGravity = true;
                fireDust.velocity *= 7f;
                fireDust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IcyMerman, 0f, 0f, 100, default, 1.5f);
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
            SoundEngine.PlaySound(SoundID.ForceRoar, NPC.position);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            if (NPC.life <= 0)
            {
                for (int k = 0; k < 36; k++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, 4f, -2.5f, 0, default, 1f);
                }
                for (int i = 0; i < 1; i++)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, new Vector2(Main.rand.Next(-6, 7), Main.rand.Next(-6, 7)), Mod.Find<ModGore>("Shark_Head").Type);
                }
                for (int i = 0; i < 1; i++)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, new Vector2(Main.rand.Next(-6, 7), Main.rand.Next(-6, 7)), Mod.Find<ModGore>("Shark_Body").Type);
                }
                for (int i = 0; i < 1; i++)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, new Vector2(Main.rand.Next(-6, 7), Main.rand.Next(-6, 7)), Mod.Find<ModGore>("Shark_Tail").Type);
                }
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
                new FlavorTextBestiaryInfoElement("Tiger Sharks are rare fish to see, but when you reel in the wrong one... well, a feral amalgamation dosen't like being pestered.")
            });
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            int chance = 13;

            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<Items.BossSummon.SharkBag>()));

            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Placeable.SharkTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Placeable.SharkRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Items.Pets.RudeItem>()));

            LeadingConditionRule notExpertRule = new(new Terraria.GameContent.ItemDropRules.Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.HardMode.Magic.Lightning>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.HardMode.Melee.Electricice>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.HardMode.Summon.whiplight>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.HardMode.Ranged.Electricbow>(), 2));
            notExpertRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.HardMode.Ranged.Lightning_Daggers>(), 1, 175, 2580));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.JellyfishDivingGear, chance, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.WaterWalkingBoots, chance, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.SharkFin, chance, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemID.FloatingTube, chance, 1, 1));

            npcLoot.Add(notExpertRule);
        }
    }
}