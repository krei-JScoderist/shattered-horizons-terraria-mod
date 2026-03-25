using ShatteredHorizons.Common.GlobalNPCs;
using ShatteredHorizons.Common.Players;
using Terraria;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Buffs
{
	public class TurtleShellShockDebuff : ModBuff
	{
		public const int DefenseReductionPercent = 20;
		public static float DefenseMultiplier = 1 - DefenseReductionPercent / 100f;

		public override void SetStaticDefaults() {
			Main.pvpBuff[Type] = true; // This buff can be applied by other players in Pvp, so we need this to be true.

			// Our BuffImmuneGlobalNPC class changes some buff immunity logic. NPCs immune to Ichor will automatically be immune to this buff.
			BuffImmuneGlobalNPC.SetDefenseDebuffStaticDefaults(Type);
		}

		public override void Update(NPC npc, ref int buffIndex) {
			npc.GetGlobalNPC<DamageModificationGlobalNPC>().turtleDefenseDebuff = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.GetModPlayer<DamageModificationPlayer>().turtleDefenseDebuff = true;
			player.statDefense *= DefenseMultiplier;
		}
	}
}
