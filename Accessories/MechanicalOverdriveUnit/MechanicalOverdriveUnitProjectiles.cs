using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Content.Buffs;
using Terraria.DataStructures;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using System.Collections.Generic;
using ShatteredHorizons.Common.GlobalProjectiles;
using System;

namespace ShatteredHorizons.Content.Items.Accessories.MechanicalOverdriveUnit
{
	public class OverdriveSawblade : ModProjectile
	{
		// public override void SetDefaults()
		// {
		// 	Projectile.width = 26;
		// 	Projectile.height = 26;
		// 	Projectile.friendly = true;
		// 	Projectile.DamageType = DamageClass.Melee;
		// 	Projectile.tileCollide = true;
		// 	Projectile.timeLeft = 120;
		// 	Projectile.penetrate = 4;
		// 	Projectile.aiStyle = 0;

		// 	Projectile.usesLocalNPCImmunity = true;
		// 	Projectile.localNPCHitCooldown = 120;
		// 	// Projectile.usesIDStaticNPCImmunity = true;
		// 	// Projectile.idStaticNPCHitCooldown = 60;
		// }

		// public override void AI()
        // {
        //     Player player = Main.player[Projectile.owner];

		// 	Projectile.rotation += 0.4f * Projectile.direction; // spinning visual

        //     // Dust trail while moving
        //     if (Projectile.velocity.Length() > 0.5f)
        //     {
        //         Dust dust = Dust.NewDustDirect(
        //             Projectile.position, 
        //             Projectile.width, 
        //             Projectile.height, 
        //             DustID.Sandnado, // change to other dust ID if you want
        //             Projectile.velocity.X * 0.2f, 
        //             Projectile.velocity.Y * 0.2f, 
        //             150, 
        //             default, 
        //             1.2f
        //         );
        //         dust.noGravity = true;
        //         dust.scale *= 1.1f; // slightly bigger for visibility
        //     }

        //     // ai[0] used as state timer
        //     Projectile.ai[0]++;

        //     if (Projectile.ai[0] < 30) 
        //     {
        //         // Outward phase - goes straight
        //         Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        //     }
        //     else
        //     {
        //         // Return phase
        //         Projectile.tileCollide = false;

        //         // Calculate vector back to player
        //         Vector2 toPlayer = player.Center - Projectile.Center;
        //         float speed = 12f; // return speed
        //         float inertia = 10f; // smooth turn
        //         toPlayer.Normalize();
        //         toPlayer *= speed;

        //         Projectile.velocity = (Projectile.velocity * (inertia - 1) + toPlayer) / inertia;
                

        //         Vector2 mountedCenter = player.MountedCenter;
        //         float nearPlayer = 20f;
        //         if (Projectile.Distance(mountedCenter) <= nearPlayer)
        //         {
        //             Projectile.Kill(); // Kill the projectile once it is close enough to the player
        //             return;
        //         }
        //     }
        // }

        // public override bool OnTileCollide(Vector2 oldVelocity)
        // {
        //     // When it hits a tile, force return to player
        //     Projectile.ai[0] = 30;
        //     Projectile.tileCollide = false;
        //     return false;
        // }

        // public int hits = 0;
        // public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        // {
		// 	SoundEngine.PlaySound(SoundID.Mech, Projectile.Center);

        //     hits++;
        //     if (hits < 5)
        //     {
        //         Projectile.velocity *= 0f;
        //         Projectile.ai[0] = 0;
        //     }
        //     else
        //     {
        //         Projectile.ai[0] = 30;
        //     }
            
        //     Projectile.tileCollide = false;

        //     // Optional: reduce damage slightly on return hits
        //     if (Projectile.ai[0] > 30)
        //     {
        //         Projectile.damage = (int)(Projectile.damage * 0.8f);
        //     }
        // }

        // public override void OnKill(int timeLeft)
        // {
        //     // Nice dust effect
        //     for (int i = 0; i < 15; i++)
        //     {
        //         Dust dust = Dust.NewDustDirect(
        //             Projectile.position,
        //             Projectile.width,
        //             Projectile.height,
        //             DustID.SandstormInABottle,
        //             Projectile.velocity.X * 0.5f,
        //             Projectile.velocity.Y * 0.5f,
        //             150,
        //             default,
        //             1.2f
        //         );
        //         dust.noGravity = true; // makes dust float
        //     }
        // }

		// // bone shards spawned from a crit should never themselves crit
		// // public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		// // {
		// // 	// always disable critical strikes on this helper projectile
		// // 	modifiers.DisableCrit();
		// // }

