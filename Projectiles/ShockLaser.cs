using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;
using Terraria.Audio;

namespace ShatteredHorizons.Content.Projectiles
{
    public class ShockLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_632";
        private float beamLength = 0f;
        private const float MaxBeamLength = 1800f;
        private const float BeamWidth = 12f;

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20; // lasts 20 ticks (1/3 second)
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 direction = Vector2.Normalize(Projectile.velocity);

            // Update beam length by collision scan
            float[] samples = new float[3];
            Collision.LaserScan(Projectile.Center, direction, BeamWidth, MaxBeamLength, samples);
            beamLength = 0f;
            for (int i = 0; i < samples.Length; i++)
                beamLength += samples[i];
            beamLength /= samples.Length;

            // Light and sound
            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 1f);
            if (Projectile.timeLeft == 20)
                SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);

            // Hit NPCs manually
            DamageLine();
        }

        private void DamageLine()
        {
            Vector2 beamEnd = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitX) * beamLength;

            foreach (NPC npc in Main.npc)
            {
                if (npc.active && !npc.friendly && npc.CanBeChasedBy())
                {
                    float point = 0f;
                    if (Collision.CheckAABBvLineCollision(npc.Hitbox.TopLeft(), npc.Hitbox.Size(), Projectile.Center, beamEnd, BeamWidth, ref point))
                    {
                        NPC.HitInfo hit = new()
                        {
                            Damage = Projectile.damage,
                            Knockback = 0f,
                            HitDirection = Projectile.direction,
                            Crit = Main.rand.NextBool(Projectile.CritChance),
                        };
                        npc.StrikeNPC(hit);
                        npc.immune[Projectile.owner] = 10; // brief immunity to prevent rapid double-hits
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D laserTex = TextureAssets.Projectile[ProjectileID.LastPrismLaser].Value;
            Vector2 start = Projectile.Center - Main.screenPosition;
            Vector2 end = start + Projectile.velocity.SafeNormalize(Vector2.UnitX) * beamLength;

            // Set up beam thickness
            float thickness = BeamWidth;

            // Color and fade
            Color beamColor = new Color(120, 220, 255) * 1.5f; // electric cyan
            DelegateMethods.c_1 = beamColor;
            DelegateMethods.f_1 = 1f;

            // Blend mode additive for glow
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            // Draw outer glow beam
            Utils.DrawLaser(Main.spriteBatch, laserTex, start, end, new Vector2(thickness), DelegateMethods.RainbowLaserDraw);

            // Inner brighter core
            DelegateMethods.c_1 = Color.White * 1.2f;
            Utils.DrawLaser(Main.spriteBatch, laserTex, start, end, new Vector2(thickness * 0.4f), DelegateMethods.RainbowLaserDraw);

            // Restore default blend
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
    }
}
