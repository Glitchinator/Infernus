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
        private float speed = 8f;
        float turnresistance = 36f;
        public override void SetDefaults()
        {
            NPC.lifeMax = 960;
            NPC.damage = 22;
            NPC.defense = 16;
            NPC.knockBackResist = 0.1f;
            NPC.width = 40;
            NPC.height = 38;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit19;
            NPC.DeathSound = SoundID.NPCDeath12;
            NPC.value = 35;
            NPC.npcSlots = 1.5f;
        }
        int timer = 0;
        bool disable_movement = false;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            NPC.netUpdate = true;
            NPC.TargetClosest(false);


            if (disable_movement == false)
            {
                Move(new Vector2(0, 0));
            }
            else
            {
                NPC.velocity.X = 0;
                NPC.velocity.Y = 0;
            }

            timer++;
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
            turnresistance = 36f;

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
            NPC.velocity = move;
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