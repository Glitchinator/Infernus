using Infernus.Placeable;
using Infernus.Projectiles;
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
    public class Boulder_Cloud : ModNPC
    {
        private Player player;
        private float speed = 9f;
        float turnresistance = 56f;
        public override void SetDefaults()
        {
            NPC.lifeMax = 170;
            NPC.damage = 30;
            NPC.defense = 16;
            NPC.knockBackResist = 0.1f;
            NPC.width = 28;
            NPC.height = 28;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit38;
            NPC.DeathSound = SoundID.NPCDeath38;
            NPC.value = 35;
        }
        int timer = 0;
        bool disable_movement = false;
        public override void AI()
        {
            NPC.GravityMultiplier *= 1.5f;
            NPC.MaxFallSpeedMultiplier *= 1.5f;

            Player player = Main.player[NPC.target];
            NPC.netUpdate = true;
            NPC.TargetClosest(false);

            NPC.rotation += (float)NPC.velocity.X * 1.2f;
            if (disable_movement == false)
            {
                Move(new Vector2(0, 0));
                Rectangle rect = NPC.getRect();

                Dust.NewDust(new Vector2(rect.X, rect.Bottom), 0, 0, DustID.Smoke);
            }
            else
            {
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }

            Collision.StepUp(ref NPC.position,ref NPC.velocity,NPC.width,NPC.height,ref NPC.stepSpeed,ref NPC.gfxOffY);


            if(HeadAI_CheckCollisionForDustSpawns() == true)
            {
                if (NPC.position.X == NPC.oldPosition.X)
                {
                    NPC.velocity.Y = -8;
                }
            }

            //timer++;
            if (timer == 360)
            {
                disable_movement = true;
            }
            if (timer > 460)
            {
                if (timer % 45 == 0)
                {
                    InkBolt();
                }
            }
            if (timer == 700)
            {
                disable_movement = false;
                timer = 0;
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

                        if (NPC.Right.X + 20 > tileWorld.X && NPC.Left.X - 20 < tileWorld.X + 16 && NPC.Bottom.Y + 20 > tileWorld.Y && NPC.Top.Y - 20 < tileWorld.Y + 16)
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
        private void InkBolt()
        {
            if (NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<Boulder_Cloud_Minion>(), NPC.whoAmI);
            }
        }
        private void Move(Vector2 offset)
        {
            player = Main.player[NPC.target];
            turnresistance = 56f;

            Vector2 moveTo = player.Center - offset;
            Vector2 move = moveTo - NPC.Center;
            float magnitude = Magnitude(move);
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
            NPC.velocity.X = move.X;
        }
        private float Magnitude(Vector2 mag)
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }
            if (NPC.life <= 0)
            {
                for (int k = 0; k < 20; k++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Stone, 2.5f, -2.5f, 0, default, 1.2f);
                }
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.StoneBlock, 1, 4, 6));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Rock>(), 4, 2, 3));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Weapon.Ranged.July4th>(), 400, 1, 1));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
                new FlavorTextBestiaryInfoElement("A crag ripped from the crust of the earth as it floats high in the sky raining pure water down below. It might be a cause of severe weather.")
            });
        }
    }
}