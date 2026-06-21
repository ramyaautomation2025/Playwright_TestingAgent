using Microsoft.Playwright;
using Serilog;

namespace Framework.Core.Pages;

public class InventoryPage : BasePage
{
    private const string Title              = ".title";
    private const string InventoryContainer = "#inventory_container";
    private const string CartBadge          = ".shopping_cart_badge";

    public InventoryPage(IPage page, ILogger log) : base(page, log) { }

    public Task<bool>   IsLoadedAsync() => IsVisibleAsync(InventoryContainer);
    public Task<string> GetTitleAsync() => GetTextAsync(Title);

    public async Task AddItemToCartAsync(string itemName)
    {
        var slug = itemName.ToLowerInvariant().Replace(" ", "-");
        await ClickAsync($"[data-test='add-to-cart-{slug}']");
    }

    public async Task<string> GetCartCountAsync()
        => await IsVisibleAsync(CartBadge) ? await GetTextAsync(CartBadge) : "0";
}