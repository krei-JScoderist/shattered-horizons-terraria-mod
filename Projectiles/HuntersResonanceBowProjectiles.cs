using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ShatteredHorizons.Common.GlobalProjectiles;

namespace ShatteredHorizons.Content.Projectiles
{
    public class HuntersResonanceShockArrows : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 14; // The width of projectile hitbox
            Projectile.height = 32; // The height of projectile hitbox
            Projectile.alpha = 0;

            Projectile.arrow = true;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.light = 0.5f;
            Projectile.alpha = 0;
            Projectile.scale = 1f;
            Projectile.timeLeft = 1200;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        private int bouncesLeft = 3;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // Spawn electric dust when bouncing
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Electric,
                             oldVelocity.X * 0.1f, oldVelocity.Y * 0.1f);
            }

            // Handle bounce logic
            bouncesLeft--;
            if (bouncesLeft <= 0)
            {
                Projectile.Kill();
            }
            else
            {
                // Reverse velocity appropriately
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
            }

            return false; // Don’t kill the projectile on collision
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Small electric burst on hit
            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(target.position, target.width, target.height, DustID.Electric);
            }
        }

        public override void OnKill(int timeLeft)
        {
            // Spawn the explosion projectile for area damage
            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                Projectile.Center,
                Vector2.Zero,
                ModContent.ProjectileType<ShockArrowExplosion>(),
                (int)(Projectile.damage * 0.75f), // 75% of the arrow's base damage
                Projectile.knockBack,
                Projectile.owner
            );

            // Circle of dust for visuals
            const int dustCount = 30;
            const float radius = 80f;
            for (int i = 0; i < dustCount; i++)
            {
                float angle = MathHelper.ToRadians(360f / dustCount * i);
                Vector2 offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
                Dust d = Dust.NewDustPerfect(Projectile.Center + offset, DustID.Electric, Vector2.Zero);
                d.noGravity = true;
                d.scale = 1.2f;
            }

            SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.7f, PitchVariance = 0.2f }, Projectile.Center);
        }
    }
    
    public class ShockArrowExplosion : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_121";
        public override void SetDefaults()
        {
            Projectile.width = 160; // diameter of effect
            Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2; // lasts only a few frames
            Projectile.tileCollide = false;
            Projectile.hide = true;
        }

        public override void AI()
        {
            // Optional: small visual pulse or dust burst here
        }
    }
}
