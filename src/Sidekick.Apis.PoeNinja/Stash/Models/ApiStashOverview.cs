using Sidekick.Apis.PoeNinja.Exchange.Models;
namespace Sidekick.Apis.PoeNinja.Stash.Models;

public class ApiStashOverview
{
    public DateTimeOffset LastUpdated { get; set; } = DateTimeOffset.Now;

    public ApiExchangeCore? Core { get; set; }

    public List<ApiStashLine> Lines { get; set; } = [];
}