using HendecamCompat.Content.Buffs;
using HendecamCompat.Content.DamageClasses;
using HendecamCompat.Content.Projectiles.Thorium;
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
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Icy;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace HendecamCompat.Content.Items.Weapons.Multiclass
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class SkywardenStrike : BardItem
    {
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod");

        public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;

        }
        public override void SetBardDefaults()
        {
            Item.width = 46;
            Item.height = 28;
            Item.holdStyle = ItemHoldStyleID.None;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.damage = 21;
            Item.autoReuse = true;
            Item.knockBack = 2.25f;
            Item.value = Item.sellPrice(gold: 0, silver: 55);
            Item.rare = ItemRarityID.Green;
            Item.noMelee = true;
            Item.shootSpeed = 14.5f;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ModContent.ProjectileType<SkyArrow>();
            Item.DamageType = ModContent.GetInstance<RangedSymphonicDamage>();
            Item.UseSound = SoundID.Item5;

        }
        public override void UpdateInventory(Player player)
        {
            Item.DamageType = ModContent.GetInstance<RangedSymphonicDamage>();
        }

        public override void PostUpdate()
        {
            Item.DamageType = ModContent.GetInstance<RangedSymphonicDamage>();
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ModContent.ProjectileType<SkyArrow>();
        }
        public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
           
            player.AddBuff(ModContent.BuffType<AerialAttunement>(), 301);

            return true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<YewWood>(20);
            recipe.AddIngredient<AirBar>(15);
            recipe.AddIngredient(ItemID.SunplateBlock, 10);
            recipe.AddIngredient<IcyShard>(5);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();

            
        }
    }

}
