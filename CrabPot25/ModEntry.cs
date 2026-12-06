
using StardewModdingAPI;
using StardewModdingAPI.Events;
using HarmonyLib;

namespace CrabPot25;

public class ModEntry : Mod
{
    private ModConfig Config = new();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();

        var harmony = new Harmony(ModManifest.UniqueID);

        CrabPotPatch.Configure(
            () => Config.ItemsPerHarvest,
            Monitor
        );

        harmony.PatchAll();

        helper.Events.GameLoop.GameLaunched += OnGameLaunched;

        Monitor.Log(
            "CrabPot25 initialized.",
            LogLevel.Info
        );
    }

    private void OnGameLaunched(
        object? sender,
        GameLaunchedEventArgs e)
    {
        ConfigMenu.TryRegister(
            Helper,
            ModManifest,
            Config,
            () =>
            {
                Config.ItemsPerHarvest = 25;
                Helper.WriteConfig(Config);
            },
            () => Helper.WriteConfig(Config)
        );
    }
}
