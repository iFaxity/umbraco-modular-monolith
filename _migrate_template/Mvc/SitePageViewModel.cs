using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Guttew.Umbraco.Pages;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace MyProject.Core.Shared;

public class SitePageViewModel<TPage> : PageViewModel<TPage>, ISitePageViewModel<TPage>
        where TPage : IPublishedContent
{
    /// <summary>
    /// Gets the root StartPage
    /// </summary>
    public HomePage StartPage { get; init; }

    /// <summary>
    /// Gets the section for the current page.
    /// </summary>
    public IPublishedContent Section { get; init; }

    /// <summary>
    /// Get the breadcrumbs leading to the current page
    /// </summary>
    public IEnumerable<IPublishedContent> Breadcrumbs { get; init; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="currentPage"></param>
    public SitePageViewModel(TPage currentPage) : base(currentPage)
    {
        StartPage = currentPage.Root<HomePage>()!;
        Section = GetSection(currentPage);
        Breadcrumbs = GetBreadcrumbs(currentPage);
    }

    /// <summary>
    /// Gets the section for the specified page.
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <returns></returns>
    private IPublishedContent GetSection(TPage currentPage)
    {
        // Get pages until startPage
        return currentPage
            .AncestorsOrSelf()
            .First(x => x.IsEqual(StartPage));
    }

    private IEnumerable<IPublishedContent> GetBreadcrumbs(IPublishedContent page)
    {
        if (StartPage != page)
        {
            return page
                .Ancestors()
                .TakeWhile(x => x.IsNotEqual(StartPage))
                .Reverse()
                .Skip(1); // required to skip the initial Root/HomePage
        }

        return Enumerable.Empty<IPublishedContent>();
    }
}
