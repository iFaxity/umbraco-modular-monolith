/*using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Smidge.Models;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Website.Controllers;
using Umbraco.Cms.Web;

namespace Guttew.Umbraco.Base;

public abstract class PageCRUDController<TPage> : SurfaceController, IRenderController where TPage : class, IPublishedContent
{
    public PageCRUDController(
        IUmbracoContextAccessor umbracoContextAccessor,
        IUmbracoDatabaseFactory databaseFactory,
        ServiceContext services,
        AppCaches appCaches,
        IProfilingLogger profilingLogger,
        IPublishedUrlProvider publishedUrlProvider) : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
    {
    }

    public override ViewResult View(object model)
    {
        if (!EnsurePhsyicalViewExists(UmbracoRouteValues.TemplateName))
            throw new InvalidOperationException("No physical template file was found for template " + UmbracoRouteValues.TemplateName);

        return base.View(UmbracoRouteValues.TemplateName, model);
    }

    /// <summary>
    /// Creates a default view model for the current page contentmodel.
    /// </summary>
    /// <typeparam name="TViewModel"></typeparam>
    /// <param name="model"></param>
    /// <returns></returns>
    protected PageViewModel<TPage> CreateViewModel(IPublishedContent content)
    {
        return CreateViewModel<PageViewModel<TPage>>(content);
    }

    /// <summary>
    /// Creates a specified view model for the page contentmodel.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    protected TViewModel CreateViewModel<TViewModel>(IPublishedContent content) where TViewModel : PageViewModel<TPage>
    {
        try
        {
            return CreateViewModel<TViewModel>(content);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Model of type '{typeof(TPage).Name}' is invalid", ex);
        }
    }

    /// <summary>
    /// Creates a specified view model for the current page.
    /// </summary>
    /// <typeparam name="TViewModel"></typeparam>
    /// <param name="currentPage"></param>
    /// <returns></returns>
    protected TViewModel CreateViewModel<TViewModel>(TPage currentPage) where TViewModel : PageViewModel<TPage>
    {
        try
        {
            var viewModel = Activator.CreateInstance(typeof(TViewModel), currentPage);
            return (TViewModel)viewModel;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"View model of type '{typeof(TViewModel).Name}' is invalid", ex);
        }
    }
}
*/
