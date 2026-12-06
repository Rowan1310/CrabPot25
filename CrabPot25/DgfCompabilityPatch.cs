
using System;
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;

namespace CrabPot25;

internal static class DgfCompatibilityPatch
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

    public static void Apply(
        Harmony harmony,
        IModHelper helper)
    {
        const string dgfId = "Rafia.DeluxeGrabberFix";

        if (!helper.ModRegistry.IsLoaded(dgfId))
        {
            Monitor?.Log(
                "Deluxe Grabber Fix not detected. Manual harvesting patch remains active.",
                LogLevel.Info
            );
            return;
        }

        try
        {
            Type? grabberType = AccessTools.TypeByName(
                "DeluxeGrabberFix.Grabbers.MachineGrabber"
            );

            if (grabberType == null)
            {
                Monitor?.Log(
                    "DGF MachineGrabber type was not found.",
                    LogLevel.Warn
                );
                return;
            }

            MethodInfo? target = AccessTools.Method(
                grabberType,
                "GrabCrabPot"
            );

            if (target == null)
            {
                Monitor?.Log(
                    "DGF GrabCrabPot method was not found.",
                    LogLevel.Warn
                );
                return;
            }

            MethodInfo? prefix = AccessTools.Method(
                typeof(DgfCompatibilityPatch),
                nameof(Prefix)
            );

            harmony.Patch(
                target,
                prefix: new HarmonyMethod(prefix)
            );

            Monitor?.Log(
                "Deluxe Grabber Fix compatibility patch applied.",
                LogLevel.Info
            );
        }
        catch (Exception ex)
        {
            Monitor?.Log(
                $"Failed to apply DGF compatibility patch: {ex}",
                LogLevel.Error
            );
        }
    }

    private static void Prefix(StardewValley.Object obj)
    {
        if (obj == null)
            return;

        Item? output = obj.heldObject.Value;

        if (output == null || output.Category != -4)
            return;

        int amount = GetAmount?.Invoke() ?? 25;

        output.Stack = Math.Clamp(amount, 1, 999);
    }
}