		// These properties wrap the usual ai arrays for cleaner and easier to understand code.
		// Are we sticking to a target?
		public bool IsStickingToTarget
		{
			get => Projectile.ai[0] == 1f;
			set => Projectile.ai[0] = value ? 1f : 0f;
		}

		// Index of the current target
		public int TargetWhoAmI
		{
			get => (int)Projectile.ai[1];
			set => Projectile.ai[1] = value;
		}

		public float StickTimer
		{
			get => Projectile.localAI[0];
			set => Projectile.localAI[0] = value;
		}

		public override void SetStaticDefaults()
		{
			ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
			Main.projFrames[Projectile.type] = 6;
		}

		public override void SetDefaults()
		{
			Projectile.width = 32;
			Projectile.height = 48;
			// DrawOffsetX = -20;
			// DrawOriginOffsetY = -20;
			Projectile.scale = 1f;
			Projectile.hide = true; // Makes the projectile completely invisible. We need this to draw our projectile behind enemies/tiles in DrawBehind()
			
			Projectile.aiStyle = 0;
			Projectile.timeLeft = 360;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;

			Projectile.DamageType = DamageClass.Melee;
			Projectile.friendly = true;
			Projectile.penetrate = 5;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 60;
		}

		public override void OnSpawn(IEntitySource source)
		{
			Projectile.frame = Main.rand.Next(4); // 0 to 5
		}

		public override void AI()
		{
			if (++Projectile.frameCounter >= 5)
			{
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			}
			
			UpdateAlpha();
			// Run either the Sticky AI or Normal AI
			// Separating into different methods helps keeps your AI clean
			if (IsStickingToTarget)
			{
				StickyAI();
			}
			else
			{
				NormalAI();
			}
		}

		private void NormalAI()
		{
			// You need to set position depending on what you are doing. You may need to subtract width/2 and height/2 as well to center the spawn rectangle.
			Vector2 position = Main.LocalPlayer.Center;
			Dust dust = Main.dust[Terraria.Dust.NewDust(Projectile.Center, 20, 20, DustID.Cobalt, 0f, 0f, 0, new Color(255, 255, 255), 1f)];
			dust.noGravity = true;

			// The projectile is rotated to face the direction of travel
			Projectile.rotation += Projectile.velocity.X * 0.05f;
		}

		private const int StickTime = 60 * 15; // 15 seconds
		private void StickyAI()
		{
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			StickTimer += 1f;

			// Every 30 ticks, the javelin will perform a hit effect
			int npcTarget = TargetWhoAmI;
			if (StickTimer >= StickTime || npcTarget < 0 || npcTarget >= 200)
			{ // If the index is past its limits, kill it
				Projectile.Kill();
			}
			else if (Main.npc[npcTarget].active && !Main.npc[npcTarget].dontTakeDamage)
			{
				// If the target is active and can take damage
				// Set the projectile's position relative to the target's center
				Projectile.Center = Main.npc[npcTarget].Center - Projectile.velocity * 2f;
				Projectile.gfxOffY = Main.npc[npcTarget].gfxOffY;
			}
			else
			{ // Otherwise, kill the projectile
				Projectile.Kill();
			}
			
			Projectile.rotation += Projectile.velocity.X * 0.05f;
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item117, Projectile.position); // Play a death sound
			Vector2 usePos = Projectile.position; // Position to use for dusts

			// Offset the rotation by 90 degrees because the sprite is oriented vertically.
			Vector2 rotationVector = (Projectile.rotation - MathHelper.ToRadians(90f)).ToRotationVector2(); // rotation vector to use for dust velocity
			usePos += rotationVector * 1f;

			// Spawn some dusts upon projectile death
			for (int i = 0; i < 20; i++)
			{
				// Create a new dust
				Dust dust = Dust.NewDustDirect(usePos, Projectile.width, Projectile.height, DustID.MechanicalCart);
				dust.position = (dust.position + Projectile.Center) / 2f;
				dust.noGravity = true;
				usePos -= rotationVector * 8f;
			}

		}

