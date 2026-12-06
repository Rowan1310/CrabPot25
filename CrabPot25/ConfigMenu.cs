using System;
using StardewModdingAPI;

namespace CrabPot25;

public interface IGenericModConfigMenuApi
{
    void Register(
        IManifest mod,
        Action reset,
        Action save,
        bool titleScreenOnly = false
    );

    void AddNumberOption(
        IManifest mod,
        Func<int> getValue,
        Action<int> setValue,
        Func<string> name,
        Func<string>? tooltip = null,
        int? min = null,
        int? max = null,
        int? interval = null,
        Func<int, string>? formatValue = null,
        string? fieldId = null
    );
}

internal static class ConfigMenu
{
    public static void TryRegister(
        IModHelper helper,
        IManifest manifest,
        ModConfig config,
        Action reset,
        Action save)
    {
        var api = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(
            "spacechase0.GenericModConfigMenu"
        );

        if (api == null)
            return;

        try
        {
            api.Register(
                manifest,
                reset,
                save
            );

            api.AddNumberOption(
                manifest,
                () => config.ItemsPerHarvest,
                value => config.ItemsPerHarvest = value,
                () => "Items Per Crab Pot",
                () => "Number of fish produced by one Crab Pot harvest.",
                1,
                999,
                1,
                value => value.ToString()
            );
        }
        catch
        {
            // GMCM tidak wajib.
        }
    }
}