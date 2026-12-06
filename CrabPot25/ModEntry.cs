
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace CrabPot25;

public class ModEntry : Mod
{
    private ModConfig Config = new();
    private Harmony? HarmonyInstance;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();

        HarmonyInstance = new Harmony(ModManifest.UniqueID);

        CrabPotPatch.Configure(
            () => Config.ItemsPerHarvest,
            Monitor
        );

        DgfCompatibilityPatch.Configure(
            () => Config.ItemsPerHarvest,
            Monitor
        );

        HarmonyInstance.PatchAll();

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
        if (HarmonyInstance != null)
        {
            DgfCompatibilityPatch.Apply(
                HarmonyInstance,
                Helper
            );
        }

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
