using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace ShatteredHorizons.Content.Items.Accessories.FrozenGauntlet
{
	public class FrozenGauntlet : ModItem
	{
		public static readonly int MeleeKnockback = 12;
        public static readonly int MeleeAdditiveDamageBonus = 12;
        public static readonly int MeleeSpeed = 12;

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MeleeKnockback, MeleeAdditiveDamageBonus, MeleeSpeed);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;
			
			Item.rare = ItemRarityID.Lime;
			Item.value = Item.sellPrice(0, 0, 10, 0);

			Item.accessory = true;
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FrostCore, 1)
                .AddIngredient(ItemID.MechanicalGlove, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) 
		{
			return incomingItem.type != ItemID.FireGauntlet;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetDamage(DamageClass.Melee) += MeleeAdditiveDamageBonus / 100f;
			player.GetAttackSpeed(DamageClass.Melee) += MeleeSpeed / 100f;
            player.kbGlove = true;
			player.autoReuseGlove = true;
			player.meleeScaleGlove = true;
			player.GetModPlayer<FrozenGauntletPlayer>().FrostbiteMelee = true;
		}
	}


	public class FrozenGauntletPlayer : ModPlayer
	{
		public bool FrostbiteMelee;

		public override void ResetEffects() {
			FrostbiteMelee = false;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (FrostbiteMelee && item.DamageType.CountsAsClass<MeleeDamageClass>()) {
				if (Main.rand.Next(7) == 0)
				{
					target.AddBuff(BuffID.Frostburn2, 360);
				}
				else if (Main.rand.Next(3) == 0)
				{
					target.AddBuff(BuffID.Frostburn2, 240);
				}
				else
				{
					target.AddBuff(BuffID.Frostburn2, 120);
				}
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (FrostbiteMelee && (proj.DamageType.CountsAsClass<MeleeDamageClass>() && !proj.noEnchantments)) {
				if (Main.rand.Next(7) == 0)
				{
					target.AddBuff(BuffID.Frostburn2, 360);
				}
				else if (Main.rand.Next(3) == 0)
				{
					target.AddBuff(BuffID.Frostburn2, 240);
				}
				else
				{
					target.AddBuff(BuffID.Frostburn2, 120);
				}
			}
		}

		// MeleeEffects and EmitEnchantmentVisualsAt apply the visual effects of the weapon imbue to items and projectiles respectively.
		public override void MeleeEffects(Item item, Rectangle hitbox) {
			if (FrostbiteMelee && item.DamageType.CountsAsClass<MeleeDamageClass>() && !item.noMelee && !item.noUseGraphic) {
				if (Main.rand.NextBool(3)) {
					int dust = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.IceTorch, item.velocity.X * 0.2f + (float)(item.direction * 3), item.velocity.Y * 0.2f, 100, default, 2.5f);
					Main.dust[dust].noGravity = true;
					Main.dust[dust].velocity.X *= 2f;
					Main.dust[dust].velocity.Y *= 2f;
				}
			}
		}

		public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight) {
			if (FrostbiteMelee && (projectile.DamageType.CountsAsClass<MeleeDamageClass>() && !projectile.noEnchantments)) {
				if (Main.rand.NextBool(3)) {
					int dust = Dust.NewDust(new Vector2(boxPosition.X - 4f, boxPosition.Y - 4f), boxWidth + 8, boxHeight + 8, DustID.IceTorch, projectile.velocity.X * 0.2f, projectile.velocity.Y * 0.2f, 100, default(Color), 2f);
					if (Main.rand.Next(2) == 0)
					{
						Main.dust[dust].scale = 1.5f;
					}
					Main.dust[dust].noGravity = true;
					Main.dust[dust].velocity.X *= 2f;
					Main.dust[dust].velocity.Y *= 2f;
				}
			}
		}
	}
}