using JetBrains.Annotations;
using NexusMods.Abstractions.Diagnostics;
using NexusMods.Generators.Diagnostics;

namespace NexusMods.Games.KingdomHearts;

internal static partial class Diagnostics
{
    private const string Source = "NexusMods.Games.KingdomHearts";

    [DiagnosticTemplate]
    [UsedImplicitly]
    internal static IDiagnosticTemplate SteamPatchPaksBreakMods = DiagnosticTemplateBuilder
        .Start()
        .WithId(new DiagnosticId(Source, number: 1))
        .WithTitle("Steam patch files break mods")
        .WithSeverity(DiagnosticSeverity.Warning)
        .WithSummary("{Count} Steam patch paks (*_0_P.pak) can crash the game or break mods")
        .WithDetails("""
A Steam update added **{Count}** patch files ending in `_0_P.pak` to the game's Paks folder. With mods installed they
commonly crash the game at startup, especially mods that change the title screen or a level (for example the
**KH3 Modloader**), and they can make other mods silently not apply.

The fix the modding community uses is to move every `*_0_P.pak` file out of:

`{PaksFolder}`

Move them to a backup folder outside `Paks` rather than deleting them; Unreal loads paks from any sub folder of
`Paks`, so renaming or moving them into a sub folder there doesn't work. Steam's **Verify integrity of game files**
puts them back, so remove them again after verifying or after a game update.
""")
        .WithMessageData(messageBuilder => messageBuilder
            .AddValue<int>("Count")
            .AddValue<string>("PaksFolder")
        )
        .Finish();
}
