using HendecamMod.Content.Items.Materials;
using HendecamMod.Content.Items.Placeables;
using Terraria;
using Terraria.Audio;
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
            Item.value = Item.sellPrice(gold: 11, silver: 50);
            Item.rare = ItemRarityID.White;
            Item.noMelee = true;
            Item.shootSpeed = 14f;
            Item.shoot = ModContent.ProjectileType<PlatinumBugleHornPro>(); //Need to make a custom projectile later
            Item.DamageType = BardDamage.Instance;
            Item.UseSound = ThoriumSounds.BugleHorn_Sound;
            InspirationCost = 1;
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