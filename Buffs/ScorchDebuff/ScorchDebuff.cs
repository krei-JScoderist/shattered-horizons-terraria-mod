using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Buffs.ScorchDebuff
{
    public class ScorchDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = false;
            Main.debuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex) {
			npc.GetGlobalNPC<ScorchGlobalNPC>().scorchDebuff = true;
		}
    }


    public class ScorchGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public int scorchCharge = 0;
        public const int scorchThreshold = 100;

        private int scorchDecayTimer = 0;
        private const int decayDelay = 120;        // 1 sec before decay starts
        private const int decayRate = 1;          // charge lost per decay tick
        public bool scorchDebuff;
        public override void ResetEffects(NPC npc) {
			scorchDebuff = false;
		}

        public override void AI(NPC npc)
        {
            // If NPC has the debuff, handle decay
            if (npc.HasBuff(ModContent.BuffType<ScorchDebuff>()))
            {
                scorchDecayTimer++;

                // Start decaying after delay
                if (scorchDecayTimer >= decayDelay)
                {
                    scorchCharge -= decayRate;
                    if (scorchCharge < 0)
                        scorchCharge = 0;

                    // Remove the debuff fully if no more charge
                    if (scorchCharge == 0)
                    {
                        npc.DelBuff(npc.FindBuffIndex(ModContent.BuffType<ScorchDebuff>()));
                    }
                }
            }
            else
            {
                // If debuff removed, reset charge
                scorchCharge = 0;
            }
        }

        public void AddScorch(NPC npc, int amount, Player player)
        {
            // Reset decay timer
            scorchDecayTimer = 0;

            // Apply Scorch debuff for 3 seconds (refreshed)
            npc.AddBuff(ModContent.BuffType<ScorchDebuff>(), 180);

            scorchCharge += amount;

            if (scorchCharge >= scorchThreshold)
            {
                TriggerIgnition(npc, player);
            }
        }

        private void TriggerIgnition(NPC npc, Player player)
        {
            // Spawn ignition explosion
            Projectile.NewProjectile(
                player.GetSource_OnHit(npc),
                npc.Center,
                Vector2.Zero,
                ModContent.ProjectileType<IgnitionExplosionProj>(),
                60,    // fixed explosion damage
                3f,
                player.whoAmI
            );

            // Reset Scorch
            scorchCharge = 0;
            scorchDecayTimer = 0;

            // Remove the debuff
            npc.DelBuff(npc.FindBuffIndex(ModContent.BuffType<ScorchDebuff>()));
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage) {
            if (scorchDebuff) {
                // Always clamp between 5–50 dmg/sec
                float t = MathHelper.Clamp(scorchCharge / 100f, 0f, 1f);
                int dotDamage = (int)MathHelper.Lerp(5f, 50f, t);

                // Convert to life regen effects:
                // 1 lifeRegen = 0.5 hp per second, so * 2
                int lifeRegenLoss = dotDamage * 2;

                npc.lifeRegen -= lifeRegenLoss;
                if (damage < lifeRegenLoss ) {
                    damage = lifeRegenLoss;
                }
            }
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            // Only draw when the debuff is active
            if (!npc.HasBuff(ModContent.BuffType<ScorchDebuff>()))
                return;

            // Convert charge → stack text OR simply show charge
            string text = $"x{scorchCharge}";

            Vector2 position = npc.Top - screenPos + new Vector2(0, -16);
            Vector2 origin = Terraria.GameContent.FontAssets.MouseText.Value.MeasureString(text) / 2f;

            spriteBatch.DrawString(
                Terraria.GameContent.FontAssets.MouseText.Value,
                text,
                position,
                Color.OrangeRed,
                0f,
                origin,
                0.8f,
                SpriteEffects.None,
                0f
            );
        }
    }


    public class IgnitionExplosionProj : ModProjectile
    {
        public override void SetStaticDefaults()
		{
			Main.projFrames[Projectile.type] = 5;
		}
        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 52;
            Projectile.scale = 3f;

            Projectile.timeLeft = 25;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            
            // Frame rectangle: select the correct frame from the vertical spritesheet
            Rectangle frameRect = new(0, Projectile.frame * 52, 52, 52);

            Vector2 drawOrigin = new(52 / 2, 52 / 2);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            
            // Draw the sprite at 3x scale
            Main.spriteBatch.Draw(
                texture,
                drawPos,
                frameRect,
                lightColor,
                Projectile.rotation,
                drawOrigin,
                Projectile.scale,   // this is where the sprite visually scales
                SpriteEffects.None,
                0f
            );

            return false; // Return false so vanilla draw is skipped
        }

        public override void AI()
        {
            // Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.SolarFlare, Projectile.velocity * 0f, 100, default, 1);
			// dust.noGravity = true;
			// dust.scale = 2f;

			// Loop through the animation frames
			if (++Projectile.frameCounter >= 5)
			{
				Projectile.frameCounter = 0;
				Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
			}
            
            // Optional visuals
            if (Projectile.timeLeft == 2)
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.GetGlobalNPC<ScorchGlobalNPC>()
                .AddScorch(target, 10, Main.player[Projectile.owner]);  // adds charge
        }
    }

}