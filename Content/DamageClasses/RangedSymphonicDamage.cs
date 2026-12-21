using Terraria;
using Terraria.ModLoader;
using HendecamMod.Content.DamageClasses;
using ThoriumMod.Core.DataClasses;
using ThoriumMod;

namespace HendecamCompat.Content.DamageClasses;

// The naming convention for Multiclass damage types is as follows:
// [Class 1][Class 2]Damage
// Class 1 is the first class listed in the class order, while class 2 is the second one.
// The class order is Melee, Ranged, Magic, Summon, Radiant, Thrower, Symphonic, Stupid

[ExtendsFromMod("ThoriumMod")]
[JITWhenModsEnabled("ThoriumMod")]
public class RangedSymphonicDamage : DamageClass
{
    public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
    {
        if (damageClass == Generic)
            return StatInheritanceData.Full;
        if (damageClass == Magic)
            return StatInheritanceData.None;
        if (damageClass == ModContent.GetInstance<StupidDamage>())
            return StatInheritanceData.None;
        if (damageClass == Melee)
            return StatInheritanceData.None;
        if (damageClass == Throwing)
            return StatInheritanceData.None;
        if (damageClass == Ranged)
            return StatInheritanceData.Full;
        if (damageClass == Summon)
            return StatInheritanceData.None;
        if (damageClass == BardDamage.Instance)
            return StatInheritanceData.Full;
        if (damageClass == HealerDamage.Instance)
            return StatInheritanceData.None;
        return new StatInheritanceData(
            damageInheritance: 0f,
            critChanceInheritance: 0f,
            attackSpeedInheritance: 1f,
            armorPenInheritance: 0f,
            knockbackInheritance: 0f
        );
    }

    public override bool GetPrefixInheritance(DamageClass damageClass)
    {
        if (damageClass == Generic)
            return true;
        if (damageClass == Ranged)
            return true;
        if (damageClass == BardDamage.Instance)
            return true;

        return false;
    }

    public override bool GetEffectInheritance(DamageClass damageClass)
    {
        if (damageClass == Ranged)
            return true;
        if (damageClass == BardDamage.Instance)
            return true;

        return false;
    }

    public override void SetDefaultStats(Player player)
    {
    }
}