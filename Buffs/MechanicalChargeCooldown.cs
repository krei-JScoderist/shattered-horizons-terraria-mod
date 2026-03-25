using ShatteredHorizons.Common.Players;
using Terraria;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Buffs
{
	internal class MechanicalChargeCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.debuff[Type] = true;
		}
	}
}
