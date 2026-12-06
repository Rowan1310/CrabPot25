namespace CrabPot25;

public class ModConfig
{
    private int _itemsPerHarvest = 25;

    public int ItemsPerHarvest
    {
        get => _itemsPerHarvest;
        set => _itemsPerHarvest = Math.Clamp(value, 1, 999);
    }
}