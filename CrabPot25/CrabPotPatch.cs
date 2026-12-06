
using System;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Objects;

namespace CrabPot25;

[HarmonyPatch(typeof(CrabPot), "checkForAction")]
internal static class CrabPotPatch
{
    private static Func<int>? GetAmount;
    private static IMonitor? Monitor;

    public static void Configure(
        Func<int> getAmount,
        IMonitor monitor)
    {
        GetAmount = getAmount;
        Monitor = monitor;
    }

    private static void Prefix(CrabPot __instance)
    {
        try
        {
            // Pastikan Crab Pot siap dipanen.
            if (!__instance.readyForHarvest.Value)
                return;

            Item? output = __instance.heldObject.Value;

            if (output == null)
                return;

            // Hanya mengubah hasil kategori ikan.
            if (output.Category != -4)
                return;

            int amount = Math.Clamp(
                GetAmount?.Invoke() ?? 25,
                1,
                999
            );

            output.Stack = amount;
        }
        catch (Exception ex)
        {
            Monitor?.Log(
                $"Failed to adjust Crab Pot output: {ex}",
                LogLevel.Error
            );
        }
    }
}
