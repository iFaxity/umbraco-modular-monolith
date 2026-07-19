using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Guttew.Umbraco.Blocks;

public class BlockViewModel<TBlock> : IBlockViewModel<TBlock>
    where TBlock : class, IPublishedElement
{
    public TBlock CurrentBlock { get; init; }

    public BlockViewModel(BlockListItem blockListItem)
    {
        if (blockListItem is BlockListItem<TBlock> block)
            CurrentBlock = block.Content;
        else
            CurrentBlock = (TBlock)blockListItem.Content;
    }
}

public class BlockViewModel<TBlock, TSettings> : BlockViewModel<TBlock>
    where TBlock : class, IPublishedElement
    where TSettings : class, IPublishedElement
{
    public TSettings CurrentSettings { get; init; }

    public BlockViewModel(BlockListItem blockListItem)
        : base(blockListItem)
    {
        if (blockListItem is BlockListItem<TBlock, TSettings> block)
            CurrentSettings = block.Settings;
        else
            CurrentSettings = (TSettings)blockListItem.Settings;
    }
}
