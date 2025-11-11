using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Playwright;
using System.Threading.Tasks;
using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;

namespace C__Playwright_Test_Project.Driver
{
    public class BrowserFactory : IAsyncLifetime
    {
        protected IPage Page;
        protected IBrowser Browser;
        private IPlaywright _playwright;
        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 1000
            });
            var context = await Browser.NewContextAsync();
            Page = await context.NewPageAsync();
        }

        public async Task DisposeAsync()
        {
            await Browser.CloseAsync();
            _playwright.Dispose();
        }
    }
}
