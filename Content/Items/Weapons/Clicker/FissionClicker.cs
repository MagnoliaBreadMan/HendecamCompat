using ClickerClass;
using ClickerClass.Items;
using ClickerClass.Items.Weapons.Clickers;
using HendecamCompat;
using HendecamCompat.Content.Projectiles.MaybeReusable;
using HendecamMod.Content.Dusts;
using HendecamMod.Content.Items.Materials;
using HendecamMod.Content.Items.Placeables;
using HendecamMod.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace HendecamCompat.Content.Items.Weapons.Clicker
{
    [ExtendsFromMod("ClickerClass")]
    [JITWhenModsEnabled("ClickerClass")]
    public class FissionClicker : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ClickerCompat.ClickerClass != null;
        }

        public override void SetStaticDefaults()
        {
            ClickerCompat.RegisterClickerWeapon(this);
            string uniqueName = ClickerCompat.RegisterClickEffect(Mod, "AtomSplitting", 15, new Color(149, 125, 233), delegate (Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, int type, int damage, float knockBack)
            {
                bool spawnEffects = true;
                for (int k = 0; k < 4; k++)
                {
                    float hasSpawnEffects = spawnEffects ? 1f : 0f;
                    Projectile.NewProjectile(source, position.X + (Main.rand.NextFloat(-64, 64)), position.Y + (Main.rand.NextFloat(-64, 64)), Main.rand.NextFloat(-16, 16), Main.rand.NextFloat(-16, 16), ModContent.ProjectileType<FissionParticle>(), (int)(damage * 0.75f), 2f, player.whoAmI, hasSpawnEffects);
                    spawnEffects = false;
                }
            },
            preHardMode: false);
        }

        public override void SetDefaults()
        {
            ClickerCompat.SetClickerWeaponDefaults(Item);

            ClickerCompat.SetRadius(Item, 4.25f);
            ClickerCompat.SetColor(Item, Color.BlueViolet);
            ClickerCompat.SetDust(Item, ModContent.DustType<PlutoniumDust>(), 100);
            ClickerCompat.AddEffect(Item, "HendecamCompat:AtomSplitting");

            Item.damage = 49;
            Item.width = 16;
            Item.height = 22;
            Item.knockBack = 0.5f;
            Item.value = 125000;
            Item.rare = ItemRarityID.LightPurple;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<RadClicker>();
            recipe.AddIngredient<PlutoniumBar>(14);
           
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
            
        }
    }
}