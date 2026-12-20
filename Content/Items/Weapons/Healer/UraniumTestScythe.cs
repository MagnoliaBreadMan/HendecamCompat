using HendecamCompat.Content.Projectiles.Thorium;
using HendecamMod.Content.Items.Materials;
using HendecamMod.Content.Items.Weapons.VapeItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.HealerItems;

namespace HendecamCompat.Content.Items.Weapons.Healer
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class UraniumTestScythe : ScytheItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaultsToScythe();
        }
        public override void SetDefaults()
        {
            base.SetDefaultsToScythe();
            Item.crit = 6;
            Item.damage = 69;
            Item.width = 76;
            Item.height = 76;
            Item.value = Item.sellPrice(gold: 4, silver: 20);
            Item.rare = ItemRarityID.Green;
            Item.shoot = ModContent.ProjectileType<UraniumTestScytheProj>();
            scytheSoulCharge = 3;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Inflict the OnFire debuff for 1 second onto any NPC/Monster that this hits.
            // 60 frames = 1 second
            target.AddBuff(BuffID.OnFire, 60);
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<UraniumBar>(15);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}