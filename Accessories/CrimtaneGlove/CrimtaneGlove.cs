using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Items.Accessories.CrimtaneGlove
{
	public class CrimtaneGlove : ModItem
	{
		public static readonly int FlatDamageBonus = 5;
		public static readonly int MeleeAttackSpeedBonus = 10;

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(FlatDamageBonus, MeleeAttackSpeedBonus);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;
			
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(0, 0, 10, 0);

			Item.accessory = true;
			Item.defense = 2;
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Leather, 5)
                .AddIngredient(ItemID.CrimtaneBar, 10)
				.AddIngredient(ItemID.TissueSample, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) 
		{
			return incomingItem.type != ModContent.ItemType<DemoniteGlove.DemoniteGlove>();
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetDamage(DamageClass.Melee).Flat += FlatDamageBonus;
			player.GetAttackSpeed(DamageClass.Melee) += MeleeAttackSpeedBonus / 100f;
		}
	}
}