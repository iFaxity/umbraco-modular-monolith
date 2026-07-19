using System;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace Guttew.Umbraco.Pages;

public class PageViewModel<TPageData> : IPageViewModel<TPageData>
    where TPageData : IPublishedContent
{
    public TPageData CurrentPage { get; init; }

    public PageViewModel(TPageData currentPage)
    {
        CurrentPage = currentPage;
    }
}
