using Terraria;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.ID;
using Microsoft.Xna.Framework;
using ShatteredHorizons.Content.Buffs;
using ShatteredHorizons.Content.Projectiles;

namespace ShatteredHorizons.Content.Items.Accessories.LunaticCultistExpertAccessory
{
    public class LunaticCultistExpertAccessory : ModItem
    {
        public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}
        
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;

            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.GetModPlayer<SigilPlayer>().sigilEquipped = true;
        }
    }


    // Player

    public class SigilPlayer : ModPlayer
    {
        public bool sigilEquipped;

        public override void ResetEffects()
        {
            sigilEquipped = false;
        }

        // ---- Wisp Spawn on Hit (melee) ----
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            TrySpawnWisp(target);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            TrySpawnWisp(target);
        }

        // ---- Helper: spawn the Lunar Wisp ----
        private void TrySpawnWisp(NPC target)
        {
            if (!sigilEquipped)
                return;

            if (Main.rand.NextFloat() < 0.15f) // 15% proc chance
            {
                int damage = 50;

                int p = Projectile.NewProjectile(
                    Player.GetSource_Accessory(Player.HeldItem),
                    Player.Center,
                    Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * 6f, // random burst
                    ModContent.ProjectileType<LunarWisp>(),
                    damage,
                    0f,
                    Player.whoAmI
                );

                // store target NPC index in ai[1]
                Main.projectile[p].ai[1] = target.whoAmI;
            }
        }
    }
}
