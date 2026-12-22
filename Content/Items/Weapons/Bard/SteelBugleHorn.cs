using HendecamMod.Content.Items.Materials;
using HendecamMod.Content.Items.Placeables;
using Microsoft.Xna.Framework;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace HendecamCompat.Content.Items.Weapons.Bard
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class SteelBugleHorn : BardItem
    {
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod");
        public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Empowerments.AddInfo<CriticalStrikeChance>(1, 0);
        }
        public override void SetBardDefaults()
        {
            Item.width = 46;
            Item.height = 28;
            Item.holdStyle = ItemHoldStyleID.None;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.damage = 15;
            Item.autoReuse = true;
            Item.knockBack = 1.5f;
            Item.value = Item.sellPrice(gold: 0, silver: 32);
            Item.rare = ItemRarityID.White;
            Item.noMelee = true;
            Item.shootSpeed = 2.75f;
            Item.shoot = ModContent.ProjectileType<PlatinumBugleHornPro>();
            Item.DamageType = BardDamage.Instance;
            Item.UseSound = ThoriumSounds.BugleHorn_Sound;
            InspirationCost = 1;
        }
        public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // todo: make the projectiles actually look like a double helix as they should
            // divermansam please release your fucking codebase to the public this would make this 10000000000000000000000000000x easier
            Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);


            Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);

            return false;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<SteelBar>(6);
            recipe.AddIngredient<GoldBugleHorn>(1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();

            recipe = CreateRecipe();
            recipe.AddIngredient<SteelBar>(6);
            recipe.AddIngredient<PlatinumBugleHorn>(1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
   
}
