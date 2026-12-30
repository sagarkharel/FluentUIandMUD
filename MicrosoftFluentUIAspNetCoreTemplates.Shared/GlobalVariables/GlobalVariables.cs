using System;
using System.Threading;
using System.Threading.Tasks;


// Removed ".GlobalVariables" from the end of the namespace
namespace MicrosoftFluentUIAspNetCoreTemplates.Shared
{
    public static class GlobalVariables 
    {


       static  GlobalVariables()
        {
            // Start the background task to update CurrentDateTime
            _ = UpdateCurrentDateTimeAsync();
        }

        public static DateTime CurrentDateTime { get; set; } = DateTime.Now;



        public static async Task UpdateCurrentDateTimeAsync(CancellationToken cancellationToken = default)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                CurrentDateTime = DateTime.Now;
                await Task.Delay(1000, cancellationToken); // Update every second
            }
        }

    }
}
