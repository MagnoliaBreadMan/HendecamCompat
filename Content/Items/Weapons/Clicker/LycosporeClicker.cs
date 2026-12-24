using ClickerClass;
using ClickerClass.Items;
using ClickerClass.Items.Weapons.Clickers;
using HendecamCompat;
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
    public class LycosporeClicker : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ClickerCompat.ClickerClass != null;
        }

        public override void SetStaticDefaults()
        {
            ClickerCompat.RegisterClickerWeapon(this);
            string uniqueName = ClickerCompat.RegisterClickEffect(Mod, "BoomShrooms", 8, new Color(255, 75, 10), delegate (Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, int type, int damage, float knockBack)
            {
                bool spawnEffects = true;
                for (int k = 0; k < 3; k++)
                {
                    float hasSpawnEffects = spawnEffects ? 1f : 0f;
                    Projectile.NewProjectile(source, position.X + (Main.rand.NextFloat(-64, 64)), position.Y + (Main.rand.NextFloat(-64, 64)), 0, 0, ModContent.ProjectileType<BoomShroom>(), (int)(damage * 1.33f), 2f, player.whoAmI, hasSpawnEffects);
                    spawnEffects = false;
                }
            },
            preHardMode: true);
        }

        public override void SetDefaults()
        {
            ClickerCompat.SetClickerWeaponDefaults(Item);

            ClickerCompat.SetRadius(Item, 1.925f);
            ClickerCompat.SetColor(Item, Color.OrangeRed);
            ClickerCompat.SetDust(Item, ModContent.DustType<LycopiteDust>(), 100);
            ClickerCompat.AddEffect(Item, "HendecamCompat:BoomShrooms");

            Item.damage = 11;
            Item.width = 16;
            Item.height = 22;
            Item.knockBack = 0.5f;
            Item.value = 125000;
            Item.rare = ItemRarityID.Orange;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<MyceliumClicker>();
            recipe.AddIngredient<LycopiteBar>(11);
           
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
            
        }
    }
}