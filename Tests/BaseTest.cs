using AventStack.ExtentReports;
using Microsoft.Playwright;
using ProyectoAutomatizacion.Utilidades;

namespace ProyectoAutomatizacion.Tests
{
    public class BaseTest
    {
        protected IPage page;
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IBrowserContext _context;

        protected CapturaPantallaHelper captura;
        protected ExtentTest Test;

        [OneTimeSetUp]
        public void OneTimeSetupReporte()
        {
            ReporteHelper.IniciarReporte();
        }

        [SetUp]
        public async Task Setup()
        {

            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            _context = await _browser.NewContextAsync();
            page = await _context.NewPageAsync();

            captura = new CapturaPantallaHelper(page);

            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/");

            Test = ReporteHelper.CrearTest(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public async Task Teardown()
        {
            if (_browser != null)
                await _browser.CloseAsync();

            _playwright?.Dispose();

            ReporteHelper.FinalizarReporte();
        }

        [OneTimeTearDown]
        public void OneTimeTeardownReporte()
        {

            ReporteHelper.FinalizarReporte();
        }
    }
}
