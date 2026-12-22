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
    public class AirClicker : ModItem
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
            ClickerCompat.SetRadius(Item, 100f);
            ClickerCompat.SetColor(Item, Color.White);
            ClickerCompat.SetDust(Item, 6, 100);

            Item.damage = 1;
            Item.width = 16;
            Item.height = 22;
            Item.knockBack = 0f;
            Item.value = 0;
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<AirBar>(100);
            recipe.Register();
        }
    }
}