		private const int MaxStickingRune = 5; // This is the max amount of javelins able to be attached to a single NPC
		private readonly Point[] stickingRune = new Point[MaxStickingRune]; // The point array holding for sticking javelins

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			IsStickingToTarget = true; // we are sticking to a target
			TargetWhoAmI = target.whoAmI; // Set the target whoAmI
			Projectile.velocity = (target.Center - Projectile.Center) * 0.75f;
			Projectile.netUpdate = true;
		}


		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
		{
			// For going through platforms and such, javelins use a tad smaller size
			width = height = 10; // notice we set the width to the height, the height to 10. so both are 10
			return true;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			// By shrinking target hitboxes by a small amount, this projectile only hits if it more directly hits the target.
			// This helps the javelin stick in a visually appealing place within the target sprite.
			if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
			{
				targetHitbox.Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
			}
			// Return if the hitboxes intersects, which means the javelin collides or not
			return projHitbox.Intersects(targetHitbox);
		}

		public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
		{
			// If attached to an NPC, draw behind tiles (and the npc) if that NPC is behind tiles, otherwise just behind the NPC.
			if (IsStickingToTarget)
			{
				int npcIndex = TargetWhoAmI;
				if (npcIndex >= 0 && npcIndex < 200 && Main.npc[npcIndex].active)
				{
					if (Main.npc[npcIndex].behindTiles)
					{
						behindNPCsAndTiles.Add(index);
					}
					else
					{
						behindNPCsAndTiles.Add(index);
					}

					return;
				}
			}
			// Since we aren't attached, add to this list
			behindNPCsAndTiles.Add(index);
		}

		// Change this number if you want to alter how the alpha changes
		private const int AlphaFadeInSpeed = 25;

		private void UpdateAlpha()
		{
			// Slowly remove alpha as it is present
			if (Projectile.alpha > 0)
			{
				Projectile.alpha -= AlphaFadeInSpeed;
			}

			// If alpha gets lower than 0, set it to 0
			if (Projectile.alpha < 0)
			{
				Projectile.alpha = 0;
			}
		}
	}


//////////////////////////////////////////////////////////////////////////


	public class OverdrivePlasma : ModProjectile
	{
		// public override void SetStaticDefaults()
		// {
		// 	Main.projFrames[Projectile.type] = 5;
		// }
		
		public override void SetDefaults()
		{
			Projectile.width = 320;
			Projectile.height = 320;
			Projectile.alpha = 200;

			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;

			Projectile.DamageType = DamageClass.Magic;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.aiStyle = 0;

			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() 
		{
			// if (++Projectile.frameCounter >= 5)
			// {
			// 	Projectile.frameCounter = 0;
			// 	Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			// }

			Projectile.rotation += Projectile.velocity.X * 0.05f;

			Player player = Main.player[Projectile.owner];

			// follow player
			Vector2 idlePos = player.Center;
			Projectile.Center = Vector2.Lerp(Projectile.Center, idlePos, 1f);
		}
	}


////////////////////////////////////////////////////////////////////////


	public class OverdriveDrone : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			Main.projFrames[Projectile.type] = 5;
		}
		
		public override void SetDefaults()
		{
			Projectile.width = 36;
			Projectile.height = 40;
			Projectile.alpha = 0;

			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;

			Projectile.DamageType = DamageClass.Summon;
			Projectile.friendly = false;
			Projectile.penetrate = 1;
			Projectile.aiStyle = 0;
		}

		public override void AI() 
		{
			if (++Projectile.frameCounter >= 5)
			{
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			}

			Projectile.rotation += Projectile.velocity.X * 0.05f;

			Player player = Main.player[Projectile.owner];

			// follow player
			Vector2 idlePos = player.Center + new Vector2(0, -60);
			Projectile.Center = Vector2.Lerp(Projectile.Center, idlePos, 0.1f);

			// Look for target
			float closestTargetDistance = 700f;
			NPC targetNPC = null;
			// Prioritize the owner's minion attack target. (Right click or whip feature)
			if (Projectile.OwnerMinionAttackTargetNPC != null) {
				TryTargeting(Projectile.OwnerMinionAttackTargetNPC, ref closestTargetDistance, ref targetNPC);
			}

			// If no minion attack target or if it was out of range, find the closest enemy to target.
			if (targetNPC == null) {
				foreach (var npc in Main.ActiveNPCs) {
					TryTargeting(npc, ref closestTargetDistance, ref targetNPC);
				}
			}

			// ai[0] is the main cooldown timer (60 ticks = 1 seconds)
			// ai[1] tracks the burst shot timer (0, 10, 20 for 3 shots)
			if (targetNPC != null && Projectile.ai[0]-- <= 0) 
			{
				// Start burst sequence
				Projectile.ai[0] = 60; // reset main cooldown to 60 seconds
				Projectile.ai[1] = 0;   // start burst counter
			}

			// Fire shots during burst sequence
			if (targetNPC != null && Projectile.ai[1] >= 0 && Projectile.ai[1] < 21)
			{
				// Fire at ticks 0, 10, and 20
				if (Projectile.ai[1] == 0 || Projectile.ai[1] == 10 || Projectile.ai[1] == 20)
				{
					Vector2 dir = (targetNPC.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);
					float speed = 8f;

					Projectile.NewProjectile(
						Projectile.GetSource_FromAI(),
						Projectile.Center,
						dir * speed,
						ModContent.ProjectileType<OverdriveDroneShot>(),
						Projectile.damage,
						0f,
						Projectile.owner
					);
				}

				Projectile.ai[1]++;
			}
		}

		// Checks if npc is closer than current targetNPC. If so, adjust targetNPC and closestTargetDistance.
		private void TryTargeting(NPC npc, ref float closestTargetDistance, ref NPC targetNPC) {
			if (npc.CanBeChasedBy(this)) {
				float distanceToTargetNPC = Vector2.Distance(Projectile.Center, npc.Center);
				// Is this enemy closer than others? Is it in line of sight?
				if (distanceToTargetNPC < closestTargetDistance && Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height)) {
					closestTargetDistance = distanceToTargetNPC; // Set a new closest distance value
					targetNPC = npc;
				}
			}
		}
	}

    public class OverdriveDroneShot : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 4;
			Projectile.height = 4;
			Projectile.alpha = 255;

			Projectile.timeLeft = 180;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 2;

			Projectile.DamageType = DamageClass.Summon;
			Projectile.friendly = true;
			Projectile.penetrate = 1;
			Projectile.aiStyle = 0;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI()
		{
            for (int i = 0; i < 10; i++)
			{
				float x2 = Projectile.position.X - Projectile.velocity.X / 10f * (float)i;
				float y2 = Projectile.position.Y - Projectile.velocity.Y / 10f * (float)i;
				int dust = Dust.NewDust(new Vector2(x2, y2), 1, 1, DustID.TheDestroyer);
				Main.dust[dust].alpha = Projectile.alpha;
				Main.dust[dust].position.X = x2;
				Main.dust[dust].position.Y = y2;
				Main.dust[dust].velocity *= 0f;
				Main.dust[dust].noGravity = true;
			}
		}
	}


