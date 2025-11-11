using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Allure.Xunit;
using Allure.Xunit.Attributes;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace C__Playwright_Test_Project.Data.data_Registration
{
    public  class Loginwith_correct_emailandpass_Data
    {

        private readonly IPage _page;

        public Loginwith_correct_emailandpass_Data(IPage page)
        {
            _page = page;
        }

        //Locators 

        //Verify 'Login to your account' is visible
        public ILocator LoginHeader => _page.Locator("//h2[normalize-space()='Login to your account']");


        // Enter correct email address
        public ILocator EmailInput => _page.Locator("input[type='email'][data-qa='login-email']");

        //Enter correct password
        public ILocator PasswordInput => _page.Locator("input[type='password'][data-qa='login-password']");

        //Click 'login' button
        public ILocator LoginButton => _page.Locator("button[data-qa='login-button']");


        //uncorrect text 
        public ILocator erorMessage => _page.Locator("p[style*='color: red']");

        // Basic locator: the <i class="fa fa-lock"></i>
        public ILocator LogoutIcon => _page.Locator("i.fa.fa-lock");


        // Actions 
        // Wait until visible (optional scroll) then click
        public async Task ClickLogoutIconAsync(int timeoutMs = 5000)
        {
            // wait for element to be visible
            await LogoutIcon.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });

            // ensure it's in view (helps if inside scrollable container)
            await LogoutIcon.ScrollIntoViewIfNeededAsync();

            // click (use force: true only if necessary)
            await LogoutIcon.ClickAsync();
        }

        public async Task<bool> IsErrorMessageVisible()
        {
            return await erorMessage.IsVisibleAsync();
        }

        // Check if 'Login to your account' header is visible
        public async Task<bool> IsLoginHeaderVisibleAsync()
        {
            return await LoginHeader.IsVisibleAsync();
        }

        // Enter email address into the email input
        public async Task EnterEmailAsync(string email)
        {
            await EmailInput.FillAsync(email);
        }

        // Enter password into the password input
        public async Task EnterPasswordAsync(string password)
        {
            await PasswordInput.FillAsync(password);
        }

        // Click the login button
        public async Task ClickLoginButtonAsync()
        {
            await LoginButton.ClickAsync();
        }

    }
}
