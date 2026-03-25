using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System;

namespace ShatteredHorizons.Content.Items.Accessories.BeekeepersTotem
{
	public class BeekeepersTotem : ModItem
	{
        public static readonly int BonusMinionKnockback = 10;
        public static readonly int SpawnBeeChance = 15;
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(BonusMinionKnockback, SpawnBeeChance);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;

			Item.accessory = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(0, 0, 50, 0); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BeeWax, 14)
                .AddTile(TileID.Anvils)
                .Register();
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetKnockback(DamageClass.Summon) += BonusMinionKnockback / 100f;
            player.GetModPlayer<BeekeepersTotemPlayer>().HasBeekeepersTotem = true;
            player.GetModPlayer<BeekeepersTotemPlayer>().spawnBeeChance = SpawnBeeChance;
		}
	}


    public class BeekeepersTotemPlayer : ModPlayer
    {
        public bool HasBeekeepersTotem;
        public int spawnBeeChance; // 30-tick cooldown

        public override void ResetEffects()
        {
            HasBeekeepersTotem = false;
            spawnBeeChance = 0;
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (proj.IsMinionOrSentryRelated && HasBeekeepersTotem && !proj.noEnchantments)
            {
                float angle = Main.rand.Next(360);
                Vector2 spread = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 5f;

                if (Main.rand.Next(spawnBeeChance) == 0)
                {
                    Projectile.NewProjectile(
                        proj.GetSource_OnHit(target),
                        target.Center,
                        spread,
                        ProjectileID.Bee,
                        10,  
                        0f,
                        Player.whoAmI
                    );
                }
            }
        }
    }
}