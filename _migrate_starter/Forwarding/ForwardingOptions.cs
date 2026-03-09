namespace Guttew.Umbraco.Forwarding;

internal sealed class ForwardingOptions
{
    public string[] AllowedProxies { get; set; } = [];
    public string[] AllowedHosts { get; set; } = [];
    public int? ForwardLimit { get; set; } = 1;
    public bool ClearProxies { get; set; }
}
