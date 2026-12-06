
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using StardewValley;
using StardewValley.Objects;
using StardewModdingAPI;

namespace CrabPot25;

[HarmonyPatch(typeof(CrabPot), "checkForAction")]
internal static class CrabPotPatch
{
    private static Func<int>? GetAmount;
    private static IMonitor? Monitor;

    public static void Configure(Func<int> getAmount, IMonitor monitor)
    {
        GetAmount = getAmount;
        Monitor = monitor;
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.ToList();
        int patched = 0;

        for (int i = 0; i < codes.Count; i++)
        {
            var instruction = codes[i];

            if ((instruction.opcode == OpCodes.Call
                || instruction.opcode == OpCodes.Callvirt)
                && instruction.operand is MethodInfo method
                && method.Name == "set_Stack"
                && method.DeclaringType != null
                && typeof(Item).IsAssignableFrom(method.DeclaringType))
            {
                codes.Insert(i, new CodeInstruction(
                    OpCodes.Call,
                    AccessTools.Method(
                        typeof(CrabPotPatch),
                        nameof(AdjustStack)
                    )
                ));

                i++;
                patched++;
                continue;
            }

            if (instruction.opcode == OpCodes.Stfld
                && instruction.operand is FieldInfo field
                && field.Name.Contains("Stack", StringComparison.Ordinal)
                && field.DeclaringType != null
                && typeof(Item).IsAssignableFrom(field.DeclaringType))
            {
                codes.Insert(i, new CodeInstruction(
                    OpCodes.Call,
                    AccessTools.Method(
                        typeof(CrabPotPatch),
                        nameof(AdjustStack)
                    )
                ));

                i++;
                patched++;
            }
        }

        if (patched == 0)
        {
            Monitor?.Log(
                "Could not find Item.Stack assignment in CrabPot.checkForAction. Patch was not applied.",
                LogLevel.Error
            );
        }
        else
        {
            Monitor?.Log(
                $"Patched {patched} Crab Pot stack assignment(s).",
                LogLevel.Info
            );
        }

        return codes;
    }

    private static int AdjustStack(Item item, int vanillaAmount)
    {
        if (item == null || item.Category != -4)
            return vanillaAmount;

        int amount = GetAmount?.Invoke() ?? 25;

        return Math.Clamp(amount, 1, 999);
    }
}
