using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Buffs
{
    //------------------------------------------------ CactusThornwhip Debuff

	public class CactusThornwhipDebuff : ModBuff
	{
        public override string Texture => "Terraria/Images/Buff_307";
		public static readonly int TagDamage = 4;

		public override void SetStaticDefaults()
		{
			// This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
			// Other mods may check it for different purposes.
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class CactusThornwhipDebuffNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			// Only player attacks should benefit from this buff, hence the NPC and trap checks.
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
				return;

			// SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
			var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<CactusThornwhipDebuff>())
			{
				// Apply a flat bonus to every hit
				modifiers.FlatBonusDamage += CactusThornwhipDebuff.TagDamage * projTagMultiplier;
			}
		}
	}


    //------------------------------------------------ Arachnolash DEBUFF

	public class ArachnolashDebuff : ModBuff
	{
        public override string Texture => "Terraria/Images/Buff_307";
		public static readonly int TagDamage = 8;

		public override void SetStaticDefaults()
		{
			// This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
			// Other mods may check it for different purposes.
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class ArachnolashDebuffNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			// Only player attacks should benefit from this buff, hence the NPC and trap checks.
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
				return;


			// SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
			var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<ArachnolashDebuff>())
			{
				// Apply a flat bonus to every hit
				modifiers.FlatBonusDamage += ArachnolashDebuff.TagDamage * projTagMultiplier;
			}
		}
	}


    //------------------------------------------------ MoltenLash Debuff

    public class MoltenLashDebuff : ModBuff
	{
        public override string Texture => "Terraria/Images/Buff_307";
		public static readonly int TagDamage = 6;

		public override void SetStaticDefaults()
		{
			// This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
			// Other mods may check it for different purposes.
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class MoltenLashDebuffNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			// Only player attacks should benefit from this buff, hence the NPC and trap checks.
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
				return;


			// SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
			var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<MoltenLashDebuff>())
			{
				// Apply a flat bonus to every hit
				modifiers.FlatBonusDamage += MoltenLashDebuff.TagDamage * projTagMultiplier;
			}
		}
	}


    //------------------------------------------------ UmbralWhip Debuff

    public class UmbralWhipNPCDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_307";
        public static readonly int TagDamage = 6;

        public override void SetStaticDefaults()
        {
            // This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
            // Other mods may check it for different purposes.
            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }

    public class UmbralWhipNPCDebuffNPC : GlobalNPC
    {
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            // Only player attacks should benefit from this buff, hence the NPC and trap checks.
            if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
                return;

            // SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
            var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
            if (npc.HasBuff<UmbralWhipNPCDebuff>())
            {
                // Apply a flat bonus to every hit
                modifiers.FlatBonusDamage += UmbralWhipNPCDebuff.TagDamage * projTagMultiplier;
                // === Manual crit roll ===
                float manualCritChance = 4f; // <-- set this to 4 for 4% chance, or 10 for 10% chance, etc.

                if (Main.rand.NextFloat(100f) < manualCritChance)
                {
                    modifiers.SetCrit(); // force crit
                }
                else
                {
                    modifiers.DisableCrit(); // no crit this time
                }
            }
        }
    }


    public class VeinbinderWhipNPCDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_307";
        public static readonly int TagDamage = 6;

        public override void SetStaticDefaults()
        {
            // This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
            // Other mods may check it for different purposes.
            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }

    public class VeinbinderWhipNPCDebuffNPC : GlobalNPC
    {
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            // Only player attacks should benefit from this buff, hence the NPC and trap checks.
            if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
                return;


            // SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
            var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
            if (npc.HasBuff<VeinbinderWhipNPCDebuff>())
            {
                // Apply a flat bonus to every hit
                modifiers.FlatBonusDamage += VeinbinderWhipNPCDebuff.TagDamage * projTagMultiplier;
                // === Manual crit roll ===
                float manualCritChance = 4f; // <-- set this to 4 for 4% chance, or 10 for 10% chance, etc.

                if (Main.rand.NextFloat(100f) < manualCritChance)
                {
                    modifiers.SetCrit(); // force crit
                }
                else
                {
                    modifiers.DisableCrit(); // no crit this time
                }
            }
        }
    }


    public class TrueUmbralWhipNPCDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_307";
        public static readonly int TagDamage = 10;

        public override void SetStaticDefaults()
        {
            // This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
            // Other mods may check it for different purposes.
            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }

    public class TrueUmbralWhipNPCDebuffNPC : GlobalNPC
    {
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            // Only player attacks should benefit from this buff, hence the NPC and trap checks.
            if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
                return;


            // SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
            var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
            if (npc.HasBuff<TrueUmbralWhipNPCDebuff>())
            {
                // Apply a flat bonus to every hit
                modifiers.FlatBonusDamage += TrueUmbralWhipNPCDebuff.TagDamage * projTagMultiplier;
                // === Manual crit roll ===
                float manualCritChance = 8f; // <-- set this to 4 for 4% chance, or 10 for 10% chance, etc.

                if (Main.rand.NextFloat(100f) < manualCritChance)
                {
                    modifiers.SetCrit(); // force crit
                }
                else
                {
                    modifiers.DisableCrit(); // no crit this time
                }
            }
        }
    }

    public class TrueDurendalDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_307";
		public static readonly int TagDamage = 10;

		public override void SetStaticDefaults()
		{
			// This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
			// Other mods may check it for different purposes.
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class TrueDurendalDebuffNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			// Only player attacks should benefit from this buff, hence the NPC and trap checks.
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
				return;


			// SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
			var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<TrueDurendalDebuff>())
			{
				// Apply a flat bonus to every hit
				modifiers.FlatBonusDamage += TrueDurendalDebuff.TagDamage * projTagMultiplier;
			}
		}
	}


    public class TerraWhipNPCDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_307";
        public static readonly int TagDamage = 10;

        public override void SetStaticDefaults()
        {
            // This allows the debuff to be inflicted on NPCs that would otherwise be immune to all debuffs.
            // Other mods may check it for different purposes.
            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }

	public class TerraWhipNPCDebuffNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			// Only player attacks should benefit from this buff, hence the NPC and trap checks.
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
				return;


			// SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
			var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<TerraWhipNPCDebuff>())
            {
                // Apply a flat bonus to every hit
                modifiers.FlatBonusDamage += TerraWhipNPCDebuff.TagDamage * projTagMultiplier;
                // === Manual crit roll ===
                float manualCritChance = 12f; // <-- set this to 4 for 4% chance, or 10 for 10% chance, etc.

                if (Main.rand.NextFloat(100f) < manualCritChance)
                {
                    modifiers.SetCrit(); // force crit
                }
                else
                {
                    modifiers.DisableCrit(); // no crit this time
                }
            }
		}
	}
}
