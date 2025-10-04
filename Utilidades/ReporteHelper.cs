using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;


namespace ProyectoAutomatizacion.Utilidades
{
    public static class ReporteHelper
    {
        private static ExtentReports _extent;
        private static ExtentTest _test;

        public static void IniciarReporte()
        {
           
            string rutaProyecto = System.IO.Path.Combine(System.AppContext.BaseDirectory, "..", "..", "..", "reportes");
            System.IO.Directory.CreateDirectory(rutaProyecto);

            string archivo = System.IO.Path.Combine(rutaProyecto, "Reporte.html");

            var reporter = new ExtentSparkReporter(archivo)
            {
     
            };

            reporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Dark;
            reporter.Config.DocumentTitle = "Reporte Automatización";
            reporter.Config.ReportName = "Resultados de Pruebas";

            _extent = new ExtentReports();
            _extent.AttachReporter(reporter);
        }

        public static void FinalizarReporte()
        {
            _extent.Flush();
        }

        public static ExtentTest CrearTest(string nombreTest)
        {
            _test = _extent.CreateTest(nombreTest);
            return _test;
        }

        public static ExtentTest GetTest()
        {
            return _test;
        }

        public static async Task Log(ExtentTest test, Status status, string mensaje, IPage? page = null)
        {
            if (page != null)
            {
                var screenshot = await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
                var base64 = Convert.ToBase64String(screenshot);
                test.Log(status, mensaje, MediaEntityBuilder.CreateScreenCaptureFromBase64String(base64).Build());
            }
            else
            {
            
                test.Log(status, mensaje);
            }
        }
    }
}
