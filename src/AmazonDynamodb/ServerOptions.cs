using AmazonDynamodb.Servers;

namespace AmazonDynamodb;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
}
