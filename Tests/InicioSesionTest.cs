using AventStack.ExtentReports;
using ProyectoAutomatizacion.Pages;
using ProyectoAutomatizacion.Utilidades;

namespace ProyectoAutomatizacion.Tests
{
    public class InicioSesionTest : BaseTest
    {
        [Test]
        public async Task Test_IniciarSesion()
        {
            var iniciosesionpage = new InicioSesionPage(page);
            var panelpage = new PanelPage(page);
            string usuario = "Admin";
            string contrasena = "admin123";

            await iniciosesionpage.EsperarPaginaInicioSesion();
        
            await ReporteHelper.Log(Test, Status.Info, "Página de login cargada", page);

            await iniciosesionpage.IngresarCredenciales(usuario, contrasena);
            await ReporteHelper.Log(Test, Status.Info, "Formulario con credenciales ingresadas", page);

            await iniciosesionpage.DarClicEnBtnIniciarSesion();
            await ReporteHelper.Log(Test, Status.Info, "Se dio clic en Iniciar sesión");

            bool inicioSesionExitoso = await panelpage.PanelEsVisible();
            string mensaje = inicioSesionExitoso ? "Panel visible correctamente" : "Panel no se cargó";
            await ReporteHelper.Log(Test, inicioSesionExitoso ? Status.Pass : Status.Fail, mensaje, page);

            Assert.IsTrue(inicioSesionExitoso, "El Panel no se cargó correctamente");
        }
    }
}
