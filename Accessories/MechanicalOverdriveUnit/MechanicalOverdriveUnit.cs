using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Enums;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.DataStructures;
using Terraria.Localization;
using ShatteredHorizons.Content.Buffs;

namespace ShatteredHorizons.Content.Items.Accessories.MechanicalOverdriveUnit
{
	public class MechanicalOverdriveUnit : ModItem
	{
		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;

			Item.accessory = true;
			Item.rare = ItemRarityID.Expert;
			Item.expert = true;
			Item.value = Item.sellPrice(0, 10, 0, 0); 
		}
        
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MechanicalBatteryPiece, 1)
				.AddIngredient(ItemID.MechanicalWagonPiece, 1)
				.AddIngredient(ItemID.MechanicalWheelPiece, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<MechanicalOverdriveUnitPlayer>().HasMechanicalOverdriveUnit = true;
		}
	}

	public class MechanicalOverdriveUnitPlayer : ModPlayer {
		public bool HasMechanicalOverdriveUnit;
		public float meleeCharge;
		public float rangerCharge;
		public float magicCharge;
		public float summonerCharge;
		public const float chargeMax = 500f;
		// cooldowns (in ticks) preventing charge gain for a short period after an overdrive triggers
		public int meleeCooldown;
		public int rangerCooldown;
		public int magicCooldown;
		public int summonerCooldown;
		public const int chargeCooldownTicks = 600; // 10 seconds at 60 ticks per second
		private DamageClass lastHeldDamageClass = null;

		public override void ResetEffects()
        {
            HasMechanicalOverdriveUnit = false;
        }

		public override void PostUpdate()
		{
			if (!HasMechanicalOverdriveUnit)
				return;

			// Determine current weapon class
			DamageClass currentDamageClass = null;
			if (!Player.HeldItem.IsAir)
			{
				if (Player.HeldItem.DamageType == DamageClass.Melee)
					currentDamageClass = DamageClass.Melee;
				else if (Player.HeldItem.DamageType == DamageClass.Ranged)
					currentDamageClass = DamageClass.Ranged;
				else if (Player.HeldItem.DamageType == DamageClass.Magic)
					currentDamageClass = DamageClass.Magic;
				else if (Player.HeldItem.DamageType == DamageClass.Summon)
					currentDamageClass = DamageClass.Summon;
				else if (Player.HeldItem.DamageType == DamageClass.SummonMeleeSpeed)
					currentDamageClass = DamageClass.SummonMeleeSpeed;
			}

			// Reset charge if switching away from a weapon class
			if (lastHeldDamageClass != null && lastHeldDamageClass != currentDamageClass)
			{
				ResetCharge(lastHeldDamageClass);
			}
			// make sure whips also clear the summon counter
			lastHeldDamageClass = currentDamageClass;
			// decrement cooldowns each tick
			if (meleeCooldown > 0) meleeCooldown--;
			if (rangerCooldown > 0) rangerCooldown--;
			if (magicCooldown > 0) magicCooldown--;
			if (summonerCooldown > 0) summonerCooldown--;
		}

		public override void UpdateDead()
        {
            meleeCharge = 0f;
            rangerCharge = 0f;
            magicCharge = 0f;
            summonerCharge = 0f;
			meleeCooldown = 0;
			rangerCooldown = 0;
			magicCooldown = 0;
			summonerCooldown = 0;
        }

		private void AddDamageCharge(int damage, DamageClass damageClass)
		{
			if (!HasMechanicalOverdriveUnit)
				return;
			// respect cooldown: don't add charge for classes currently cooling down
			if (damageClass == DamageClass.Melee && meleeCooldown > 0) return;
			if (damageClass == DamageClass.Ranged && rangerCooldown > 0) return;
			if (damageClass == DamageClass.Magic && magicCooldown > 0) return;
			if ((damageClass == DamageClass.Summon || damageClass == DamageClass.SummonMeleeSpeed) && summonerCooldown > 0) return;

			float chargeToAdd = damage * 0.5f;
			float prevCharge;
			float currentCharge = 0f;

			// Determine which charge to update
			if (damageClass == DamageClass.Melee)
			{
				prevCharge = meleeCharge;
				meleeCharge += chargeToAdd;
				if (meleeCharge > chargeMax) meleeCharge = chargeMax;
				currentCharge = meleeCharge;
			}
			else if (damageClass == DamageClass.Ranged)
			{
				prevCharge = rangerCharge;
				rangerCharge += chargeToAdd;
				if (rangerCharge > chargeMax) rangerCharge = chargeMax;
				currentCharge = rangerCharge;
			}
			else if (damageClass == DamageClass.Magic)
			{
				prevCharge = magicCharge;
				magicCharge += chargeToAdd;
				if (magicCharge > chargeMax) magicCharge = chargeMax;
				currentCharge = magicCharge;
			}
			else if (damageClass == DamageClass.Summon || damageClass == DamageClass.SummonMeleeSpeed)
			{
				// whips and other summon-melee weapons use the SummonMeleeSpeed class even though they
				// scale with summon damage.  Treat them the same as pure summon damage for charging.
				prevCharge = summonerCharge;
				summonerCharge += chargeToAdd;
				if (summonerCharge > chargeMax) summonerCharge = chargeMax;
				currentCharge = summonerCharge;
			}
			else
			{
				return;
			}

			// Check if charge has reached the threshold
			if (prevCharge < chargeMax && currentCharge >= chargeMax)
			{
				if (damageClass == DamageClass.Melee)
				{
					MeleeOverdrive();
					meleeCooldown = chargeCooldownTicks;
				}
				else if (damageClass == DamageClass.Ranged)
				{
					RangerOverdrive();
					rangerCooldown = chargeCooldownTicks;
				}
				else if (damageClass == DamageClass.Magic)
				{
					MagicOverdrive();
					magicCooldown = chargeCooldownTicks;
				}
				else if (damageClass == DamageClass.Summon || damageClass == DamageClass.SummonMeleeSpeed)
				{
					SummonerOverdrive();
					summonerCooldown = chargeCooldownTicks;
				}
				ResetCharge(damageClass);
				Player.AddBuff(ModContent.BuffType<MechanicalChargeCooldown>(), 600);
			}
		}

		private void MeleeOverdrive()
		{
			CombatText.NewText(Player.Hitbox, Color.Cyan, "Melee Overdrive!");
			SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);

			Vector2 direction = Main.MouseWorld - Player.Center;
			if (direction != Vector2.Zero)
				direction.Normalize();
			float speed = 16f;
			float baseAngle = direction.ToRotation();
			float coneAngle = MathHelper.ToRadians(30f); // 30 degree cone

			// Spawn 3 projectiles spread across a 30 degree cone
			for (int i = 0; i < 3; i++)
			{
				// Distribute across the cone: -15, 0, +15 degrees
				float offsetAngle = coneAngle * (i - 1) / 1.5f;
				float finalAngle = baseAngle + offsetAngle;
				Vector2 vel = finalAngle.ToRotationVector2() * speed;

				Projectile.NewProjectile(
					Player.GetSource_FromThis(), 
					Player.Center, 
					vel, 
					ModContent.ProjectileType<OverdriveSawblade>(), 
					50,
					0f, 
					Player.whoAmI);
			}
		}

		private void RangerOverdrive()
		{
			CombatText.NewText(Player.Hitbox, Color.Cyan, "Ranger Overdrive!");
			SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);

			Vector2 direction = Main.MouseWorld - Player.Center;
			if (direction != Vector2.Zero)
				direction.Normalize();
			float speed = 12f;
			Vector2 vel = direction * speed;

			Projectile.NewProjectile(
				Player.GetSource_FromThis(), 
				Player.Center, 
				vel, 
				ModContent.ProjectileType<OverdriveMissile>(), 
				50,
				0f, 
				Player.whoAmI);
		}

		private void MagicOverdrive()
		{
			CombatText.NewText(Player.Hitbox, Color.Cyan, "Magic Overdrive!");
			SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);

			// remove any existing drones owned by this player before spawning a new one
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile p = Main.projectile[i];
				if (p.active && p.owner == Player.whoAmI && p.type == ModContent.ProjectileType<OverdrivePlasma>())
				{
					p.Kill();
				}
			}

			Projectile.NewProjectile(
				Player.GetSource_FromThis(), 
				Player.Center, 
				Vector2.Zero,
				ModContent.ProjectileType<OverdrivePlasma>(), 
				50,
				0f, 
				Player.whoAmI);
		}

		private void SummonerOverdrive()
		{
			CombatText.NewText(Player.Hitbox, Color.Cyan, "Summoner Overdrive!");
			SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);

			// remove any existing drones owned by this player before spawning a new one
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile p = Main.projectile[i];
				if (p.active && p.owner == Player.whoAmI && p.type == ModContent.ProjectileType<OverdriveDrone>())
				{
					p.Kill();
				}
			}

			Projectile.NewProjectile(
				Player.GetSource_FromThis(), 
				Player.Center, 
				Vector2.Zero,
				ModContent.ProjectileType<OverdriveDrone>(), 
				50,
				0f, 
				Player.whoAmI);
		}

		private void ResetCharge(DamageClass damageClass)
		{
			if (damageClass == DamageClass.Melee) meleeCharge = 0f;
			else if (damageClass == DamageClass.Ranged) rangerCharge = 0f;
			else if (damageClass == DamageClass.Magic) magicCharge = 0f;
			// treat the whip-specific summon melee speed class like pure summon for resetting too
			else if (damageClass == DamageClass.Summon || damageClass == DamageClass.SummonMeleeSpeed) summonerCharge = 0f;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (!HasMechanicalOverdriveUnit)
				return;

			if (item.DamageType == DamageClass.Melee)
				AddDamageCharge(damageDone, DamageClass.Melee);
			else if (item.DamageType == DamageClass.Ranged)
				AddDamageCharge(damageDone, DamageClass.Ranged);
			else if (item.DamageType == DamageClass.Magic)
				AddDamageCharge(damageDone, DamageClass.Magic);
			else if (item.DamageType == DamageClass.Summon || item.DamageType == DamageClass.SummonMeleeSpeed)
				AddDamageCharge(damageDone, item.DamageType == DamageClass.SummonMeleeSpeed ? DamageClass.SummonMeleeSpeed : DamageClass.Summon);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (!HasMechanicalOverdriveUnit)
				return;

			if (proj.owner != Player.whoAmI || proj.npcProj || proj.trap)
				return;
			// don't count our own overdrive effects toward charge
			int type = proj.type;
			if (type == ModContent.ProjectileType<OverdriveSawblade>()
			|| type == ModContent.ProjectileType<OverdrivePlasma>()
			 || type == ModContent.ProjectileType<OverdriveDroneShot>()
			 || type == ModContent.ProjectileType<OverdriveMissile>())
			{
				return;
			}

			if (proj.DamageType == DamageClass.Melee)
				AddDamageCharge(damageDone, DamageClass.Melee);
			else if (proj.DamageType == DamageClass.Ranged)
				AddDamageCharge(damageDone, DamageClass.Ranged);
			else if (proj.DamageType == DamageClass.Magic)
				AddDamageCharge(damageDone, DamageClass.Magic);
			else if (proj.DamageType == DamageClass.Summon || proj.DamageType == DamageClass.SummonMeleeSpeed)
				AddDamageCharge(damageDone, proj.DamageType == DamageClass.SummonMeleeSpeed ? DamageClass.SummonMeleeSpeed : DamageClass.Summon);
		}
	}

	// public class MechanicalOverdriveUnitGlobalProjectile : GlobalProjectile
    // {
    //     public override bool InstancePerEntity => true;

    //     public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    //     {
    //         // Only count melee damage
    //         if (projectile.DamageType == DamageClass.Melee)
    //         {
    //             MechanicalOverdriveUnitPlayer mp = Main.player[projectile.owner].GetModPlayer<MechanicalOverdriveUnitPlayer>();
    //             mp.AddMeleeDamageCharge(damageDone);
    //         }
    //     }
    // }
}