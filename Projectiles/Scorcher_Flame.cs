using Infernus.Projectiles.Temporal_Glow_Squid.Boss;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Infernus.Projectiles
{

    public class Scorcher_Flame : ModProjectile
    {

        public override string Texture => "Infernus/Items/Weapon/Melee/Hatchet";
        bool Touching_Tile = false;
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.netImportant = true;
            Projectile.timeLeft = 500;
            Projectile.alpha = 255;
        }
        public override void AI()
        {
            if (Main.rand.NextBool(2))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Smoke, Main.rand.Next(-2, 3), Main.rand.Next(-2, 3));
            }
            int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.SolarFlare, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Main.dust[dust].noGravity = true;


            Projectile.velocity.Y = Projectile.velocity.Y + 0.1f;
            if (Projectile.velocity.Y > 18f)
            {
                Projectile.velocity.Y = 18f;
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {

            Projectile.velocity.X = Projectile.velocity.X * .94f;
            Projectile.velocity.Y = Projectile.velocity.Y * .94f;
            return false;
        }
    }
}