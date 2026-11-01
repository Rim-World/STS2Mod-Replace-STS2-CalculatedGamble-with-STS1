using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace CalculatedGambleReplacementMod.Patches;

/// <summary>
/// 文本替换补丁：本地化文件新增 RE_CALCULATED_GAMBLE.title / .description 键
/// （模组专属前缀，避免键冲突），由这里切换到新键。
/// 描述使用 STS1 原文（去 Exhaust 句，Exhaust 徽记由关键词渲染）。
/// </summary>
[HarmonyPatch(typeof(CardModel), "TitleLocString", MethodType.Getter)]
public static class CalculatedGambleTitleLocStringPatch
{
    private static void Postfix(CardModel __instance, ref LocString __result)
    {
        if (__instance is CalculatedGamble && ModConfig.IsReplaceEnabled)
        {
            __result = new LocString("cards", "RE_CALCULATED_GAMBLE.title");
        }
    }
}

[HarmonyPatch(typeof(CardModel), "Description", MethodType.Getter)]
public static class CalculatedGambleDescriptionPatch
{
    private static void Postfix(CardModel __instance, ref LocString __result)
    {
        if (__instance is CalculatedGamble && ModConfig.IsReplaceEnabled)
        {
            __result = new LocString("cards", "RE_CALCULATED_GAMBLE.description");
        }
    }
}
