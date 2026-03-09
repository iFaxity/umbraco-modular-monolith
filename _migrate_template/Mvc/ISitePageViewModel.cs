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

namespace MyProject.Core.Shared;

public interface ISitePageViewModel<TPage> : IPageViewModel<TPage>
        where TPage : IPublishedContent
{
    /// <summary>
    /// Gets the root StartPage
    /// </summary>
    HomePage StartPage { get; }

    /// <summary>
    /// Gets the section for the current page.
    /// </summary>
    IPublishedContent Section { get; }

    /// <summary>
    /// Get the breadcrumbs leading to the current page
    /// </summary>
    IEnumerable<IPublishedContent> Breadcrumbs { get; }
}
