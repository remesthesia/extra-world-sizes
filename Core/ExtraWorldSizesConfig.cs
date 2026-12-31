using ExtraWorldSizesContinued.Common;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Terraria.ModLoader.Config;

namespace ExtraWorldSizesContinued.Core;

[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
public sealed class ExtraWorldSizesConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;
    
    [DefaultValue(true)] public bool EnableTinyWorldSize { get; set; }
    [DefaultValue(true)] public bool EnableHugeWorldSize { get; set; }
    
    [DefaultValue(WorldSizeID.Medium)] public WorldSizeID DefaultWorldSize { get; set; }
}