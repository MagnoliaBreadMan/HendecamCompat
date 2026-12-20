using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace HendecamCompat.Content.Projectiles.Thorium
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class UraniumTestScytheProj : ScythePro
    {
        public override void SafeSetDefaults()
        {
            //Needs to match the sprite resolution of your scythe's sprite
            //Additionally, your scythe's sprite must be 1:1 aspect ratio
            Projectile.Size = new Vector2(100f);
        }
        public override void OnFirstHit(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(24, 300); //set on fire for 5 seconds
        }
    }
}