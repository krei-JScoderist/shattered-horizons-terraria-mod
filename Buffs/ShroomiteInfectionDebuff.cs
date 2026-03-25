using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Content.Projectiles;

namespace ShatteredHorizons.Content.Buffs
{
	public class ShroomiteInfectionDebuff : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}

	public class SporeInfectedGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		private int sporeTimer = 0;

		public override void AI(NPC npc)
		{
			if (npc.HasBuff(ModContent.BuffType<ShroomiteInfectionDebuff>()))
			{
				sporeTimer++;
				if (sporeTimer >= 45) // every 1.5 seconds
				{
					sporeTimer = 0;

					if (Main.netMode != NetmodeID.MultiplayerClient) // only on server
					{
						// Spawn 2–4 spores randomly around the NPC
						int sporeCount = Main.rand.Next(1, 2);
						for (int i = 0; i < sporeCount; i++)
						{
							Vector2 velocity = Main.rand.NextVector2Circular(2f, 2f);
							Projectile.NewProjectile(
								npc.GetSource_FromAI(),
								npc.Center,
								velocity,
								ModContent.ProjectileType<ShroomiteSporeCloud>(),
								60,   // damage
								0f,   // knockback
								Main.myPlayer
							);
						}
					}
				}
			}
			else
			{
				sporeTimer = 0;
			}
		}
	}
}
