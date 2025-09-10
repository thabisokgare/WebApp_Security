using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UndertheHood2.DTO;

namespace UndertheHood2.Pages
{
    [Authorize(Policy = "HRManagerOnly")]
    public class HRManagerModel : PageModel
    {
        private readonly IHttpClientFactory httpClientFactory;

        public List<WeatherForecastDto> WeatherForecastsItems { get; set; } = new();

        public HRManagerModel(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var client = httpClientFactory.CreateClient("WebAPI");

            try
            {
                WeatherForecastsItems = await client.GetFromJsonAsync<List<WeatherForecastDto>>("WeatherForecast")
                                         ?? new List<WeatherForecastDto>();
            }
            catch (HttpRequestException)
            {
                // Log error here if needed
                WeatherForecastsItems = new List<WeatherForecastDto>();
            }
        }
    }
}
