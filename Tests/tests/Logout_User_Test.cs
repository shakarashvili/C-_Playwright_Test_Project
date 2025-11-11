using C__Playwright_Test_Project.Driver;
using System.Threading.Tasks;
using Xunit;
using Allure.Xunit;
using Allure.Xunit.Attributes;
using C__Playwright_Test_Project.Data.data_Registration;
using Microsoft.Playwright;

namespace C__Playwright_Test_Project.Tests.Test_registration
{
    public class Logout_User_Test : BrowserFactory
    {
        [AllureFeature("Logout User")]
        [Trait("Category", "Logout")]
        [Fact]
        public async Task TestLogout()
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

            // Verify user is logged in
            await RegistrationData.VerifyLoggedInAsUsernameVisible();

            // ✅ Correct way to call the logout method
            await LogincorrectData.ClickLogoutIconAsync();

            // Optionally you could now check that login header is visible again
            Assert.True(await LogincorrectData.IsLoginHeaderVisibleAsync());
        }
    }
}
