namespace Blazor.Eshop.Shared
{
    public sealed class CartCountState
    {
        public int ItemCount { get; private set; }

        public event Action? Changed;

        public void SetItemCount(int count)
        {
            if (ItemCount == count)
                return;

            ItemCount = count;
            Changed?.Invoke();
        }
    }
}
