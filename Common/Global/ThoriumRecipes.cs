using HendecamCompat.Content.Items.Accessories;
using HendecamCompat.Content.Items.Accessories.Thorium;
using HendecamMod.Content.Items.Accessories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BasicAccessories;

namespace HendecamCompat.Common.Global
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class ThoriumRecipes : ModSystem
    {
        public override void PostAddRecipes()
        {
            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (recipe.HasResult<TheRing>())
                {
                    recipe.AddIngredient<FireDiamondRing>();
                }

                if (recipe.HasResult<OffenseShield>())
                {
                    recipe.AddIngredient<SteelShield>();
                }
            }
        }
    }
}