using AventStack.ExtentReports;
using Microsoft.Playwright;
using ProyectoAutomatizacion.Pages;
using ProyectoAutomatizacion.Utilidades;

namespace ProyectoAutomatizacion.Tests
{
    [TestFixture]
    public class GestionEmpleadosTest : BaseTest
    {
        [Test]
        public async Task Test_GestionDeEmpleados()
        {
            var iniciosesionpage = new InicioSesionPage(page);
            var gestionempleadospage = new GestionEmpleadosPage(page);
            string rutaImagen = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "imagenes", "usuario.jpg");

            await ReporteHelper.Log(Test, Status.Info, "Página de inicio de sesión cargada");
            await iniciosesionpage.IngresarCredenciales("Admin", "admin123");
            await ReporteHelper.Log(Test, Status.Info, "Credenciales ingresadas", page);

            await iniciosesionpage.DarClicEnBtnIniciarSesion();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await ReporteHelper.Log(Test, Status.Info, "Inicio de sesión exitoso", page);

     
            await gestionempleadospage.NavegarAPIM();
            await ReporteHelper.Log(Test, Status.Info, "Se navegó al módulo PIM");

            await gestionempleadospage.NavegarAAgregarEmpleado();
            await ReporteHelper.Log(Test, Status.Info, "Formulario de agregar empleado abierto");

            await gestionempleadospage.LlenarFormularioEmpleado("Sara", "Cecilia", "Mora", rutaImagen);
            await ReporteHelper.Log(Test, Status.Info, "Formulario completado con datos del empleado", page);

            await gestionempleadospage.GuardarEmpleado();
            await ReporteHelper.Log(Test, Status.Info, "Empleado agregado correctamente");

            await gestionempleadospage.NavegarAPIM();
            await gestionempleadospage.NavegarAListaEmpleados();
            await ReporteHelper.Log(Test, Status.Info, "Se navegó a lista de empleados");

            await gestionempleadospage.BuscarEmpleado("Sara");
            await gestionempleadospage.DarClicEnBuscarEnLista();
            await ReporteHelper.Log(Test, Status.Info, "Se dio clic en Buscar");
            await gestionempleadospage.EsperarResultados();
            await ReporteHelper.Log(Test, Status.Info, "Esperando resultados...");
   
            if (await gestionempleadospage.ValidarEmpleadoEnLista("Sara"))
            {
                await ReporteHelper.Log(Test, Status.Pass, "Empleado  encontrado en la lista", page);
            }
            else
            {
                await ReporteHelper.Log(Test, Status.Fail, "Empleado NO encontrado en la lista", page);
                Assert.Fail("El empleado no aparece en la lista");
            }

        }
    }
}
