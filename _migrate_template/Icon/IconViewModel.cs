using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guttew.Umbraco.Icon;

public class IconViewModel
{
    public string Class { get; set; }
    public string Id { get; set; }
    public string Title { get; set; }

    public IconViewModel(string? className, string? id, string? title)
    {
        Class = className?.Trim() ?? string.Empty;
        Id = id?.Trim() ?? string.Empty;
        Title = title?.Trim() ?? string.Empty;
    }
}
