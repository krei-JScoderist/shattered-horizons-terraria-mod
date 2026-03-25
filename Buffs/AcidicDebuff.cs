using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using ShatteredHorizons.Common.GlobalNPCs;
using ShatteredHorizons.Common.Players;

namespace ShatteredHorizons.Content.Buffs
{
    public class AcidicDebuff : ModBuff
    {
        public const int DefenseReductionPercent = 5;
		public static float DefenseMultiplier = 1 - DefenseReductionPercent / 100f;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = false;
            Main.buffNoTimeDisplay[Type] = false;

            // Our BuffImmuneGlobalNPC class changes some buff immunity logic. NPCs immune to Ichor will automatically be immune to this buff.
			BuffImmuneGlobalNPC.SetDefenseDebuffStaticDefaults(Type);
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.lifeRegen -= 12;

            // Bright green acid tint (RGBA: 0.3, 1.0, 0.3)
            Lighting.AddLight(npc.Center, 0.3f, 1.0f, 0.3f);

            // Slight color overlay (visual acid effect)
            if (Main.rand.NextBool(3))
            {
                int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.ToxicBubble, 0, 0, 0, default, 1);
                Main.dust[dust].noGravity = true;
            }

            npc.GetGlobalNPC<DamageModificationGlobalNPC>().acidicDefenseDebuff = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.lifeRegen -= 8;

            // Acidic green light on player
            Lighting.AddLight(player.Center, 0.3f, 1.0f, 0.3f);

            // Optional dust for visual dripping effect
            if (Main.rand.NextBool(5))
            {
                int dust = Dust.NewDust(player.position, player.width, player.height, DustID.ToxicBubble, 0, 0, 0, default, 1);
                Main.dust[dust].noGravity = true;
            }

            //player.GetModPlayer<ExampleDamageModificationPlayer>().exampleDefenseDebuff = true;
			player.statDefense *= DefenseMultiplier;
        }
    }
}
