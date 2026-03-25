using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Projectiles
{
	public class StormbinderSpark : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_459" ;
		public override void SetStaticDefaults()
        {
            // Total count animation frames
            Main.projFrames[Projectile.type] = 3;
        }
		
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			DrawOffsetX = -8;
			DrawOriginOffsetY = -8;

			Projectile.friendly = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = true;
			Projectile.alpha = 0;
			Projectile.DamageType = DamageClass.Magic;
		}

        public override void AI()
        {
            // Loop through the animation frames,
			if (++Projectile.frameCounter >= 5)
			{
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			}

			Projectile.rotation = Projectile.velocity.ToRotation();
        }

		public override void OnKill(int timeLeft)
		{
			// Target position is where this projectile died
			Vector2 target = Projectile.Center;

			// Spawn position in the sky above the target
			float spawnX = target.X + Main.rand.NextFloat(-100f, 100f); // randomize a bit
			float spawnY = target.Y - 1200f; // 600 pixels above
			Vector2 spawnPos = new Vector2(spawnX, spawnY);

			// Calculate velocity toward the target
			Vector2 velocity = Vector2.Normalize(target - spawnPos) * 16f; // adjust speed as needed

			// Spawn the lightning bolt (StormcallersFangLightningBolt)
			Projectile.NewProjectile(
				Projectile.GetSource_Death(),
				spawnPos,
				velocity,
				ModContent.ProjectileType<StormbinderLightning>(),
				Projectile.damage,
				Projectile.knockBack,
				Projectile.owner,
				ai0: target.X, // pass X into ai[0]
				ai1: target.Y  // pass Y into ai[1]
			);

			// Optional: thunder sound or dust effect
			SoundEngine.PlaySound(SoundID.Item122, target); // lightning strike sound
		}
	}
	
	public class StormbinderLightning : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_118" ;
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.scale = 1f; // don’t shrink with scale
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 10; // makes it appear instant
			Projectile.alpha = 255; // fully invisible
			Projectile.DamageType = DamageClass.Magic;
		}

		public override void AI()
		{
			// Use ai[0], ai[1] ONLY as the target coordinates (passed in by the spawner)
			Vector2 target = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			float distanceToTarget = Vector2.Distance(Projectile.Center, target);

			// Use localAI[0] and localAI[1] as the jagged zig-zag timers
			Projectile.localAI[0]++; // counter
			if (Projectile.localAI[0] >= Projectile.localAI[1])
			{
				Projectile.localAI[0] = 0;
				Projectile.localAI[1] = Main.rand.Next(10, 15); // 10–20 ticks

				// Random jagged angle but biased toward target
				Vector2 toTarget = Projectile.DirectionTo(target);
				float maxAngle = 15f; // degrees at long distance
				if (distanceToTarget < 100f)
					maxAngle = 5f; // tighten randomness when close
				if (distanceToTarget < 40f)
					maxAngle = 0f; // no randomness at all

				float angle = MathHelper.ToRadians(Main.rand.NextFloat(-maxAngle, maxAngle));
				Vector2 newVel = toTarget.RotatedBy(angle) * Projectile.velocity.Length();
				Projectile.velocity = newVel;
			}

			// Kill once it reaches close to target
			if (distanceToTarget < 40f)
			{
				Projectile.Kill();
			}

			// Dust trail
			Projectile.localAI[2] += 1f; // shift dust timer to another slot
			if (Projectile.localAI[2] > 9f)
			{
				for (int i = 0; i < 4; i++)
				{
					Vector2 pos = Projectile.position - Projectile.velocity * (i * 0.25f);

					int dust = Dust.NewDust(pos, 1, 1, DustID.Electric);
					Main.dust[dust].noGravity = true;
					Main.dust[dust].position = pos;
					Main.dust[dust].scale = 0.5f;
					Main.dust[dust].velocity *= 0.2f;
				}
			}
		}

	}
}
