using Infernus.Placeable;
using Infernus.Projectiles.Temporal_Glow_Squid.Boss;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Infernus.NPCs
{
    public class Boulder_Bat : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
        }

        private Player player;
        private float speed = 8f;
        float turnresistance = 34f;
        bool dropped_Boulder = false;
        int frameSpeed = 16;
        int timer;
        bool fliock = false;

        public override void SetDefaults()
        {
            NPC.lifeMax = 120;
            NPC.damage = 26;
            NPC.defense = 12;
            NPC.knockBackResist = 0.6f;
            NPC.width = 22;
            NPC.height = 22;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.HitSound = SoundID.NPCHit31;
            NPC.DeathSound = SoundID.NPCDeath4;
            Banner = Item.NPCtoBanner(NPCID.RockGolem);
            BannerItem = Item.BannerToItem(Banner);
            NPC.value = 40;
            DrawOffsetY = 20;
        }
        public override void AI()
        {
            NPC.rotation = NPC.velocity.X * 0.01f;
            NPC.GravityMultiplier *= 1.5f;
            NPC.MaxFallSpeedMultiplier *= 1.5f;

            Player player = Main.player[NPC.target];
            NPC.netUpdate = true;
            NPC.TargetClosest(false);

            if (dropped_Boulder == false)
            {
                Move(new Vector2(0, 360));
            }
            else
            {
                if (fliock == false)
                {
                    NPC.velocity.X = Main.rand.Next(-14, 14);
                    fliock = true;
                }
                NPC.velocity.Y = 3;
            }
            if (dropped_Boulder == true)
            {
                if (HeadAI_CheckCollisionForDustSpawns() == true)
                {
                    NPC.velocity = Vector2.Zero;
                    timer++;
                    Rectangle rect = NPC.getRect();

                    Dust.NewDust(new Vector2(rect.X, rect.Bottom), 0, Main.rand.Next(-1, 1), DustID.Smoke);
                }
                if (timer == 180)
                {
                    dropped_Boulder = false;
                    fliock = false;
                    timer = 0;
                }
            }
            if (NPC.velocity.X > 0)
            {
                NPC.spriteDirection = 1;
            }
            else
            {
                NPC.spriteDirection = -1;
            }

        }
        private void Drop_Boulder()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int h = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, ProjectileID.Boulder, 100, NPC.whoAmI);
                Main.projectile[h].hostile = true;
                Main.projectile[h].friendly = false;
            }
        }
        private bool HeadAI_CheckCollisionForDustSpawns()
        {
            int minTilePosX = (int)(NPC.Left.X / 16) - 3;
            int maxTilePosX = (int)(NPC.Right.X / 16) + 3;
            int minTilePosY = (int)(NPC.Top.Y / 16) - 3;
            int maxTilePosY = (int)(NPC.Bottom.Y / 16) + 3;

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

                    // If the tile is solid, then there's valid collision
                    if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType])
                    {
                        Vector2 tileWorld = new Point16(i, j).ToWorldCoordinates(0, 0);

                        if (NPC.Right.X + 1 > tileWorld.X && NPC.Left.X - 1 < tileWorld.X + 16 && NPC.Bottom.Y + 1 > tileWorld.Y && NPC.Top.Y - 1 < tileWorld.Y + 16)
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
        private void Move(Vector2 offset)
        {
            player = Main.player[NPC.target];
            turnresistance = 56f;

            Vector2 moveTo = player.Center - offset;
            Vector2 move = moveTo - NPC.Center;
            float magnitude = Magnitude(move);
            if (magnitude <= 80f)
            {
                dropped_Boulder = true;
                Drop_Boulder();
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
        private float Magnitude(Vector2 mag)
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (NPC.downedPlantBoss == true)
            {
                NPC.lifeMax = 550;
                NPC.life = NPC.lifeMax;
                NPC.damage = 60;
                NPC.knockBackResist = 0.2f;
                NPC.defense = 18;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            int startFrame = 0;
            int finalFrame = 3;

            if (dropped_Boulder == true)
            {
                startFrame = 4;
                finalFrame = 7;
            }
            else
            {
                startFrame = 0;
                finalFrame = 3;
            }
            NPC.frameCounter += 0.8f;
            NPC.frameCounter += NPC.velocity.Length() / 7f;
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
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }
            if (NPC.life <= 0)
            {
                for (int k = 0; k < 24; k++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone, 2.5f, -2.5f, 0, default, 1.2f);
                }
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.StoneBlock, 4, 4, 6));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Rock>(), 7, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.Ranged.July4th>(), 400, 1, 1));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
                new FlavorTextBestiaryInfoElement("A bat stuffed in a rocky sarcophagus, forever claimed by the stone that ensnared it.")
            });
        }
    }
}