using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Guttew.Umbraco.Blocks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Guttew.Umbraco.Services;

public class BlockComponentService
{
    private Dictionary<Type, Type> _blockViewModels;

    public BlockComponentService()
    {
        var blockComponents = AppDomain
            .CurrentDomain.GetAssemblies()
            .SelectMany(x => x.GetTypes())
            .Where(x => x.IsClass && !x.IsAbstract)
            .Where(x => x.IsAssignableTo(typeof(IBlockComponent)))
            .Where(x => x.BaseType is not null);

        _blockViewModels = blockComponents.ToDictionary(
            x => x.BaseType!.GenericTypeArguments[0],
            x => x.BaseType!.GenericTypeArguments[1]
        );
    }

    public IBlockViewModel<IPublishedElement> CreateViewModelForBlock(BlockListItem block)
    {
        var type = block.GetType();

        if (type.IsGenericType)
        {
            var blockType = type.GenericTypeArguments[0];
            var viewModelType = _blockViewModels.GetValueOrDefault(blockType);

            if (viewModelType is not null)
            {
                var viewModel = Activator.CreateInstance(viewModelType, block);

                if (viewModel is not null)
                    return (IBlockViewModel<IPublishedElement>)viewModel;
            }
        }

        throw new InvalidOperationException();
    }
}
