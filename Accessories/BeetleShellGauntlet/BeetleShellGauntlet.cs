using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Content.Buffs;

namespace ShatteredHorizons.Content.Items.Accessories.BeetleShellGauntlet
{
	public class BeetleShellGauntlet : ModItem
	{
		public static readonly int MeleeKnockback = 225;
        public static readonly int MeleeAdditiveDamageBonus = 20;
        public static readonly int MeleeSpeed = 15;

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MeleeKnockback, MeleeAdditiveDamageBonus, MeleeSpeed);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;
			
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(0, 10, 0, 0);

			Item.accessory = true;
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BeetleHusk, 8)
                .AddIngredient(ModContent.ItemType<TurtleshellGlove.TurtleshellGlove>(), 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) 
		{
			return incomingItem.type != ModContent.ItemType<TurtleshellGlove.TurtleshellGlove>();
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetKnockback(DamageClass.Melee) *= MeleeKnockback / 100f;
            player.GetDamage(DamageClass.Melee) += MeleeAdditiveDamageBonus / 100f;
			player.GetAttackSpeed(DamageClass.Melee) += MeleeSpeed / 100f;
			player.autoReuseGlove = true;
			player.meleeScaleGlove = true;
			
			player.magmaStone = true;
			player.GetModPlayer<FrozenGauntlet.FrozenGauntletPlayer>().FrostbiteMelee = true;
			player.GetModPlayer<TurtleshellGlove.TurtleshellGlovePlayer>().TurtleShellShockMelee = true;
			// player.GetModPlayer<BeetleShellGauntletPlayer>().BeetleShellMelee = true;
		}
	}


	public class BeetleShellGauntletPlayer : ModPlayer
	{
		public bool BeetleShellMelee;

		public override void ResetEffects() {
			BeetleShellMelee = false;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (BeetleShellMelee && item.DamageType.CountsAsClass<MeleeDamageClass>()) {
				if (Main.netMode != NetmodeID.MultiplayerClient) // only on server
				{
					for (int i = 0; i < 1; i++)
					{
						Vector2 velocity = Main.rand.NextVector2Circular(2f, 2f);
						Projectile.NewProjectile(
							target.GetSource_FromAI(),
							target.Center,
							velocity,
							ModContent.ProjectileType<Projectiles.BeetleMeleeProjectile>(),
							60,
							1f,
							Main.myPlayer
						);
					}
				}
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (BeetleShellMelee && (proj.DamageType.CountsAsClass<MeleeDamageClass>() && !proj.noEnchantments)) {
				if (Main.netMode != NetmodeID.MultiplayerClient) // only on server
				{
					for (int i = 0; i < 1; i++)
					{
						Vector2 velocity = Main.rand.NextVector2Circular(2f, 2f);
						Projectile.NewProjectile(
							target.GetSource_FromAI(),
							target.Center,
							velocity,
							ModContent.ProjectileType<Projectiles.BeetleMeleeProjectile>(),
							60,
							1f,
							Main.myPlayer
						);
					}
				}
			}
		}
	}
}