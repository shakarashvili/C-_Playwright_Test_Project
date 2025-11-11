using C__Playwright_Test_Project.Driver;
using System.Threading.Tasks;
using Xunit;
using Allure.Xunit;
using Allure.Xunit.Attributes;
using C__Playwright_Test_Project.Data.data_Registration;
using Microsoft.Playwright;

namespace C__Playwright_Test_Project.Tests.Test_registration
{
    public class Loginwith_correct_emailandpass_Test : BrowserFactory
    {

        [AllureFeature("Login User with correct email and password")]
        [Trait("Category", "Login")]
        [Fact]
        public async Task TestLogin()
        {
            var LogincorrectData = new Loginwith_correct_emailandpass_Data(Page);
            var RegistrationData = new Registration_Data(Page);


            await Page.GotoAsync("https://www.automationexercise.com/");
            Assert.True(await RegistrationData.logo.IsVisibleAsync());

            // Go to Signup/Login
            await RegistrationData.ClickSignupLoginLink();
           


            // Verify that the login header is visible
            Assert.True(await LogincorrectData.IsLoginHeaderVisibleAsync());

            // Enter valid credentials
            await LogincorrectData.EnterEmailAsync("George20@gmail.com");
            await LogincorrectData.EnterPasswordAsync("123123");

            // Click login button
            await LogincorrectData.ClickLoginButtonAsync();

            await RegistrationData.VerifyLoggedInAsUsernameVisible();

            // Click "Delete Account" button
             await RegistrationData.ClickDeleteAccountButtonAsync();

            // Verify "Account Deleted" confirmation message is visible
             await RegistrationData.VerifyAccountDeletedAsync();

        }
    }
}
