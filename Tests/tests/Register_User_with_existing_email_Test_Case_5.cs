using C__Playwright_Test_Project.Driver;
using System.Threading.Tasks;
using Xunit;
using Allure.Xunit;
using Allure.Xunit.Attributes;
using C__Playwright_Test_Project.Data.data_Registration;
using Microsoft.Playwright;

namespace C__Playwright_Test_Project.Tests.tests
{
    public class Register_User_with_existing_email_Test_Case_5 : BrowserFactory
    {
        [AllureFeature("Login User with existig email")]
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
            Assert.True(await RegistrationData.NewUserSignupHeader.IsVisibleAsync());


            // Enter name and email for signup
            await RegistrationData.EnterUsername("George20");
            await RegistrationData.EnterEmail("George20@gmail.com");
            // Click login button
            // Submit signup form
            await RegistrationData.ClickSignupButton();

            var errorMessage = Page.Locator("p[style='color: red;']").Filter(new() 
            { HasTextString = "Email Address already exist!" });
            Assert.True(await errorMessage.IsVisibleAsync());

        }
    }
}
