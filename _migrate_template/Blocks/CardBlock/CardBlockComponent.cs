using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Guttew.Umbraco.Blocks;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.Blocks;
using Models = Umbraco.Cms.Web.Common.PublishedModels;

namespace MyProject.Core.Blocks.CardBlock
{
    public class CardBlockViewModel : BlockViewModel<Models.CardBlock, Models.CardBlockSettings>
    {
        public CardBlockViewModel(BlockListItem blockListItem) : base(blockListItem)
        {
        }
    }

    [ViewComponent(Name = "cardBlock")]
    public class CardBlockViewComponent : BlockComponent<Models.CardBlock, CardBlockViewModel>
    {
        public IViewComponentResult Invoke(CardBlockViewModel viewModel)
        {
            return View(viewModel);
        }
    }
}
