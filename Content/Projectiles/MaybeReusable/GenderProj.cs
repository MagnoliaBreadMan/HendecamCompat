using ClickerClass;
using ClickerClass.Projectiles;
using HendecamCompat.Content.Buffs;
using HendecamCompat.Content.DamageClasses;
using HendecamMod.Common.Systems.Assets;
using HendecamMod.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace HendecamCompat.Content.Projectiles.MaybeReusable;

[ExtendsFromMod("ClickerClass")]
[JITWhenModsEnabled("ClickerClass")]
public class GenderProj : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 149;
        Projectile.height = 149;
        Projectile.friendly = true;
        Projectile.DamageType = ModContent.GetInstance<ClickerDamage>();
        Projectile.penetrate = 12;
        Projectile.timeLeft = 60;
        Projectile.alpha = 205;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = false;

        Projectile.scale = 1f;
        Projectile.usesIDStaticNPCImmunity = true;
        Projectile.idStaticNPCHitCooldown = 6;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(BuffID.Confused, 180);
        target.AddBuff(BuffID.Poisoned, 240);
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        modifiers.SourceDamage *= 66.77f;

        modifiers.SetMaxDamage(limit: 1);
    }
    public override string Texture => HendecamTextures.BlankTexturePath;
    public override void AI()
    {


        if (Main.rand.NextBool(2))
        {
            Projectile.rotation += 0.2f;
        }
        else
        {
            Projectile.rotation += -0.2f;
        }

        Lighting.AddLight(Projectile.Center, 0.125f, 0.475f, 0.025f);
        Projectile.velocity = Vector2.Zero;
    }
}