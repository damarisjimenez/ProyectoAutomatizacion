using Microsoft.Playwright;


namespace ProyectoAutomatizacion.Pages
{
    public class GestionEmpleadosPage : BasePage
    {
        private readonly IPage _page;

        public GestionEmpleadosPage(IPage page) : base(page)
        {
            _page = page;
        }

        /// <summary>
        /// Selectores de botones generales.
        /// </summary>
        private ILocator BtnPIM => _page.Locator("aside nav li:nth-child(2) > a");
        private ILocator BtnAgregarEmpleado => _page.Locator("a:has-text('Add Employee')");
        private ILocator BtnListaEmpleados => _page.GetByRole(AriaRole.Link, new() { Name = "Employee List" });

        /// <summary>
        /// Selectores de formulario para agregar un nuevo empleado.
        /// </summary>
        private ILocator TxtPrimerNombre => _page.Locator("div.--name-grouped-field div:nth-child(1) > div:nth-child(2) > input");
        private ILocator TxtSegundoNombre => _page.Locator("div.--name-grouped-field div:nth-child(2) > div:nth-child(2) > input");
        private ILocator TxtApellido => _page.Locator("div.--name-grouped-field div:nth-child(3) > div:nth-child(2) > input");
        private ILocator TxtIdEmpleado => _page.Locator("div.oxd-grid-2 input");
        private ILocator OpcionAgregarFoto => _page.Locator("input[type='file']");
        private ILocator BtnGuardar => _page.Locator("button.oxd-button--secondary");
        private ILocator MensajeExito => _page.Locator("#oxd-toaster_1");
        private ILocator DetalleEmpleado => _page.Locator("h6:has-text('Personal Details')");

        /// <summary>
        /// Selectores de lista de empleados.
        /// </summary>
        private ILocator TxtBuscarNombreEmpleado => _page.Locator("div.oxd-table-filter input").First;
        private ILocator BtnBuscar => _page.GetByRole(AriaRole.Button, new() { Name = "Search" });
        public ILocator FilasTabla => _page.Locator("div.oxd-table-body > div.oxd-table-card");


        /// <summary>
        /// Métodos de navegación.
        /// </summary>
        public async Task NavegarAPIM() => await DarClic(BtnPIM);
        public async Task NavegarAAgregarEmpleado() => await DarClic(BtnAgregarEmpleado);
        public async Task NavegarAListaEmpleados() => await DarClic(BtnListaEmpleados);

        /// <summary>
        /// Llenar datos de formulario para agregar un nuevo empleado.
        /// </summary>
        public async Task LlenarFormularioEmpleado(string primerNombre, string segundoNombre, string apellido, string rutaImagen = "")
        {

            await EscribirEnCampoDeTexto(TxtPrimerNombre, primerNombre);
            await EscribirEnCampoDeTexto(TxtSegundoNombre, segundoNombre);
            await EscribirEnCampoDeTexto(TxtApellido, apellido);

            if (!string.IsNullOrEmpty(rutaImagen))
            {
                await OpcionAgregarFoto.SetInputFilesAsync(rutaImagen);
            }
            await TxtIdEmpleado.ClearAsync();
        }

        /// <summary>
        /// Dar clic en guardar empleado y esperar confirmación
        /// </summary>
        public async Task GuardarEmpleado()
        {
            await DarClic(BtnGuardar);

            await EsperarElementoVisible(MensajeExito);
            await EsperarElementoVisible(DetalleEmpleado);
        }
        /// <summary>
        /// Buscar empleado por nombre en la lista
        /// </summary>
        public async Task BuscarEmpleado(string nombre)
        {
            await EscribirEnCampoDeTexto(TxtBuscarNombreEmpleado, nombre);
        }
        /// <summary>
        /// Dar clic en el botón de buscar para que aparezca la lista
        /// </summary>
        public async Task DarClicEnBuscarEnLista()
        {
            await DarClic(BtnBuscar);
        }
        /// <summary>
        /// Esperar que cargue la tabla con resultados de la búsqueda.
        /// </summary>
        public async Task EsperarResultados()
        {
            await EsperarElementoVisible(FilasTabla.First);

        }
        /// <summary>
        /// Validar que el empleado esté en la lista
        /// </summary>
        public async Task<bool> ValidarEmpleadoEnLista(string nombre)
        {
            var fila = FilasTabla.Filter(new() { HasText = nombre }).First;
            return await VerificarElementoEsVisible(fila);
        }
    }
}
