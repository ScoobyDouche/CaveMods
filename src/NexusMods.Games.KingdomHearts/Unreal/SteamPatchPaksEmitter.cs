using System.Runtime.CompilerServices;
using NexusMods.Abstractions.Diagnostics;
using NexusMods.Abstractions.Diagnostics.Emitters;
using NexusMods.Abstractions.Loadouts;
using NexusMods.Abstractions.Loadouts.Extensions;
using NexusMods.Paths;
using NexusMods.Sdk.Games;
using NexusMods.Sdk.Loadouts;

namespace NexusMods.Games.KingdomHearts.Unreal;

/// <summary>
/// Warns when pak mods are installed while the Steam update's <c>*_0_P.pak</c> patch files are still in Content/Paks.
/// Those patches override title screen and level assets and make many mods crash on startup.
/// </summary>
internal class SteamPatchPaksEmitter : ILoadoutDiagnosticEmitter
{
    private readonly PakModPaths _paths;

    public SteamPatchPaksEmitter(PakModPaths paths) => _paths = paths;

    public async IAsyncEnumerable<Diagnostic> Diagnose(Loadout.ReadOnly loadout, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.Yield();

        var hasMods = LoadoutItem.FindByLoadout(loadout.Db, loadout)
            .OfTypeLoadoutItemWithTargetPath()
            .Any(item => _paths.IsManaged(item.TargetPath) && item.AsLoadoutItem().IsEnabled());
        if (!hasMods) yield break;

        var paksFolder = loadout.InstallationInstance.Locations.ToAbsolutePath(new GamePath(LocationId.Game, _paths.PaksFolder));
        if (!paksFolder.DirectoryExists()) yield break;

        var count = paksFolder.EnumerateFiles(PakModPaths.Pak, recursive: false).Count(file => IsSteamPatchPak(file.FileName));
        if (count == 0) yield break;

        yield return Diagnostics.CreateSteamPatchPaksBreakMods(count, paksFolder.ToString());
    }

    /// <summary>
    /// Steam's patch paks are named like <c>pakchunk0_s7-WindowsNoEditor_0_P.pak</c>.
    /// </summary>
    internal static bool IsSteamPatchPak(string fileName) =>
        fileName.EndsWith("_0_P.pak", StringComparison.OrdinalIgnoreCase);
}
