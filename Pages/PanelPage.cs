using Microsoft.Playwright;

namespace ProyectoAutomatizacion.Pages
{
    public class PanelPage : BasePage
    {
        private ILocator PanelDeGestion => Page.Locator("#app > div.oxd-layout.orangehrm-upgrade-layout > div.oxd-layout-navigation > aside > nav > div.oxd-sidepanel-body > ul > li:nth-child(8) > a");

        public PanelPage(IPage page) : base(page){}

        /// <summary>
        /// Esperar que el Dashboard o panel esté visible y cargado.
        /// </summary>
        public async Task<bool> PanelEsVisible()
        {
            
            try
            {
                await PanelDeGestion.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 5000 });
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}