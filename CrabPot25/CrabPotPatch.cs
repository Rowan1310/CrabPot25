using System;
using HarmonyLib;
using StardewValley.Objects;

namespace CrabPot25;

[HarmonyPatch(typeof(CrabPot), "checkForAction")]
internal static class CrabPotPatch
{
    private static Func<int>? GetAmount;

    public static void Configure(Func<int> getAmount)
    {
        GetAmount = getAmount;
    }

    private static void Prefix(CrabPot __instance)
    {
        try
        {
            // 714 = Crab Pot siap dipanen.
            if (__instance.tileIndexToShow != 714)
                return;

            var item = __instance.heldObject.Value;

            if (item == null)
                return;

            // -4 = kategori ikan.
            // Sampah tidak ikut digandakan.
            if (item.Category != -4)
                return;

            int amount = GetAmount?.Invoke() ?? 25;

            item.Stack = Math.Clamp(amount, 1, 999);
        }
        catch
        {
            // Jangan mengganggu proses panen vanilla.
        }
    }
}