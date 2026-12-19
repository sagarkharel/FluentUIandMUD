using Microsoft.FluentUI.AspNetCore.Components;

namespace MicrosoftFluentUIAspNetCoreTemplates.Shared.Layout
{
    public partial class NavMenu
    {
        private FluentNav nav = default!;
        private NavDensity Density { get; set; } = NavDensity.Small;
        private bool UseIcons { get; set; } = true;
        //private bool UseMultipleExpanded { get; set; } = false;
    }
}
