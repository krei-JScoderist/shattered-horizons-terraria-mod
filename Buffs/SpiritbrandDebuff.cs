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
    public class SpiritbrandDebuff : ModBuff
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
            // npc.GetGlobalNPC<SpiritbrandGlobalNPC>().spiritbrand = true;

            // Bright green acid tint (RGBA: 0.3, 1.0, 0.3)
            Lighting.AddLight(npc.Center, 0f, 0f, 0.3f);

            if (Main.rand.NextBool(3))
            {
                int dust1 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.SpectreStaff, 0, 0, 0, default, 1);
                Main.dust[dust1].noGravity = true;

                int dust2 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.SpectreStaff, 0, 0, 0, default, 1);
                Main.dust[dust2].noGravity = true;
                
                int dust3 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.SpectreStaff, 0, 0, 0, default, 1);
                Main.dust[dust3].noGravity = true;

                int dust4 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.SpectreStaff, 0, 0, 0, default, 1);
                Main.dust[dust4].noGravity = true;
            }

        }
    }

    public class SpiritbrandGlobalNPC : GlobalNPC
    {
        // public bool spiritbrand;

        // public override void ResetEffects(NPC npc)
        // {
        //     spiritbrand = false;
        // }

        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) 
        {
			// Only player attacks should benefit from this buff, hence the NPC and trap checks.
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
				return;


			// SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
			if (npc.HasBuff<SpiritbrandDebuff>()) {
				// Apply a flat bonus to every hit
				modifiers.FlatBonusDamage += 5;
			}
        }
    }
}
