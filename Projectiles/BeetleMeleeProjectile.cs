using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using ShatteredHorizons.Common.GlobalProjectiles;

namespace ShatteredHorizons.Content.Projectiles
{
	public class BeetleMeleeProjectile : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			// Total count animation frames
			Main.projFrames[Projectile.type] = 3;
		}

		public override void SetDefaults()
		{
			Projectile.width = 22;
			Projectile.height = 18;

			Projectile.timeLeft = 600;
			//Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 0;
			Projectile.aiStyle = 0;

			Projectile.DamageType = DamageClass.Melee;
			Projectile.ArmorPenetration = 999;
			Projectile.friendly = true;
			Projectile.penetrate = 1;
		}

		public override void AI()
		{
			Projectile.velocity *= 1.02f;

			Projectile.GetGlobalProjectile<GlobalHomingProjectile>()
                .EnableHoming(delay: 15, range: 900f, speed: 10f, turnStrength: 0.1f, requireLOS: true);

			// Loop through the animation frames
			if (++Projectile.frameCounter >= 1)
			{
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			}

			// Decide facing direction
			if (Projectile.velocity.X < -0.1f)
			{
				Projectile.spriteDirection = -1; // face left
			}
			else if (Projectile.velocity.X > 0.1f)
			{
				Projectile.spriteDirection = 1; // face right
			}

			// ai[0] = timer
			Projectile.ai[0]++;

			// Grace period: no damage for first 15 ticks
			if (Projectile.ai[0] < 15f)
			{
				Projectile.friendly = false;
				return; // stay idle during grace period
			}
			Projectile.friendly = true;
		}

		private int bounces = 5;
        public override bool OnTileCollide(Vector2 oldVelocity) {
			bounces--;
			if (bounces <= 0) {
				Projectile.Kill();
			}
			else {
				Projectile.ai[0] += 0.1f;
				if (Projectile.velocity.X != oldVelocity.X) {
					Projectile.velocity.X = -oldVelocity.X;
				}
				if (Projectile.velocity.Y != oldVelocity.Y) {
					Projectile.velocity.Y = -oldVelocity.Y;
				}
				Projectile.velocity *= 1f;
			}
			return false;
		}

		// Helps identify it easily
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			// Flag the projectile as the killer if target dies
			if (target.life <= 0)
				Projectile.localAI[0] = 1f; 
			
			// Chance (e.g., 25%)
			if (Main.rand.NextFloat() < 0.1f)
			{
				float angle = Main.rand.Next(360); // evenly spaced in full circle
				Vector2 spread = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 13f;
				Projectile.NewProjectile(
					Main.LocalPlayer.GetSource_FromThis(),
					target.Center,
					spread,
					ModContent.ProjectileType<BeetleMeleeProjectile>(),
					damageDone / 2,
					3f 
				);
			}
		}
	}
}
