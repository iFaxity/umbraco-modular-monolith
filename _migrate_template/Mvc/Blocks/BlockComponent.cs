using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Guttew.Umbraco.Blocks;

public abstract class BlockComponent<TBlock, TViewModel> : ViewComponent, IBlockComponent
    where TBlock : class, IPublishedElement
    where TViewModel : class, IBlockViewModel<TBlock>
{
    public BlockComponent() : base()
    {
    }
}
