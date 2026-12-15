using Infernus.Buffs;
using Infernus.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Net;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using static tModPorter.ProgressUpdate;

namespace Infernus.Projectiles
{
    public class Buzzsaw_Flail : ModProjectile
    {
        int hitt = 0;
        bool hit_enemy = false;
        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 54;
            Projectile.height = 54;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.scale = 1f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.timeLeft = 1000;
            Projectile.tileCollide = false;
            //Projectile.aiStyle = 2;
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
        }
        bool retracting = true;
        bool retracted = false;
        int Speed = 24;
        float lerp_mag = 0f;
        float lerp_bow = 0f;
        //bool charged = false;
        //bool charged_effect = false;
        bool tp = false;

        bool dropping = false;
        bool can_drop = true;
        bool dropped = false;
        Vector2 saved_vel = new Vector2(0, 0);
        private Player Owner => Main.player[Projectile.owner];

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 8;
            height = 8;
            fallThrough = true;

            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void AI()
        {
            SetSwordPosition();
            Player player = Main.player[Projectile.owner];
            
            double deg = (double)Projectile.ai[1];
            double rad = deg * (Math.PI / Speed);
            //double dist = 64;
            

            Vector2 distance = player.Center - Main.MouseWorld;

            Projectile.rotation += (float)Projectile.direction * 4;


            float magnitude = Magnitude(distance);
            if (magnitude > 300f)
            {
                magnitude = 300f;
            }
            if(magnitude < 90f)
            {
                magnitude = 90f;
            }

            if (hitt > 0)
            {
                hitt--;
            }

            if(player.channel)
            {
                if (lerp_mag >= magnitude && retracted == false)
                {
                    lerp_mag -= 3f;
                }
                if(lerp_mag <= (magnitude) && retracted == false)
                {
                    lerp_mag += 3f;
                }
                lerp_bow = lerp_mag * 0.5f;
                /*
                if (lerp_mag >= 300f)
                {
                    if (charged_effect == false)
                    {
                        for (int k = 0; k < 12; k++)
                        {
                            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Obsidian, 2.5f, -2.5f, 0, default, 1.2f);
                        }
                        charged_effect = true;
                    }

                    charged = true;
                }
                */
                double dist = lerp_mag;
                Projectile.timeLeft = 299;

                Projectile.position.X = player.Center.X - (int)(Math.Cos(rad) * dist) - Projectile.width / 2;
                Projectile.position.Y = player.Center.Y - (int)(Math.Sin(rad) * dist) - Projectile.height / 2;
            }
            else
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    var inertia = 4f;
                    Vector2 direction = player.Center - Projectile.Center;
                    float dist_check = Magnitude(direction);

                    if (player.dead || !player.active)
                    {
                        return;
                    }

                    if (player.controlUseItem && can_drop == true)
                    {
                        if (dropping == false)
                        {
                            Projectile.velocity.X = 0;
                            Projectile.velocity.Y = 0;
                            dropping = true;
                        }
                        if (dist_check >= 500f)
                        {
                            dropping = false;
                            can_drop = false;
                            retracted = true;
                            retracting = true;
                        }
                        Projectile.tileCollide = true;
                        Projectile.velocity.Y += 1f;
                        Projectile.timeLeft = 120;

                    }
                    else
                    {
                        if (dropping == true)
                        {
                            retracted = true;
                            retracting = true;
                            can_drop = false;
                        }
                        dropping = false;
                        if (retracting == true)
                        {
                            if (lerp_bow > 0f)
                            {
                                lerp_bow *= 0.65f;
                            }
                            direction.Normalize();
                            direction *= Speed;
                            Projectile.velocity = (Projectile.velocity * (inertia - 1) + direction) / inertia;

                            //Projectile.velocity.Y += Projectile.ai[0];
                        }
                        if (dist_check <= 20f)
                        {
                            if (retracted == false)
                            {
                                retracting = false;
                            }
                            if (tp == false)
                            {
                                Projectile.Center = player.Center;
                                tp = true;
                            }
                            if (retracted == true)
                            {
                                Projectile.Kill();
                            }
                            float speed = (float)Speed;
                            Vector2 VectorToCursor = Main.MouseWorld - Projectile.Center;
                            float DistToCursor = VectorToCursor.Length();

                            DistToCursor = speed / DistToCursor;
                            VectorToCursor *= DistToCursor;

                            Projectile.velocity = VectorToCursor;
                            saved_vel = VectorToCursor;
                            Projectile.tileCollide = true;
                        }
                        if (retracting == false && dist_check >= 260f)
                        {
                            retracting = true;
                            retracted = true;
                        }
                    }
                }
                
            }
            if (hitt == 0 && hit_enemy == true)
            {
                Projectile.velocity = saved_vel;
            }

            if(hitt == 0)
            {
                hit_enemy = false;
                Projectile.ai[1] += 1f;
            }
            /*
            if (charged == true)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.SparkForLightDisc, Projectile.velocity.X * -0.5f, Projectile.velocity.Y * -0.5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].scale = Main.rand.Next(70, 110) * 0.014f;
            }
            */
        }
        public void SetSwordPosition()
        {
            //Projectile.rotation = InitialAngle + Projectile.spriteDirection * Progress; // Set projectile rotation
            Vector2 armdir = Owner.Center - Projectile.Center;
            float rot = armdir.ToRotation();
            // Set composite arm allows you to set the rotation of the arm and stretch of the front and back arms independently
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rot + MathHelper.ToRadians(160f));
            //Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, rot);
            // set arm position (90 degree offset since arm starts lowered)
            Vector2 armPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, rot); // get position of hand

            // Adjust the position for reversed gravity.
            if (Owner.gravDir == -1f)
            {
                Projectile.rotation = 0f - Projectile.rotation;
                armPosition.Y = Owner.Bottom.Y + (Owner.position.Y - armPosition.Y);
            }

            armPosition.Y += Owner.gfxOffY;
            //Projectile.Center = armPosition; // Set projectile to arm position
            //Projectile.scale = Size * 1.2f * Owner.GetAdjustedItemScale(Owner.HeldItem); // Slightly scale up the projectile and also take into account melee size modifiers

            Owner.heldProj = Projectile.whoAmI; // set held projectile to this projectile
        }
        private static float Magnitude(Vector2 mag)
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }
        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];
            Projectile.Center = player.Center;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (dropping == false)
            {
                SoundEngine.PlaySound(SoundID.Item70, Projectile.position);
                for (int k = 0; k < 20; k++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SolarFlare, 2.5f, -2.5f, 0, default, 1.2f);
                }
                if (Projectile.velocity.Y != oldVelocity.Y)
                {
                    Projectile.velocity.Y = -oldVelocity.Y;
                }
                retracting = true;
                retracted = true;
                Projectile.tileCollide = false;
            }
            else
            {
                if (dropped == false)
                {
                    int damage = Projectile.damage * 2;
                    /*
                    if (charged == true)
                    {
                        damage *= 2;
                    }
                    */
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<Meteor_Flail_Explosion>(), damage, Projectile.knockBack, Projectile.owner);
                    dropped = true;
                }
                /*
                if (Projectile.velocity.Y != oldVelocity.Y)
                {
                    Projectile.velocity.Y = -oldVelocity.Y;
                }
                Projectile.velocity.Y *= 0.75f;
                Projectile.velocity.X *= .85f;
                */
            }
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 armdir = Owner.Center - Projectile.Center;
            float rot = armdir.ToRotation();
            float rot2 = armdir.ToRotation() + MathHelper.PiOver2;

            Vector2 p0 = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, rot + MathHelper.ToRadians(160f));

            Texture2D chainTexture = (Texture2D)ModContent.Request<Texture2D>("Infernus/Projectiles/Rock_Flail_Chain");

            Player player = Main.player[Projectile.owner];

            //Vector2 p0 = player.MountedCenter + new Vector2(player.direction * 20, -20);
            Vector2 p2 = Projectile.Center;

            Vector2 p1 = new Vector2();

            // 2. Calculate Rotation-Based Control Point (P1)
            Vector2 midPoint = (p0 + p2) / 2f;

            // Turn the projectile's float rotation angle into a directional Vector2
            // We invert it (-Score) if you want it to bow *away* from where it's pointing, 
            // or keep it positive to bow *towards* where it's pointing.
            Vector2 rotationVector = new Vector2((float)Math.Cos(rot2), (float)Math.Sin(rot2));

            // Adjust the multiplier (e.g., 40f) to control how dramatic the curve is
            float curveIntensity = lerp_bow;
            Vector2 curveOffset = -rotationVector * curveIntensity;

            // Combine midpoint with your rotation offset
            p1 = midPoint + curveOffset;
            /*
            else
            {
                Vector2 midPoint = (p0 + p2) / 2f;

                // Default gravity drop when sitting still
                Vector2 curveOffset = new Vector2(0, 30f);

                // If moving, add drag curve trailing behind the velocity direction
                if (Projectile.velocity.LengthSquared() > 0.1f)
                {
                    // Vector pointing opposite to the flight path
                    Vector2 dragDirection = -Vector2.Normalize(Projectile.velocity);

                    // Scale drag intensity by speed (faster flight = deeper bow in the line)
                    float speedModifier = Projectile.velocity.Length() * 4f;

                    // Blend gravity and velocity drag
                    curveOffset += dragDirection * speedModifier;
                }

                 p1 = midPoint + curveOffset;
            }
            */
            // 3. Draw the curved segments
            Texture2D lineTexture = TextureAssets.FishingLine.Value; // Standard line texture
            Color lineColor = Color.White; // Change to your preferred line color

            Vector2 previousPoint = p0;
            int segments = 16; // Higher number = smoother curve, lower = better performance

            for (int i = 1; i <= segments; i++)
            {
                float t = (float)i / segments;

                // The Quadratic Bezier Math
                float u = 1 - t;
                Vector2 currentPoint = (u * u * p0) + (2 * u * t * p1) + (t * t * p2);

                // Calculate vector between this segment and the last one
                Vector2 dist = currentPoint - previousPoint;
                float rotation = (float)Math.Atan2(dist.Y, dist.X) - MathHelper.PiOver2;
                float scaleY = dist.Length() / lineTexture.Height; // Stretch texture to reach next point

                // Draw the segment
                Main.EntitySpriteDraw(
                    chainTexture,
                    previousPoint - Main.screenPosition,
                    null,
                    lineColor,
                    rotation,
                    new Vector2(lineTexture.Width / 2f, 0), // Origin at top-center of texture
                    new Vector2(1, scaleY),
                    SpriteEffects.None,
                    0
                );

                previousPoint = currentPoint;
            }
            Texture2D projectileTexture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPosition = Projectile.position + new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
            Vector2 drawOrigin = new Vector2(projectileTexture.Width, projectileTexture.Height) / 2f;
            Color drawColor = Projectile.GetAlpha(lightColor);
            drawColor.A = 127;
            drawColor *= 0.5f;
            int launchTimer = (int)Projectile.ai[1];
            if (launchTimer > 5)
                launchTimer = 5;

            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;

            for (float transparancy = 1f; transparancy >= 0f; transparancy -= 0.125f)
            {
                float opacity = 1f - transparancy;
                Vector2 drawAdjustment = Projectile.velocity * -launchTimer * transparancy;
                Main.EntitySpriteDraw(projectileTexture, drawPosition + drawAdjustment, null, drawColor * opacity, Projectile.rotation, drawOrigin, Projectile.scale * 1.15f * MathHelper.Lerp(0.5f, 1f, opacity), spriteEffects, 0);
            }


            return true;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (dropping == true)
            {
                modifiers.SourceDamage *= .5f;
            }
            /*
            if (charged == true)
            {
                modifiers.ScalingBonusDamage += 1f;
            }
            */
            if (retracting == false || retracted == true)
            {
                //if (charged == true)
                //{
                //    modifiers.SourceDamage *= 1f;
                //}
            }
            else
            {
                modifiers.SourceDamage *= 1.5f;
            }

            modifiers.HitDirectionOverride = (Main.player[Projectile.owner].Center.X < target.Center.X) ? 1 : (-1);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            /*
            SoundEngine.PlaySound(SoundID.Item70, Projectile.position);
            if (Main.rand.NextBool(2))
            {
                target.AddBuff(BuffID.OnFire, 300);
            }
            */
            if (hit_enemy == false)
            {
                Projectile.velocity = Vector2.Zero;
                hit_enemy = true;
            }
            if (hitt == 0)
            {
                hitt = 8;
            }
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.SilverBulletSparkle,
                new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox) },
                Projectile.owner);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust.NewDustPerfect(Projectile.Center, DustID.Stone);
            }
        }
    }
}