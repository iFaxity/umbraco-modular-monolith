using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Guttew.Umbraco.Services;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Extensions;

namespace Guttew.Umbraco.Extensions;

public static class IViewComponentHelperExtensions
{
    private static BlockComponentService? _service;
    private static BlockComponentService Service => _service ??= new BlockComponentService();

    public static Task<IHtmlContent> RenderBlockAsync(
        this IViewComponentHelper helper,
        BlockListItem block
    )
    {
        var blockType = block.Content.GetType();
        var name = block.Content.ContentType.Alias;
        var viewModel = Service.CreateViewModelForBlock(block);

        return helper.InvokeAsync(name, viewModel);
    }

    public static async Task<IHtmlContent> RenderBlockListAsync(
        this IViewComponentHelper helper,
        BlockListModel? blockList
    )
    {
        if (blockList?.Any() != true)
            return HtmlString.Empty;

        var builder = new HtmlContentBuilder();

        foreach (var block in blockList.Where(x => x.ContentUdi is not null))
        {
            var blockHtml = await RenderBlockAsync(helper, block);

            builder.AppendHtml(blockHtml);
        }

        return builder;
    }
}
