using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Items.Accessories.MycelialQuiver
{
	public class MycelialQuiver : ModItem
	{
		public static readonly int RangedAttackSpeedBonus = 10;

		// the tooltip will now be built manually to explain the stacking mechanic
		public override LocalizedText Tooltip =>
			base.Tooltip.WithFormatArgs(RangedAttackSpeedBonus);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;

			Item.accessory = true;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(0, 10, 0, 0); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
				.AddIngredient(ModContent.ItemType<BasicQuiver.BasicQuiver>(), 1)
                .AddIngredient(ItemID.MagicQuiver, 1)
                .AddIngredient(ItemID.ShroomiteBar, 12)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<MycelialQuiverPlayer>().QuiverEquipped = true;
			if (player.HeldItem != null && player.HeldItem.useAmmo == AmmoID.Arrow) {
				player.GetAttackSpeed(DamageClass.Ranged) += RangedAttackSpeedBonus / 100f;
			}
		}
	}

	// player-side logic for tracking stacks and applying the bonus
	public class MycelialQuiverPlayer : ModPlayer {
		public bool QuiverEquipped;
		public int ArrowHitStacks;
		public int ArrowTimer; // frames remaining on the stack duration

		private const int MaxTimer = 600; // 10 seconds at 60fps

		public override void ResetEffects() {
			QuiverEquipped = false;
		}

		public override void PostUpdate() {
			// reset stacks when the accessory is unequipped or when not holding an arrow weapon
			if (!QuiverEquipped || Player.HeldItem == null || Player.HeldItem.useAmmo != AmmoID.Arrow) {
				ArrowHitStacks = 0;
				ArrowTimer = 0;
			}

			// decrement the timer each tick
			if (ArrowTimer > 0) {
				ArrowTimer--;
				if (ArrowTimer == 0) {
					ArrowHitStacks = 0; // expire stacks when timer runs out
				}
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!QuiverEquipped) {
				return;
			}

			// only count valid enemy hits (ignore dummies and friendly NPCs)
			if (proj.arrow && proj.owner == Player.whoAmI && Player.HeldItem != null &&
				Player.HeldItem.useAmmo == AmmoID.Arrow && target.active && !target.friendly &&
				target.type != NPCID.TargetDummy) {
				ArrowHitStacks++;
				if (ArrowHitStacks > 5) {
					ArrowHitStacks = 5; // cap at 5 stacks (15%)
				}
				ArrowTimer = MaxTimer; // refresh duration
			}
		}

		public override void ModifyWeaponDamage(Item item, ref StatModifier damage) {
			if (QuiverEquipped && item.useAmmo == AmmoID.Arrow) {
				float multiplier = 1f + ArrowHitStacks * 0.03f;
				damage *= multiplier;
			}
		}

		// Crit chance is a separate stat and has its own player hook that is
		// invoked once per attack.  If we add the bonus in ModifyWeaponDamage
		// we risk applying it multiple times per tick, which is what was making
		// the value blow up.  Using ModifyWeaponCrit keeps it stable.
		public override void ModifyWeaponCrit(Item item, ref float crit) {
			if (QuiverEquipped && item.useAmmo == AmmoID.Arrow) {
				crit += ArrowHitStacks * 3; // +3% crit per stack
			}
		}
	}
}