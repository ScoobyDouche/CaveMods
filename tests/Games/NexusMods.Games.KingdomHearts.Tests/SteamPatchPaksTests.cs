using FluentAssertions;
using NexusMods.Games.KingdomHearts.Unreal;
using NexusMods.Paths;
using NexusMods.Sdk.Games;
using Xunit;

namespace NexusMods.Games.KingdomHearts.Tests;

public class SteamPatchPaksTests
{
    [Theory]
    [InlineData("pakchunk0_s7-WindowsNoEditor_0_P.pak")]
    [InlineData("pakchunk1_s12-WindowsNoEditor_0_P.pak")]
    [InlineData("PAKCHUNK0_S1-WINDOWSNOEDITOR_0_P.PAK")]
    public void DetectsSteamPatchPaks(string name) => SteamPatchPaksEmitter.IsSteamPatchPak(name).Should().BeTrue();

    [Theory]
    // base game paks and mod paks (which commonly end in _P) must not be flagged
    [InlineData("pakchunk0_s7-WindowsNoEditor.pak")]
    [InlineData("ZZLimitFormUpdate_P.pak")]
    [InlineData("pakchunk99-Mod_P.pak")]
    [InlineData("pakchunk0_s7-WindowsNoEditor_0_P.sig")]
    public void IgnoresOtherPaks(string name) => SteamPatchPaksEmitter.IsSteamPatchPak(name).Should().BeFalse();

    [Fact]
    public void PaksFolderIsParentOfModsFolder() =>
        PakModPaths.KH3.PaksFolder.Should().Be((RelativePath)"KINGDOM HEARTS III/Content/Paks");
}

public class CollectionFilesRootTests
{
    [Fact]
    public void KH3CollectionFilesGoToModsFolder()
    {
        // Vortex collections store replicated file paths relative to the mods folder
        var root = new GamePath(LocationId.Game, PakModPaths.KH3.ModsFolder);
        root.Path.Join("Quadratum Bundle/zzzHudCommandQT (Quadratum).pak").Should()
            .Be((RelativePath)"KINGDOM HEARTS III/Content/Paks/~mods/Quadratum Bundle/zzzHudCommandQT (Quadratum).pak");
        PakModPaths.KH3.IsManaged(new GamePath(LocationId.Game, root.Path.Join("Quadratum Bundle/x.pak"))).Should().BeTrue();
    }
}
