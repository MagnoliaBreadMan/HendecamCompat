using HendecamCompat;
using HendecamMod.Content.Items.Materials;
using HendecamMod.Content.Items.Placeables;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ClickerClass.Items;
using ClickerClass.Items.Weapons.Clickers;

namespace HendecamCompat.Content.Items.Weapons.Clicker
{
    [ExtendsFromMod("ClickerClass")]
    [JITWhenModsEnabled("ClickerClass")]
    public class SteelClicker : ModItem
    {
        //Optional, if you only want this item to exist only when Clicker Class is enabled
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ClickerCompat.ClickerClass != null;
        }

        public override void SetStaticDefaults()
        {
            ClickerCompat.RegisterClickerWeapon(this);
        }

        public override void SetDefaults()
        {
            //This call is mandatory as it sets common stats like useStyle which is shared between all clickers
            ClickerCompat.SetClickerWeaponDefaults(Item);

            //Use these methods to adjust clicker weapon specific stats
            ClickerCompat.SetRadius(Item, 1.75f);
            ClickerCompat.SetColor(Item, Color.DarkGray);
            ClickerCompat.SetDust(Item, 6, 100);
            ClickerCompat.AddEffect(Item, "ClickerClass:DoubleClick");

            Item.damage = 6;
            Item.width = 16;
            Item.height = 22;
            Item.knockBack = 0.5f;
            Item.value = 20;
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<SteelBar>(6);
            recipe.AddIngredient<GoldClicker>(1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
            recipe = CreateRecipe();
            recipe.AddIngredient<SteelBar>(6);
            recipe.AddIngredient<PlatinumClicker>(1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}