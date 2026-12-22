using HendecamCompat.Content.Buffs;
using HendecamCompat.Content.DamageClasses;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace HendecamCompat.Content.Projectiles.Thorium
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class SkyArrow : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6; 
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; 
        }

        public override void SetDefaults()
        {
            Projectile.width = 6; 
            Projectile.height = 6; 
            Projectile.penetrate = 3;
            Projectile.aiStyle = 1;
            Projectile.scale = 2f;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RangedSymphonicDamage>();
            Projectile.timeLeft = 70;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            AIType = ProjectileID.Bullet;
        }





        public override void AI()
        {
            if (Projectile.timeLeft <= 64)
            {
                Projectile.velocity *= 0.967f;
            }
            if (Projectile.owner != Main.myPlayer)
                return;

            
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player target = Main.player[i];

               
                if (i == Projectile.owner || !target.active || target.dead)
                    continue;

              
                float dist = Vector2.Distance(Projectile.Center, target.Center);
                if (dist > 20f) 
                    continue;

                
                target.AddBuff(ModContent.BuffType<AerialAttunement>(), 300);

                for (int j = 0; j < 5; j++) 
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Cloud);
                    dust.noGravity = true;
                    dust.velocity *= 2.75f;
                    dust.scale *= 0.9f;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Redraw the projectile with the color not influenced by light
            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None);
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
          
            for (int i = 0; i < 5; i++) // Creates a splash of dust around the position the projectile dies.
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Cloud);
                dust.noGravity = true;
                dust.velocity *= 2.75f;
                dust.scale *= 0.9f;
            }
        }
    }
}