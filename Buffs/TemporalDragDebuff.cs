using Terraria;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Buffs
{
    public class TemporalDragDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true; // Mark as a debuff
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            // Do not apply to bosses
            if (npc.boss)
                return;
                
            // Slows enemy movement by 40%
            npc.velocity *= 0.6f;

            // Optional: Slight tint for visual feedback
            npc.color = new Microsoft.Xna.Framework.Color(180, 180, 255);
        }
    }
}
