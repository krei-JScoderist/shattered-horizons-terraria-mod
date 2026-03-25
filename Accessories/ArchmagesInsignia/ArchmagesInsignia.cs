using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Content.Buffs;
using System;
using System.Linq;
using ShatteredHorizons.Content.Items.Accessories.SpectreAccessory;

namespace ShatteredHorizons.Content.Items.Accessories.ArchmagesInsignia
{
	public class ArchmagesInsignia : ModItem
	{
		public static readonly int MagicAdditiveDamageBonus = 10;
		public static readonly int ManaCost = 9;
		public static readonly int ManaBonus = 80;

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MagicAdditiveDamageBonus, ManaCost, ManaBonus);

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
                .AddIngredient(ModContent.ItemType<ManaweaversSeal.ManaweaversSeal>(), 1)
				.AddIngredient(ModContent.ItemType<SpectreAccessory.SpectreAccessory>(), 1)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) 
		{
			int[] blockedItems =
            [
                ItemID.ManaFlower,
                ItemID.CelestialMagnet,
                ItemID.MagicCuffs,
                ItemID.MagnetFlower,
                ItemID.CelestialCuffs,
                ItemID.CelestialEmblem,
				ModContent.ItemType<ManaweaversSeal.ManaweaversSeal>(),
				ModContent.ItemType<SpectreAccessory.SpectreAccessory>()
			];
			
			return !blockedItems.Contains(incomingItem.type);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetDamage(DamageClass.Magic) += MagicAdditiveDamageBonus / 100f;
			player.manaCost -= ManaCost / 100f;
			player.statManaMax2 += ManaBonus;

            player.manaFlower = true;
			player.manaMagnet = true;
			player.magicCuffs = true;

			player.GetModPlayer<SpectreAccessoryPlayer>().HasSpectreAccessory = true;
		}
	}
}