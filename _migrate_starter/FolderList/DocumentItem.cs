using Umbraco.Cms.Core.Models;

namespace Guttew.Umbraco.FolderList;

internal sealed class DocumentItem
{
    public required IContent DocumentReference { get; init; }
    public required string Name { get; init; }
    public required string Mime { get; init; }
    public required DateTime Date { get; init; }
}
