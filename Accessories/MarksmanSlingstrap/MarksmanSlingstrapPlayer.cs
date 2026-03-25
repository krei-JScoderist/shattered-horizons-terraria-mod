using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ModLoader;

namespace ShatteredHorizons.Content.Items.Accessories.MarksmanSlingstrap
{
    // player-side logic for tracking still time and applying the bonus
    public class MarksmanSlingstrapPlayer : ModPlayer {
        public bool SlingstrapEquipped;
        public int StillTimer; // frames the player has been essentially motionless
        private int lastItemTime; // track previous frame's ItemTime for shot detection
        private int lastItemAnimation; // track previous frame's itemAnimation to detect use start
        private bool readyNotified; // true when we've already displayed the "Ready" popup for the current charge
        private int lastHeldItemType; // used to detect weapon swaps

        public override void ResetEffects() {
            SlingstrapEquipped = false;
        }

        public override void PostUpdate() {
            if (!SlingstrapEquipped) {
                StillTimer = 0;
                lastItemTime = 0;
                lastItemAnimation = 0;
                readyNotified = false;
                lastHeldItemType = 0;
                return;
            }

            // detect weapon swap: if the held item changed and the new item is not a bullet weapon,
            // reset the timer & notification so the bonus won't apply.
            int currentHeldType = Player.HeldItem?.type ?? 0;
            if (currentHeldType != lastHeldItemType) {
                if (Player.HeldItem == null || Player.HeldItem.IsAir || Player.HeldItem.useAmmo != AmmoID.Bullet) {
                    StillTimer = 0;
                    readyNotified = false;
                }
                lastHeldItemType = currentHeldType;
            }

            // Only count still time when holding a bullet weapon and not using it.
            // This prevents charge while continuously firing or when holding other items.
            if (Player.HeldItem != null && !Player.HeldItem.IsAir && Player.HeldItem.useAmmo == AmmoID.Bullet
                && Player.velocity.LengthSquared() < 0.01f && Player.itemAnimation == 0 && Player.itemTime == 0) {
                StillTimer++;
            } else {
                StillTimer = 0;
            }

            // Immediate shot detection: when itemAnimation transitions 0 -> >0,
            // the player has started using the weapon; reset timer right away so
            // tooltips and calculations stay in sync.
            if (Player.HeldItem.useAmmo == AmmoID.Bullet) {
                if (lastItemAnimation == 0 && Player.itemAnimation > 0) {
                    StillTimer = 0;
                }
                lastItemAnimation = Player.itemAnimation;
            } else {
                lastItemAnimation = 0;
            }

            // Fallback: also detect itemTime drop to zero (end of use) for weapons
            // that behave differently.
            if (Player.HeldItem.useAmmo == AmmoID.Bullet) {
                if (lastItemTime > 0 && Player.itemTime == 0) {
                    StillTimer = 0;
                }
                lastItemTime = Player.itemTime;
            } else {
                lastItemTime = 0;
            }

            // Notify the player once when the charge becomes ready
            if (StillTimer >= 60 && !readyNotified) {
                CombatText.NewText(Player.Hitbox, Color.Cyan, "Ready!");
                // play a short sound to notify the player
                SoundEngine.PlaySound(SoundID.Item93, Player.Center);
                readyNotified = true;
            }

            // clear notification flag whenever timer resets
            if (StillTimer == 0) readyNotified = false;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage) {
            if (SlingstrapEquipped && item.useAmmo == AmmoID.Bullet && StillTimer >= 60) {
                // 60 frames = 1 second of standing still
                // apply multiplier (double the damage)
                damage *= MarksmanSlingstrap.GunDamageMultiplier;
            }
        }
    }
}
