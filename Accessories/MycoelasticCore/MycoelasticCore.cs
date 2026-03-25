using System;
using System.Linq;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ShatteredHorizons.Content.Items.Accessories.MycoelasticCore
{
	public class MycoelasticCore : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}
		
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 24;

			Item.accessory = true;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.buyPrice(gold: 1); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}

		public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BoneHelm, 1)
				.AddIngredient(ItemID.VolatileGelatin, 1)
				.AddIngredient(ItemID.SporeSac, 1)
				.AddIngredient(ItemID.Ectoplasm, 6)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) 
		{
			int[] blockedItems = new int[]
			{
				ItemID.BoneHelm,
				ItemID.VolatileGelatin,
				ItemID.SporeSac
			};
			
			return !blockedItems.Contains(incomingItem.type);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<MycoelasticCorePlayer>().mycoelasticCoreEquipped = true;
		}
	}

	public class MycoelasticCorePlayer : ModPlayer
	{
		public bool mycoelasticCoreEquipped;

		private int AFKdamage = 70;

		private int gelatinCounter;

		private static List<NPC> _hallucinationCandidates = new List<NPC>();

		private int insanityShadowCooldown;


		public override void ResetEffects()
		{
			mycoelasticCoreEquipped = false;
		}

		public override void PostUpdate()
		{
			if (!mycoelasticCoreEquipped)
				return;

			if (Main.myPlayer != Player.whoAmI)
				return;

			// === Volatile Gelatin effect ===
			gelatinCounter++;
			if (gelatinCounter > 40)
			{
				gelatinCounter = 0;
				TryShootGelatin();
			}

			// === Spore Sac effect ===
			TrySpawnSpore();

			// === BoneHelm effect ===
			SpawnHallucination();

		}

		private void TryShootGelatin()
		{
			float maxDistance = 640f;
			NPC target = null;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && npc.CanBeChasedBy(Player) && Collision.CanHit(Player, npc))
				{
					float dist = Vector2.Distance(npc.Center, Player.Center);
					if (dist < maxDistance)
					{
						maxDistance = dist;
						target = npc;
					}
				}
			}

			if (target != null)
			{
				Vector2 velocity = (target.Center - Player.Center).SafeNormalize(Vector2.Zero) * 12f;
				velocity.Y -= 1.3f;

				Projectile.NewProjectile(
					Player.GetSource_Accessory(Player.HeldItem),
					Player.Center,
					velocity,
					ProjectileID.VolatileGelatinBall,
					AFKdamage,
					7f,
					Player.whoAmI
				);
			}
		}

		private void TrySpawnSpore()
		{
			int damage = AFKdamage;
			float knockBack = 1.5f;

			if (Main.rand.Next(15) != 0)
				return;

			// count existing spores
			int num = 0;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (proj.active && proj.owner == Player.whoAmI && (proj.type == ProjectileID.SporeTrap || proj.type == ProjectileID.SporeTrap2))
				{
					num++;
				}
			}
			if (Main.rand.Next(15) < num || num >= 10)
				return;

			int attempts = 50;
			int size = 24;
			int checkSize = 90;

			for (int j = 0; j < attempts; j++)
			{
				int offset = Main.rand.Next(200 - j * 2, 400 + j * 2);
				Vector2 center = Player.Center + new Vector2(Main.rand.Next(-offset, offset + 1), Main.rand.Next(-offset, offset + 1));

				if (Collision.SolidCollision(center, size, size) || Collision.WetCollision(center, size, size))
					continue;

				center += new Vector2(size / 2f, size / 2f);

				if (!Collision.CanHit(Player.position, 1, 1, center, 1, 1) &&
					!Collision.CanHit(Player.position + new Vector2(0, -50f), 1, 1, center, 1, 1))
					continue;

				int tileX = (int)center.X / 16;
				int tileY = (int)center.Y / 16;
				bool valid = false;

				if (Main.rand.Next(3) == 0 && Main.tile[tileX, tileY] != null && Main.tile[tileX, tileY].WallType > WallID.None)
					valid = true;
				else
				{
					Vector2 checkCenter = center - new Vector2(checkSize / 2f);
					if (Collision.SolidCollision(checkCenter, checkSize, checkSize))
						valid = true;
					else if (Main.tile[tileX, tileY] != null && Main.tile[tileX, tileY].HasTile && Main.tile[tileX, tileY].TileType == TileID.Platforms)
						valid = true;
				}

				if (!valid)
					continue;

				// avoid overlap with other spores
				bool overlap = false;
				for (int k = 0; k < Main.maxProjectiles; k++)
				{
					Projectile proj = Main.projectile[k];
					if (proj.active && proj.owner == Player.whoAmI && proj.aiStyle == ProjAIStyleID.SporeTrap &&
						(center - proj.Center).Length() < 48f)
					{
						overlap = true;
						break;
					}
				}

				if (!overlap)
				{
					Projectile.NewProjectile(
						Player.GetSource_Accessory(Player.HeldItem),
						center,
						Vector2.Zero,
						567 + Main.rand.Next(2), // random between spore types
						damage,
						knockBack,
						Player.whoAmI
					);
					break;
				}
			}
		}

		private void SpawnHallucination()
		{
			Player player = Player;

			// Only run for local player
			if (player.whoAmI != Main.myPlayer)
				return;

			// Cooldown ticking
			insanityShadowCooldown = Math.Clamp(insanityShadowCooldown - 1, 0, 100);
			if (insanityShadowCooldown > 0)
				return;

			// Reset cooldown
			insanityShadowCooldown = Main.rand.Next(20, 101);

			float detectRange = 500f;
			int damage = AFKdamage;

			_hallucinationCandidates.Clear();

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];

				if (npc.CanBeChasedBy(player) &&
					Vector2.Distance(player.Center, npc.Center) <= detectRange &&
					Collision.CanHitLine(player.position, player.width, player.height, npc.position, npc.width, npc.height))
				{
					_hallucinationCandidates.Add(npc);
				}
			}

			if (_hallucinationCandidates.Count > 0)
			{
				Projectile.RandomizeInsanityShadowFor(
					Main.rand.NextFromCollection(_hallucinationCandidates),
					isHostile: false,
					out Vector2 spawnPos,
					out Vector2 spawnVel,
					out float ai0,
					out float ai1
				);

				Projectile.NewProjectile(
					Player.GetSource_Accessory(Player.HeldItem),
					spawnPos,
					spawnVel,
					ProjectileID.InsanityShadowFriendly,
					damage,
					0f,
					player.whoAmI,
					ai0,
					ai1
				);
			}
		}
	}
}