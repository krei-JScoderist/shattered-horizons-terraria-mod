using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Content.Buffs;
using Terraria.DataStructures;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;

namespace ShatteredHorizons.Content.Items.Accessories.MarrowRend
{
	public class BoneShrapnel : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			Main.projFrames[Projectile.type] = 6; // 6 vertical frames in the sprite sheet

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6; // how many old positions to store
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; // 0 = default, 1 = custom trailing
        }

		public override void SetDefaults()
		{
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 120;
			Projectile.penetrate = 2;
			Projectile.aiStyle = 0;

			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 120;
			// Projectile.usesIDStaticNPCImmunity = true;
			// Projectile.idStaticNPCHitCooldown = 60;
		}

		public override void AI()
        {
			// Gravity strength (positive = pulls down faster)
			float gravity = 0.2f;

			// Terminal velocity cap
			float maxFallSpeed = 16f;

			// Apply gravity
			if (Projectile.velocity.Y < maxFallSpeed)
			{
				Projectile.velocity.Y += gravity;
			}

			// Optional: add a little rotation so it looks like it's tumbling
			Projectile.rotation += Projectile.velocity.X * 0.05f;
        }

		// bone shards spawned from a crit should never themselves crit
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			// always disable critical strikes on this helper projectile
			modifiers.DisableCrit();
		}

		public override void OnSpawn(IEntitySource source)
		{
			Projectile.frame = Main.rand.Next(6); // 0 to 5
		}

		public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int frameHeight = texture.Height / Main.projFrames[Projectile.type];
            Rectangle sourceRect = new Rectangle(0, frameHeight * Projectile.frame, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;

            // draw a trail matching the current frame
            if (Projectile.velocity.LengthSquared() > 0.1f)
            {
                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = Projectile.oldPos[k] + Projectile.Size / 2f - Main.screenPosition;
                    Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.spriteBatch.Draw(texture, drawPos, sourceRect, color, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0f);
                }
            }

            // draw the projectile itself using the chosen frame
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, sourceRect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0f);
            return false; // we've done custom drawing
        }

        public override void OnKill(int timeLeft)
        {
			SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
        }
	}

}
