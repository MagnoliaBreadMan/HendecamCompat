using HendecamMod.Content.DamageClasses;
using HendecamMod.Content.Items.Materials;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HendecamCompat.Content.Items.Accessories.Thorium;

public class FireDiamondRing : ModItem
{

    public static readonly int AdditiveStupidDamageBonus = 4;

    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(AdditiveStupidDamageBonus);

    public override void SetDefaults()
    {
        Item.width = 26;
        Item.height = 20;
        Item.accessory = true;
        Item.rare = ItemRarityID.Blue;
        Item.value = 1000;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.GetDamage<StupidDamage>() += AdditiveStupidDamageBonus / 100f;
    }
    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddRecipeGroup("IronBar", 1);
        recipe.AddIngredient<FireDiamond>(1);
        recipe.AddIngredient(ItemID.FallenStar, 1);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}