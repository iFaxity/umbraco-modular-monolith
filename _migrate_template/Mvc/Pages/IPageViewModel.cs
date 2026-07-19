using System;
using System.Threading.Tasks;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Guttew.Umbraco.Pages;

public interface IPageViewModel<out TPageData>
    where TPageData : IPublishedContent
{
    /// <summary>
    /// Gets the current page.
    /// </summary>
    /// <value>
    /// The current page.
    /// </value>
    TPageData CurrentPage { get; }
}
