using HendecamCompat.Content.Projectiles.Thorium;
using HendecamMod.Content.Items.Materials;
using HendecamMod.Content.Items.Placeables;
using HendecamMod.Content.Items.Weapons.VapeItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;
using ThoriumMod.Tiles;

namespace HendecamCompat.Content.Items.Accessories.Thorium
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class SteelShield : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.value = Item.sellPrice(silver: 66);
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;
            Item.defense = 3;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetThoriumPlayer().MetalShieldMax += 17;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<SteelBar>(8);
            recipe.AddIngredient(ItemID.IronskinPotion, 1);
            recipe.AddTile<ThoriumAnvil>();
            recipe.Register();
        }
    }
}