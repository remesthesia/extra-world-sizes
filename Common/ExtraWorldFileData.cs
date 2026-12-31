using ExtraWorldSizesContinued.Core;
using Terraria;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ExtraWorldSizesContinued.Common;

public static class ExtraWorldFileData
{
    public static void OnLoad() => On_WorldFileData.SetWorldSize += On_SetWorldSize;
    public static void OnUnload() => On_WorldFileData.SetWorldSize -= On_SetWorldSize;
    
    private static void On_SetWorldSize(On_WorldFileData.orig_SetWorldSize _, WorldFileData self, int x, int __)
    {
        var mod = ModContent.GetInstance<ExtraWorldSizesMain>();
        if (mod == null) return;
        
        self._worldSizeName = x switch
        {
            ExtraWorldGen.WorldSizeTinyX => Language.GetText(mod.GetLocalizationKey("UI.WorldSizeTiny")),
            WorldGen.WorldSizeSmallX => Language.GetText("UI.WorldSizeSmall"),
            WorldGen.WorldSizeMediumX => Language.GetText("UI.WorldSizeMedium"),
            WorldGen.WorldSizeLargeX => Language.GetText("UI.WorldSizeLarge"),
            ExtraWorldGen.WorldSizeHugeX => Language.GetText(mod.GetLocalizationKey("UI.WorldSizeHuge")),
            
            _ => Language.GetText("UI.WorldSizeUnknown")
        };
    }
}