/////////////////////////////////////////////////////////////////////////


	public class OverdriveMissile : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.IsARocketThatDealsDoubleDamageToPrimaryEnemy[Type] = true; // Deals double damage on direct hits.
			ProjectileID.Sets.PlayerHurtDamageIgnoresDifficultyScaling[Type] = true; // Damage dealt to players does not scale with difficulty in vanilla.

			// This set handles some things for us already:
			// Sets the timeLeft to 3 and the projectile direction when colliding with an NPC or player in PVP (so the explosive can detonate).
			// Explosives also bounce off the top of Shimmer, detonate with no blast damage when touching the bottom or sides of Shimmer, and damage other players in For the Worthy worlds.
			ProjectileID.Sets.Explosive[Type] = true;

			// This set makes it so the rocket doesn't deal damage to players. Only used for vanilla rockets.
			// Simply remove the Projectile.HurtPlayer() part to stop the projectile from damaging its user.
			ProjectileID.Sets.RocketsSkipDamageForPlayers[Type] = true;
		}
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.penetrate = -1; // Infinite penetration so that the blast can hit all enemies within its radius.
			Projectile.DamageType = DamageClass.Ranged;
			
			// Projectile.GetGlobalProjectile<VortexWarpGlobal>().vortexWarp = true;

			// Rockets use explosive AI, ProjAIStyleID.Explosive (16). You could use that instead here with the correct AIType.
			// But, using our own AI allows us to customize things like the dusts that the rocket creates.
			// Projectile.aiStyle = ProjAIStyleID.Explosive;
			// AIType = ProjectileID.RocketI;
		}
		public override void AI() {
			// If timeLeft is <= 3, then explode the rocket.
			if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3) {
				Projectile.PrepareBombToBlow();
			}
			else {
				// Spawn dusts if the rocket is moving at or greater than half of its max speed.
				if (Math.Abs(Projectile.velocity.X) >= 8f || Math.Abs(Projectile.velocity.Y) >= 8f) {
					for (int i = 0; i < 2; i++) {
						float posOffsetX = 0f;
						float posOffsetY = 0f;
						if (i == 1) {
							posOffsetX = Projectile.velocity.X * 0.5f;
							posOffsetY = Projectile.velocity.Y * 0.5f;
						}

						// Spawn fire dusts at the back of the rocket.
						float dustSize = 3f;
						for (i = 0; i < dustSize; i++)
						{
							int num226 = Dust.NewDust(Projectile.position, 1, 1, DustID.TheDestroyer);
							Main.dust[num226].position = Projectile.Center - Projectile.velocity / dustSize * i;
							Main.dust[num226].velocity *= 0f;
							Main.dust[num226].noGravity = true;
							Main.dust[num226].alpha = 200;
							Main.dust[num226].scale = 0.5f;
						}
					}
				}

				// Increase the speed of the rocket if it is moving less than 1 block per second.
				// It is not recommended to increase the number past 16f to increase the speed of the rocket. It could start no clipping through blocks.
				// Instead, increase extraUpdates in SetDefaults() to make the rocket move faster.
				if (Math.Abs(Projectile.velocity.X) <= 15f && Math.Abs(Projectile.velocity.Y) <= 15f) {
					Projectile.velocity *= 1.1f;
				}
			}

			// Rotate the rocket in the direction that it is moving.
			// if (Projectile.velocity != Vector2.Zero) {
			// 	Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + MathHelper.PiOver2;
			// }
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.GetGlobalProjectile<GlobalHomingProjectile>()
                .EnableHoming(delay: 5, range: 800f, speed: 15f, turnStrength: 0.15f, requireLOS: true);
		}

		// When the rocket hits a tile, NPC, or player, get ready to explode.
		public override bool OnTileCollide(Vector2 oldVelocity) {
			//Projectile.velocity *= 0f; // Stop moving so the explosion is where the rocket was.
			Projectile.timeLeft = 3; // Set the timeLeft to 3 so it can get ready to explode.
			return false; // Returning false is important here. Otherwise the projectile will die without being resized (no blast radius).
		}

		public override void PrepareBombToBlow() {
			Projectile.tileCollide = false; // This is important or the explosion will be in the wrong place if the rocket explodes on slopes.
			Projectile.alpha = 255; // Make the rocket invisible.

			// Resize the hitbox of the projectile for the blast "radius".
			// Rocket I: 128, Rocket III: 200, Mini Nuke Rocket: 250
			// Measurements are in pixels, so 128 / 16 = 8 tiles.
			Projectile.Resize(128, 128);
			// Set the knockback of the blast.
			// Rocket I: 8f, Rocket III: 10f, Mini Nuke Rocket: 12f
			Projectile.knockBack = 8f;
		}

		public override void OnKill(int timeLeft) {
			// Vanilla code takes care ensuring that in For the Worthy or Get Fixed Boi worlds the blast can damage other players because
			// this projectile is ProjectileID.Sets.Explosive[Type] = true;. It also takes care of hurting the owner. The Projectile.PrepareBombToBlow
			// and Projectile.HurtPlayer methods can be used directly if needed for a projectile not using ProjectileID.Sets.Explosive

			// Play an exploding sound.
			SoundEngine.PlaySound(SoundID.Item14, Projectile.position);

			// Resize the projectile again so the explosion dust and gore spawn from the middle.
			// Rocket I: 22, Rocket III: 80, Mini Nuke Rocket: 50
			Projectile.Resize(22, 22);

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity * 0f, ModContent.ProjectileType<OverdriveMissileExplosion>(), 0, 0);


			// Main explosion dust
			for (int i = 0; i < 40; i++)
			{
				int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.TheDestroyer, 0f, 0f, 200, default, 1f);

				Dust dust = Main.dust[dustIndex];
				dust.noGravity = true;
				dust.velocity *= 2f;

				dustIndex = Dust.NewDust( Projectile.position, Projectile.width, Projectile.height, DustID.TheDestroyer, 0f, 0f, 200, default, 1.5f);
				dust = Main.dust[dustIndex];
				dust.noGravity = true;
				dust.velocity *= 1.2f;
			}
		}
	}

	public class OverdriveMissileExplosion : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			Main.projFrames[Projectile.type] = 7;
		}

		public override void SetDefaults()
		{
			Projectile.width = 98;
			Projectile.height = 98;
			Projectile.scale = 1f;
			Projectile.friendly = false;
			Projectile.aiStyle = 0;
			Projectile.timeLeft = 21;
		}

		public override Color? GetAlpha(Color lightColor) {
			// Always draw fully bright. This is important because sentries can usually be placed inside tiles where it would be dark.
			return Color.White;
		}

		public override void AI()
		{
			if (++Projectile.frameCounter >= 3)
			{
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			}
		}
	}
}
