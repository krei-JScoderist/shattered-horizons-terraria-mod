using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ShatteredHorizons.Content.Projectiles;

namespace ShatteredHorizons.Content.Items.Accessories.MarrowRend
{
	public class MarrowRend : ModItem
	{
		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;

			Item.accessory = true;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(0, 0, 10, 0); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<ScorpionTail.ScorpionTail>(), 1)
                .AddIngredient(ItemID.Bone, 45)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<MarrowRendPlayer>().HasMarrowRend = true;
		}
	}

	// player-side logic for the scorpion tail effects
	public class MarrowRendPlayer : ModPlayer {
		public bool HasMarrowRend;

		public override void ResetEffects() {
			HasMarrowRend = false;
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
		{
			if (!HasMarrowRend)
				return;

			// only care about player-fired ranged projectiles
			if (proj.owner != Player.whoAmI || proj.npcProj || proj.trap)
				return;

			if (!proj.DamageType.CountsAsClass<RangedDamageClass>())
				return;

			// 25% chance to inflict vanilla bleeding debuff
			if (Main.rand.NextBool(4)) // 1 in 4
			{
				target.AddBuff(BuffID.Bleeding, 180); // 3 seconds
			}

			// increase ranged damage against bleeding enemies
			if (target.HasBuff(BuffID.Bleeding))
			{
				modifiers.SourceDamage *= 1.12f;
				target.AddBuff(BuffID.Bleeding, 60); // extend bleeding by 1 second on hit
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!HasMarrowRend) return;

			if (proj.owner != Player.whoAmI || proj.npcProj || proj.trap) return; 

			if (!proj.DamageType.CountsAsClass<RangedDamageClass>()) return;

			if (proj.type == ModContent.ProjectileType<BoneShrapnel>()
				|| proj.type == ModContent.ProjectileType<ShroomiteSporeCloud>())
				return;
				
			if (hit.Crit)
			{
				int count = Main.rand.Next(2, 3);
				for (int i = 0; i < count; i++)
				{
					Vector2 velocity = Main.rand.NextVector2CircularEdge(6f, 6f);

					Projectile.NewProjectile(
						proj.GetSource_OnHit(target), 
						target.Center, 
						velocity, 
						ModContent.ProjectileType<BoneShrapnel>(), 
						(int)(damageDone * 0.2f), 
						0f, 
						Player.whoAmI);
				}
			}
		}
	}
}