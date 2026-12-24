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
    public class RadClicker : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ClickerCompat.ClickerClass != null;
        }

        public override void SetStaticDefaults()
        {
            ClickerCompat.RegisterClickerWeapon(this);
            string uniqueName = ClickerCompat.RegisterClickEffect(Mod, "RadioactiveAura", 12, new Color(1, 222, 11), delegate (Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, int type, int damage, float knockBack)
            {
                bool spawnEffects = true;
                for (int k = 0; k < 3; k++)
                {
                    float hasSpawnEffects = spawnEffects ? 1f : 0f;
                    Projectile.NewProjectile(source, position.X , position.Y , 0, 0, ModContent.ProjectileType<MiniRadAura>(), (int)(damage * 0.75f), 2f, player.whoAmI, hasSpawnEffects);
                    spawnEffects = false;
                }
            },
            preHardMode: true);
        }

        public override void SetDefaults()
        {
            ClickerCompat.SetClickerWeaponDefaults(Item);

            ClickerCompat.SetRadius(Item, 2.05f);
            ClickerCompat.SetColor(Item, Color.LimeGreen);
            ClickerCompat.SetDust(Item, ModContent.DustType<UraniumDust>(), 100);
            ClickerCompat.AddEffect(Item, "HendecamCompat:RadioactiveAura");
            

            Item.damage = 12;
            Item.width = 16;
            Item.height = 22;
            Item.knockBack = 0.5f;
            Item.value = 125000;
            Item.rare = ItemRarityID.Green;

        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
           
            recipe.AddIngredient<UraniumBar>(10);
           
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
            
        }
    }
}