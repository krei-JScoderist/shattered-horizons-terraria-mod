using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Items.Accessories.MarksmanSlingstrap
{
	public class MarksmanSlingstrap : ModItem
	{
// multiplier applied when conditions are met; 2f = +100% (double damage)
	public static readonly float GunDamageMultiplier = 2f;
	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs((int)((GunDamageMultiplier - 1f) * 100));

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;

			Item.accessory = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(0, 0, 10, 0); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
            // the actual damage boost is handled in the player class; here we just
            // flip a flag so the ModPlayer can run its timers and hooks.
            player.GetModPlayer<MarksmanSlingstrapPlayer>().SlingstrapEquipped = true;
		}

		private static bool IsAimingGun(Item item) {
			if (item == null || item.IsAir)
				return false;

			// only count ranged weapons that consume bullets:
			// most “guns” fall into this category.
			return item.useAmmo == AmmoID.Bullet;
		}
	}
}