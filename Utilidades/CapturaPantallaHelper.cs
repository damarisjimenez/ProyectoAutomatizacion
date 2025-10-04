using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace ProyectoAutomatizacion.Utilidades
{
    public class CapturaPantallaHelper
    {
        private readonly IPage _page;

        public CapturaPantallaHelper(IPage page)
        {
            _page = page;
        }

        // Toma la captura como Base64
        public async Task<string> TomarPantallaBase64()
        {
            var screenshot = await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                FullPage = true
            });
            return Convert.ToBase64String(screenshot);
        }
    }
}
