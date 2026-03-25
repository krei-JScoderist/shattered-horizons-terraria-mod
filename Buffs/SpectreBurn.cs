using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System.IO;
using ShatteredHorizons.Common.GlobalNPCs;
using ShatteredHorizons.Common.Players;
using ShatteredHorizons.Content.Items.Weapons.Magic.SpectreFociWeapon;

namespace ShatteredHorizons.Content.Buffs
{
    public class SpectreBurn : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = false;
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.lifeRegen -= 5;

            // Bright green acid tint (RGBA: 0.3, 1.0, 0.3)
            Lighting.AddLight(npc.Center, 0f, 0f, 0.3f);

            if (Main.rand.NextBool(3))
            {
                int dust1 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.WhiteTorch, 0, 0, 0, default, 1);
                Main.dust[dust1].noGravity = true;

                int dust2 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.WhiteTorch, 0, 0, 0, default, 1);
                Main.dust[dust2].noGravity = true;
            }

        }
    }

    public class SpectreBurnGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public int spawnCooldown = 0;
        public int shroudCooldown = 0;

        public override void AI(NPC npc)
        {
            if (spawnCooldown > 0)
            {
                spawnCooldown--;
            }

            if (shroudCooldown > 0)
            {
                shroudCooldown--;
            }
        }

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            // 1. Is the NPC affected by Spectre Burn?
            if (npc.HasBuff(ModContent.BuffType<SpectreBurn>()))
            {
                // 2. Was the projectile magic?
                if (projectile.DamageType == DamageClass.Magic 
                    // && projectile.type != ModContent.ProjectileType<SpectreFociWisp>() 
                    && projectile.type != ModContent.ProjectileType<SpectreShroud>() )
                {
                    if (spawnCooldown <= 0)
                    {
                        // 3. Spawn the wisp
                        SpawnSpectralWisp(npc, projectile);
                        spawnCooldown = 30;
                    }
                }
            }
        }

        private static void SpawnSpectralWisp(NPC npc, Projectile source)
        {
            Player player = Main.player[source.owner];

            // Example spawn position at the NPC center:
            Vector2 position = npc.Center;

            // Give it a random starting direction
            Vector2 velocity = new(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, -6f));

            // Spawn your custom wisp projectile
            int echo = Projectile.NewProjectile(
                source.GetSource_OnHit(npc),
                position,
                velocity,
                ModContent.ProjectileType<SpectreFociWisp>(),
                70,
                4f,
                player.whoAmI
            );

            ModProjectile mp = Main.projectile[echo].ModProjectile;
            if (mp is SpectreFociWisp echoProj)
            {
                echoProj.sourceNPC = npc.whoAmI;
            }
        }
    }
}
