using NexusMods.Sdk.Games;

namespace NexusMods.Abstractions.Games;

/// <summary>
/// Implemented by games whose Nexus Mods collections store file paths relative to a mods folder instead of the
/// game folder.
/// </summary>
/// <remarks>
/// Collections made with Vortex record "replicated" mods as a list of (hash, path) pairs where the path is relative
/// to the folder Vortex deploys that game's mods into, e.g. <c>Content/Paks/~mods</c> for Unreal Engine games.
/// Games that don't implement this get the paths resolved against the game folder.
/// </remarks>
public interface ICollectionFilesRoot
{
    /// <summary>
    /// The folder that replicated collection file paths are relative to.
    /// </summary>
    GamePath CollectionFilesRoot { get; }
}
