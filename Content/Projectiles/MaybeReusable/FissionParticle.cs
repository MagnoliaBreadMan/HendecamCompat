using ClickerClass;
using HendecamCompat.Content.Buffs;
using HendecamCompat.Content.DamageClasses;
using HendecamMod.Common.Systems.Assets;
using HendecamMod.Content.Buffs;
using HendecamMod.Content.Dusts;
using HendecamMod.Content.Projectiles;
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
public class FissionParticle : ModProjectile
{

    public override string Texture => HendecamTextures.BlankTexturePath;
   

    public override void SetDefaults()
    {
        Projectile.width = 12; 
        Projectile.height = 12; 

        Projectile.arrow = true;
        Projectile.friendly = true;
        Projectile.DamageType = ModContent.GetInstance<ClickerDamage>();
        Projectile.timeLeft = 29;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (Projectile.penetrate <= 0)
        {
            Projectile.Kill();
        }
        else
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            // If the projectile hits the left or right side of the tile, reverse the X velocity
            if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > float.Epsilon)
            {
                Projectile.velocity.X = -oldVelocity.X;
            }

            // If the projectile hits the top or bottom side of the tile, reverse the Y velocity
            if (Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > float.Epsilon)
            {
                Projectile.velocity.Y = -oldVelocity.Y;
            }
        }

        return false;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
      
        target.AddBuff(ModContent.BuffType<RadPoisoning2>(), 300);
    }

    public override void AI()
    {
        
       

        if (Math.Abs(Projectile.velocity.X) >= 4f || Math.Abs(Projectile.velocity.Y) >= 4f)
        {
            for (int i = 0; i < 2; i++)
            {
                float posOffsetX = 0f;
                float posOffsetY = 0f;
                if (i == 1)
                {
                    posOffsetX = Projectile.velocity.X * 2.5f;
                    posOffsetY = Projectile.velocity.Y * 2.5f;
                }

                Dust fireDust = Dust.NewDustDirect(new Vector2(Projectile.position.X + 1f + posOffsetX, Projectile.position.Y + 1f + posOffsetY) - Projectile.velocity * 0.1f, Projectile.width - 8, Projectile.height - 8, ModContent.DustType<PlutoniumDust>(), 0f, 0f, 100, default, 0.8f);
                fireDust.fadeIn = 0.2f + Main.rand.Next(5) * 0.1f;
                fireDust.velocity *= 0.05f;
            }
        }
    }

    public override void OnKill(int timeLeft)
    {
        int damage = (int)(Projectile.damage * 0.5f);
        Vector2 Peanits = Projectile.Center - new Vector2(Main.rand.Next(-2, 2), 2);
        for (int i = 0; i < 3; i++)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Peanits,
            new Vector2(Main.rand.NextFloat(-10, 10), Main.rand.NextFloat(-10, 10)).RotatedBy((Peanits).DirectionTo(Projectile.Center).ToRotation()),
            ModContent.ProjectileType<FissionSplitParticle>(), Projectile.damage = damage, Projectile.knockBack, Projectile.owner);

        }
       
        for (int i = 0; i < 13; i++) // Creates a splash of dust around the position the projectile dies.
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<PlutoniumDust>());
            dust.noGravity = true;
            dust.velocity *= 5.75f;
            dust.scale *= 1.8f;
        }
    }
}
public class FissionSplitParticle : ModProjectile
{
    private NPC HomingTarget
    {
        get => Projectile.ai[0] == 0 ? null : Main.npc[(int)Projectile.ai[0] - 1];
        set { Projectile.ai[0] = value == null ? 0 : value.whoAmI + 1; }
    }
    public override string Texture => HendecamTextures.BlankTexturePath;
    public ref float DelayTimer => ref Projectile.ai[1];

    public override void SetDefaults()
    {
       

        Projectile.CloneDefaults(ProjectileID.BloodArrow);

       
        Projectile.aiStyle = -1;
        Projectile.timeLeft = 180;
        Projectile.tileCollide = false;
        Projectile.width = 1;
        Projectile.height = 1; 
        
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(ModContent.BuffType<RadPoisoning2>(), 120);
    }

    public override void AI()
    {
       

        for (int i = 0; i < 2; i++)
        {
            float posOffsetX = 0f;
            float posOffsetY = 0f;
            if (i == 1)
            {
                posOffsetX = Projectile.velocity.X * 2.5f;
                posOffsetY = Projectile.velocity.Y * 2.5f;
            }

            Dust chudDust = Dust.NewDustDirect(new Vector2(Projectile.position.X + 1f + posOffsetX, Projectile.position.Y + 1f + posOffsetY) - Projectile.velocity * 0.1f, Projectile.width - 12, Projectile.height - 12, ModContent.DustType<PlutoniumDust>(), 0f, 0f, 100, default, 1.05f);
            chudDust.fadeIn = 0.2f + Main.rand.Next(5) * 0.1f;
            chudDust.velocity *= 0.05f;
        }

        float maxDetectRadius = 2000f; 

       
        if (DelayTimer < 10)
        {
            DelayTimer += 1;
            return;
        }

       
        if (HomingTarget == null)
        {
            HomingTarget = FindClosestNPC(maxDetectRadius);
        }

       
        if (HomingTarget != null && !IsValidTarget(HomingTarget))
        {
            HomingTarget = null;
        }

       
        if (HomingTarget == null)
            return;

       
        float length = Projectile.velocity.Length();
        float targetAngle = Projectile.AngleTo(HomingTarget.Center);
        Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(targetAngle, MathHelper.ToRadians(8.75f)).ToRotationVector2() * length;
        Projectile.rotation = Projectile.velocity.ToRotation();
    }

    
    public NPC FindClosestNPC(float maxDetectDistance)
    {
        NPC closestNPC = null;

        // Using squared values in distance checks will let us skip square root calculations, drastically improving this method's speed.
        float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

        // Loop through all NPCs
        foreach (var target in Main.ActiveNPCs)
        {
            // Check if NPC able to be targeted. 
            if (IsValidTarget(target))
            {
                // The DistanceSquared function returns a squared distance between 2 points, skipping relatively expensive square root calculations
                float sqrDistanceToTarget = Vector2.DistanceSquared(target.Center, Projectile.Center);

                // Check if it is within the radius
                if (sqrDistanceToTarget < sqrMaxDetectDistance)
                {
                    sqrMaxDetectDistance = sqrDistanceToTarget;
                    closestNPC = target;
                }
            }
        }

        return closestNPC;
    }

    public bool IsValidTarget(NPC target)
    {
        
        return target.CanBeChasedBy() && Collision.CanHit(Projectile.Center, 1, 1, target.position, target.width, target.height);
    }
}