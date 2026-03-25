using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;

namespace ShatteredHorizons.Content.Projectiles
{
    public class PrismaticBolt : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_121";
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            
			Projectile.aiStyle = 29;
			Projectile.alpha = 255;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
            Projectile.friendly = true;

            Projectile.usesLocalNPCImmunity = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            // Pick a random gem type (0–6 for 7 gems)
            Projectile.ai[0] = Main.rand.Next(7);
        }

        public override void AI()
        {
            int gemType = (int)Projectile.ai[0];

            switch (gemType)
            {
                case 0: // Amethyst
                    Projectile.light = 0.5f;
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch);
                    break;

                case 1: // Topaz
                    Projectile.velocity *= 1.01f; // slightly faster
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.YellowTorch);
                    break;

                case 2: // Sapphire
                    Projectile.light = 0.6f;
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BlueTorch);
                    break;

                case 3: // Emerald
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(Main.MouseWorld) * Projectile.velocity.Length(), 0.02f);
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch);
                    break;

                case 4: // Ruby
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.RedTorch);
                    break;

                case 5: // Diamond
                    Projectile.penetrate = 2;
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WhiteTorch);
                    break;

                case 6: // Amber
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AmberBolt);
                    break;
            }
        }
    }
}