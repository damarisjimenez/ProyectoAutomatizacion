using Microsoft.Playwright;

namespace ProyectoAutomatizacion.Pages
{
    public class InicioSesionPage : BasePage
    {
        private readonly IPage _page;

        public InicioSesionPage(IPage page) : base(page)
        {
            _page = page;
        }
        private ILocator PaginaInicio => _page.Locator("div.orangehrm-login-container");
        private ILocator TxtUsuario => _page.Locator(
        "#app > div.orangehrm-login-layout > div > div.orangehrm-login-container > div > div.orangehrm-login-slot > div.orangehrm-login-form > form > div:nth-child(2) > div > div:nth-child(2) > input");
        private ILocator TxtContrasena => _page.Locator(
        "#app > div.orangehrm-login-layout > div > div.orangehrm-login-container > div > div.orangehrm-login-slot > div.orangehrm-login-form > form > div:nth-child(3) > div > div:nth-child(2) > input");
        private ILocator BtnIniciarSesion => _page.Locator(
        "#app > div.orangehrm-login-layout > div > div.orangehrm-login-container > div > div.orangehrm-login-slot > div.orangehrm-login-form > form > div.oxd-form-actions.orangehrm-login-action > button");
      

        /// <summary>
        /// Espera a que la página y elementos de inicio de sesión carguen.
        /// </summary>
        public async Task EsperarPaginaInicioSesion()
        {
            await EsperarElementoVisible(PaginaInicio);
            await EsperarElementoVisible(TxtUsuario);
            await EsperarElementoVisible(TxtContrasena);
            await EsperarElementoVisible(BtnIniciarSesion);
        }

        /// <summary>
        ///Llena el formulario con las credenciales solicitadas.
        /// </summary>
        public async Task IngresarCredenciales(string usuario, string contrasena)
        {
            await EscribirEnCampoDeTexto(TxtUsuario, usuario);
            await EscribirEnCampoDeTexto(TxtContrasena, contrasena);
        }

        /// <summary>
        /// Da clic en el botón de inicio de sesión.
        /// </summary>
        public async Task DarClicEnBtnIniciarSesion()
        {
            await DarClic(BtnIniciarSesion);
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

}
}
