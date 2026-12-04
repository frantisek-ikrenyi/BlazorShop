namespace Blazor.Shop.Admin.Data
{
    public class StateContainer
    {
            private string? sessionString;
            private string? userString;
            private string? search;

            public string Session
            {
                get => sessionString ?? string.Empty;
                set
                {
                    sessionString = value;
                    NotifyStateChanged();
                }
            }

            public String User
            {
                get => userString ?? string.Empty;
                set
                {
                    userString = value;
                    NotifyStateChanged();
                }
            }

            public string Search
            {
                get => search ?? string.Empty;
                set
                {
                    search = value;
                    NotifyStateChanged();
                }
            }


            public event Action? OnChange;

            private void NotifyStateChanged()
            {
                OnChange?.Invoke();
            }
    }
}

