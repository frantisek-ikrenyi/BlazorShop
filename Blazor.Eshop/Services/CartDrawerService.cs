namespace Blazor.Eshop.Services;

public sealed class CartDrawerService
{
    public event Func<Task>? OnShow;

    public async Task ShowAsync()
    {
        if (OnShow is null)
            return;

        foreach (Func<Task> handler in OnShow.GetInvocationList())
        {
            await handler();
        }
    }
}
