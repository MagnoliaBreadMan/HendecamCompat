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
    public class LycosporeClicker : ModItem
    {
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
            ClickerCompat.SetClickerWeaponDefaults(Item);

            ClickerCompat.SetRadius(Item, 1.6f);
            ClickerCompat.SetColor(Item, Color.OrangeRed);
            ClickerCompat.SetDust(Item, 6, 100);
            ClickerCompat.AddEffect(Item, "ClickerClass:Spores");

            Item.damage = 11;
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