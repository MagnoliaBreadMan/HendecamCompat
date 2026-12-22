using HendecamCompat.Content.DamageClasses;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace HendecamCompat.Content.Buffs
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class AerialAttunement : ModBuff
    {
        public override void SetStaticDefaults() { }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<AAPlayer>().AerialAttuned = true;
            player.GetDamage<BardDamage>() += 10 / 100f;
        }
    }

    public class AAPlayer : ModPlayer
    {
        public bool AerialAttuned = false;


        public const float ProjectileSpeedBonus = 0.25f;

        public override void ResetEffects()
        {
            AerialAttuned = false;
        }

       
       

      
       
    }
    public class AerialAttunementProjectile : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            return true;
        }

        public override void AI(Projectile projectile)
        {
            Player owner = Main.player[projectile.owner];
            if (owner == null || !owner.active)
                return;

            if (owner.GetModPlayer<AAPlayer>().AerialAttuned)
            {
               
                if (projectile.localAI[0] == 0f)
                {
                    projectile.velocity *= (1f + AAPlayer.ProjectileSpeedBonus);
                    projectile.localAI[0] = 1f;
                }
            }
        }
    }
}