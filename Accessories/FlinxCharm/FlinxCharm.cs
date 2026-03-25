using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System;

namespace ShatteredHorizons.Content.Items.Accessories.FlinxCharm
{
	public class FlinxCharm : ModItem
	{
        public static readonly int SpawnFlinxChance = 10;

		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(SpawnFlinxChance);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;

			Item.accessory = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(0, 0, 10, 0); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FlinxFur, 5)
                .AddIngredient(ItemID.GoldBar, 12)
                .AddTile(TileID.Anvils)
                .Register();
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetModPlayer<FlinxCharmPlayer>().HasFlinxCharm = true;
            player.GetModPlayer<FlinxCharmPlayer>().spawnFlinxChance = SpawnFlinxChance;
		}
	}


    public class FlinxCharmPlayer : ModPlayer
    {
        public bool HasFlinxCharm;
        public int spawnFlinxChance; // 30-tick cooldown

        public override void ResetEffects()
        {
            HasFlinxCharm = false;
            spawnFlinxChance = 0;
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            // Only run for whips
            if (!proj.IsMinionOrSentryRelated)
                return;

            // Check accessory
            if (!HasFlinxCharm)
                return;

            if (proj.noEnchantments) 
                return;

            // Spawn spirit
            float angle = Main.rand.NextFloat(MathHelper.TwoPi);
            float radius = 60f;
            Vector2 spawnOffset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
            Vector2 spawnPos = target.Center + spawnOffset;

            float speed = 6f;
            Vector2 velocity = (target.Center - spawnPos).SafeNormalize(Vector2.Zero) * speed;

            if (Main.rand.Next(spawnFlinxChance) == 1)
            {
                Projectile.NewProjectile(
                    proj.GetSource_OnHit(target),
                    spawnPos,
                    velocity,
                    ModContent.ProjectileType<FlinxSpirit>(),
                    5,  
                    0f,
                    Player.whoAmI
                );
            }
        }
    }
}