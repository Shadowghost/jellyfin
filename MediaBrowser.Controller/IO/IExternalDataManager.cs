using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities;

namespace MediaBrowser.Controller.IO;

/// <summary>
/// Interface IPathManager.
/// </summary>
public interface IExternalDataManager
{
    /// <summary>
    /// Deletes all external item data, including data stored next to the media file itself.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Task.</returns>
    Task DeleteExternalItemDataAsync(BaseItem item, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes all external item data.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="deleteSavedWithMedia">Whether to also delete data stored next to the media file itself.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Task.</returns>
    /// <remarks>Implementations that cannot tell the two apart fall back to deleting everything.</remarks>
    Task DeleteExternalItemDataAsync(BaseItem item, bool deleteSavedWithMedia, CancellationToken cancellationToken)
        => DeleteExternalItemDataAsync(item, cancellationToken);

    /// <summary>
    /// Deletes only the filesystem-side external item data (attachments, subtitles, trick play, chapter images).
    /// Use this when DB-side cleanup is already handled by another code path (e.g. <c>IItemPersistenceService.DeleteItem</c>).
    /// </summary>
    /// <param name="item">The item.</param>
    /// <remarks>This includes data stored next to the media file itself.</remarks>
    void DeleteExternalItemFiles(BaseItem item);

    /// <summary>
    /// Deletes only the filesystem-side external item data (attachments, subtitles, trick play, chapter images).
    /// Use this when DB-side cleanup is already handled by another code path (e.g. <c>IItemPersistenceService.DeleteItem</c>).
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="deleteSavedWithMedia">Whether to also delete data stored next to the media file itself.</param>
    /// <remarks>Implementations that cannot tell the two apart fall back to deleting everything.</remarks>
    void DeleteExternalItemFiles(BaseItem item, bool deleteSavedWithMedia)
        => DeleteExternalItemFiles(item);
}
