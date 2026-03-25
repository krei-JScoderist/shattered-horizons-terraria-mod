using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Common.GlobalProjectiles;

namespace ShatteredHorizons.Content.Projectiles
{
    public class LunarWisp : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.scale = 1f;
            Projectile.alpha = 0;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.ArmorPenetration = 999;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Projectile.ai[0]++;

            // After delay, begin homing
            if (Projectile.ai[0] >= 15 && Projectile.ai[1] >= 0 && Projectile.ai[1] < Main.maxNPCs)
            {
                NPC target = Main.npc[(int)Projectile.ai[1]];

                if (target.active && !target.friendly && target.life > 0)
                {
                    Vector2 direction = target.Center - Projectile.Center;
                    if (direction.Length() > 0)
                        direction.Normalize();

                    // Desired velocity
                    direction *= 16f; // homing speed

                    // Smooth curve: blend current velocity with target direction
                    float lerpStrength = 0.1f; // smaller = smoother curve
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, direction, lerpStrength);
                }
            }

            // Dust trail (Spectre-style with your 4 dusts)
            if (Projectile.localAI[0]++ > 4f)
            {
                for (int i = 0; i < 1; i++)
                {
                    // int[] dustChoices = new int[] { 259, 229, 72, 135, };
                    // int dustType = Main.rand.Next(dustChoices);
                    int dustType = 229;
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 0, default, 0.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].alpha = 200;
                    Main.dust[d].velocity *= 0f;
                }
            }
        }
    }
}