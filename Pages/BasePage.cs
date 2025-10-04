using Microsoft.Playwright;

namespace ProyectoAutomatizacion.Pages
{
    public class BasePage
    {
        protected readonly IPage Page;
        public BasePage(IPage page)
        {
            Page = page;
        }

        public async Task DarClic(ILocator selector)
        {
            await selector.ClickAsync();
        }

        public async Task EscribirEnCampoDeTexto (ILocator selector, string texto)
        {
            await selector.FillAsync(texto);
        }

        public async Task EsperarElementoVisible(ILocator selector)
        {
            await selector.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
        }

        public async Task<bool> VerificarElementoEsVisible(ILocator selector)
        {
            return await selector.IsVisibleAsync();
        }

    }
}
