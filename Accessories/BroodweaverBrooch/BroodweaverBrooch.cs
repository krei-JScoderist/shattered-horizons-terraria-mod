using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System;

namespace ShatteredHorizons.Content.Items.Accessories.BroodweaverBrooch
{
	public class BroodweaverBrooch : ModItem
	{
        public static readonly int MaxMinionIncrease = 1;
        public static readonly int SpawnSpiderlingChance = 15;
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MaxMinionIncrease, SpawnSpiderlingChance);

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;

			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(0, 1, 0, 0); // Equivalent to Item.buyPrice(0, 1, 0, 0);
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpiderFang, 12)
                .AddIngredient(ItemID.SoulofNight, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
            player.maxMinions += MaxMinionIncrease; // Increase how many minions the player can have by one
            player.GetModPlayer<BroodweaverBroochPlayer>().HasBroodweaverBrooch = true;
            player.GetModPlayer<BroodweaverBroochPlayer>().spawnSpiderlingChance = SpawnSpiderlingChance;
		}
	}


    public class BroodweaverBroochPlayer : ModPlayer
    {
        public bool HasBroodweaverBrooch;
        public int spawnSpiderlingChance;

        public override void ResetEffects()
        {
            HasBroodweaverBrooch = false;
            spawnSpiderlingChance = 0;
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!proj.IsMinionOrSentryRelated && proj.noEnchantments)
                return;

            if (!HasBroodweaverBrooch)
                return;

            // Spawn spirit
            float angle = Main.rand.NextFloat(MathHelper.TwoPi);
            float radius = 60f;
            Vector2 spawnOffset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
            Vector2 spawnPos = target.Center + spawnOffset;

            float speed = 6f;
            Vector2 velocity = (target.Center - spawnPos).SafeNormalize(Vector2.Zero) * speed;

            // Player player = Main.player[Projectile.owner];
            if (Main.rand.Next(spawnSpiderlingChance) == 0)
            {
                Projectile.NewProjectile(
                    proj.GetSource_OnHit(target),
                    Player.Center,
                    velocity,
                    ProjectileID.BabySpider,
                    30,  
                    0f,
                    Player.whoAmI
                );
            }
        }
    }
}