using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Guttew.Umbraco.Blocks;

public interface IBlockViewModel<out TBlockData>
    where TBlockData : IPublishedElement
{
    TBlockData CurrentBlock { get; }
}
