using System;
using ExtraWorldSizesContinued.Core;
using MonoMod.Cil;
using Terraria;
using Terraria.Map;
using Terraria.ModLoader;
using static Terraria.WorldGen;

namespace ExtraWorldSizesContinued.Common;

public static class ExtraWorldGen
{
    public const int WorldSizeHugeX = 10500;
    public const int WorldSizeHugeY = 3000;

    public const int WorldSizeTinyX = 2000;
    public const int WorldSizeTinyY = 900;

    public static void OnLoad()
    {
        On_WorldGen.clearWorld += On_clearWorld;
        On_WorldGen.GetWorldSize += On_GetWorldSize;
        IL_WorldGen.SmashAltar += IL_SmashAltar;
    }

    public static void OnUnload()
    {
        IL_WorldGen.SmashAltar -= IL_SmashAltar;
        On_WorldGen.GetWorldSize -= On_GetWorldSize;
        On_WorldGen.clearWorld -= On_clearWorld;
    }

    // Credit to https://github.com/Lysidor | https://github.com/jjohnsnaill/SubworldLibrary/issues/76
    private static void On_clearWorld(On_WorldGen.orig_clearWorld orig)
    {
        orig();
        int needX = (Main.maxTilesX + 199) / 200 * 200;
        int needY = (Main.maxTilesY + 149) / 150 * 150;
        WorldMap old = Main.Map;
        int oldX = old?.MaxWidth ?? 0, oldY = old?.MaxHeight ?? 0;
        if (oldX < needX || oldY < needY)
        {
            int newX = Math.Max(oldX, needX), newY = Math.Max(oldY, needY);
            Main.Map = new WorldMap(newX, newY);
        }
    }

    private static int On_GetWorldSize(On_WorldGen.orig_GetWorldSize orig)
    {
        return Main.maxTilesX switch
        {
            <= WorldSizeTinyX => -1,
            <= WorldSizeSmallX => 0,
            <= WorldSizeMediumX => 1,
            <= WorldSizeLargeX => 2,
            _ => 3
        };
    }
    
    private static void IL_SmashAltar(ILContext il)
    {
        var mod = ModContent.GetInstance<ExtraWorldSizesMain>();
        if (mod == null) return;
        
        var cursor = new ILCursor(il);
        if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcI4(85), i => i.MatchLdloc(out _), i => i.MatchMul(), i => i.MatchConvR8()))
        {
            mod.Logger.Error($"Failed to find Instruction for {nameof(IL_SmashAltar)}");
            return;
        }

        cursor.EmitDelegate<Func<double, double>>(x => x * Math.Min(Main.maxTilesX / 4200.0, 1.0));
    }
}