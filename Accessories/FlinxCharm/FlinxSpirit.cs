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

namespace ShatteredHorizons.Content.Items.Accessories.FlinxCharm
{
	public class FlinxSpirit : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 42;
			Projectile.height = 40;
			Projectile.alpha = 100;

			Projectile.timeLeft = 30;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 1;
			Projectile.aiStyle = 0;

			Projectile.DamageType = DamageClass.Summon;
			Projectile.ArmorPenetration = 999;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
		}

		public override void AI()
		{
			// Projectile.GetGlobalProjectile<GlobalHomingProjectile>()
            //     .EnableHoming(delay: 0, range: 900f, speed: 10f, turnStrength: 0.1f, requireLOS: true);

			// Decide facing direction
			if (Projectile.velocity.X < -0.1f)
			{
				Projectile.spriteDirection = -1; // face left
			}
			else if (Projectile.velocity.X > 0.1f)
			{
				Projectile.spriteDirection = 1; // face right
			}
		}
	}
}
