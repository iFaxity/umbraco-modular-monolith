using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Guttew.Umbraco.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace MyProject.Core.Pages;

public class ArticlePageViewModel : PageViewModel<ArticlePage>
{
    public ArticlePageViewModel(ArticlePage currentPage)
        : base(currentPage) { }
}

public class ArticlePageController : PageController<ArticlePage, ArticlePageViewModel>
{
    public ArticlePageController(
        ILogger<RenderController> logger,
        ICompositeViewEngine compositeViewEngine,
        IUmbracoContextAccessor umbracoContextAccessor
    )
        : base(logger, compositeViewEngine, umbracoContextAccessor) { }

    public override IActionResult Index()
    {
        var viewModel = CreateViewModel(CurrentPage);

        return View(viewModel);
    }
}
