using ShatteredHorizons.Common.GlobalNPCs;
using ShatteredHorizons.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace ShatteredHorizons.Content.Buffs
{
	public class TurtleShellCounterBuff : ModBuff
	{
		public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false; // so it shows as a debuff
            Main.buffNoSave[Type] = true; // doesn't persist after reload
            Main.pvpBuff[Type] = true; // affects PVP
        }
	}

    public class TurtleShellCounterCooldown : ModBuff
	{
		public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true; // so it shows as a debuff
            Main.buffNoSave[Type] = true; // doesn't persist after reload
            Main.pvpBuff[Type] = true; // affects PVP
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
	}
}
