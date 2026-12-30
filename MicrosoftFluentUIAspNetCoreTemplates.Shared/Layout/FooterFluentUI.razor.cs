

namespace MicrosoftFluentUIAspNetCoreTemplates.Shared.Layout
{
    public partial class FooterFluentUI
    {




        protected async override void OnInitialized()
        {
            for(; ; )
            {
                _ = InvokeAsync(() =>
                {
                    StateHasChanged();
                });
                await Task.Delay(1000); // Update every second
            }













        }
        public void Dispose()
        {
            // Dispose of any resources if needed
        }






    }
}
