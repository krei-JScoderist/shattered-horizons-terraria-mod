using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using ShatteredHorizons.Common.GlobalNPCs;
using ShatteredHorizons.Common.Players;

namespace ShatteredHorizons.Content.Buffs
{
    public class WebSnared : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            // Lighting.AddLight(npc.Center, 1.0f, 1.0f, 1.0f);

            // Slight color overlay (visual acid effect)
            if (Main.rand.NextBool(3))
            {
                int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Web, 0, 0, 0, default, 1);
                Main.dust[dust].noGravity = true;
            }

            npc.GetGlobalNPC<WebSnaredGlobalNPC>().snared = true;
        }
    }

    public class WebSnaredGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool snared;
        private Vector2 oldVelocity;

        public override void ResetEffects(NPC npc)
        {
            snared = false;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            // This method runs even if movement is zeroed.
            // Only movement logic is below in AI.
        }

        public override void AI(NPC npc)
        {
            if (!snared)
                return;

            // Bosses: ignore entirely
            if (npc.boss)
                return;

            // Store previous velocity for partial slow
            oldVelocity = npc.velocity;

            bool strong = npc.defense >= 30 || npc.lifeMax >= 1000;

            if (strong)
            {
                // Only 50% speed
                npc.velocity *= 0.5f;
            }
            else
            {
                // Fully immobilize small/weak enemies
                npc.velocity = Vector2.Zero;
            }
        }
    }
}
