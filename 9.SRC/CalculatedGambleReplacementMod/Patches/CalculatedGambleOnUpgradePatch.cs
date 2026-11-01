using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;

namespace CalculatedGambleReplacementMod.Patches;

/// <summary>
/// 原版 CalculatedGamble.OnUpgrade：AddKeyword(CardKeyword.Retain)。
/// 替换为 STS1 行为：RemoveKeyword(CardKeyword.Exhaust)，即升级后不再消耗。
/// 基础版保持不变（Exhaust，弃手牌抽等量，两版一致）。
/// </summary>
[HarmonyPatch(typeof(CalculatedGamble), "OnUpgrade")]
public static class CalculatedGambleOnUpgradePatch
{
    private static bool Prefix(CalculatedGamble __instance)
    {
        if (!ModConfig.IsReplaceEnabled)
        {
            return true;
        }

        __instance.RemoveKeyword(CardKeyword.Exhaust);
        return false;
    }
}
