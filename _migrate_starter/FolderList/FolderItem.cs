using Umbraco.Cms.Core.Models;

namespace Guttew.Umbraco.FolderList;

internal sealed class FolderItem
{
    public required IContent Folder { get; init; }
    public required IEnumerable<DocumentItem> Documents { get; init; }
    public required IEnumerable<IContent> SubFolders { get; init; }
}
