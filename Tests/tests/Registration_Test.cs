using C__Playwright_Test_Project.Driver;
using System.Threading.Tasks;
using Xunit;
using Allure.Xunit;
using Allure.Xunit.Attributes;
using C__Playwright_Test_Project.Data.data_Registration;
using Microsoft.Playwright;

namespace C__Playwright_Test_Project.Tests.Test_registration
{
    public class Registration_Test : BrowserFactory
    {
        [AllureSuite("User Registration")]
        [AllureFeature("Create Account")]
        [AllureStory("Valid Data Registration")]
        [Trait("Category", "Registration")]
        [Fact]
        public async Task TestRegistration()
        {
            try
            {
                
            

            var RegistrationData = new Registration_Data(Page);

            // Navigate to website
            await Page.GotoAsync("https://www.automationexercise.com/");
            Assert.True(await RegistrationData.logo.IsVisibleAsync());

            // Go to Signup/Login
            await RegistrationData.ClickSignupLoginLink();
            Assert.True(await RegistrationData.NewUserSignupHeader.IsVisibleAsync());

            // Wait for signup name field to be visible
            await RegistrationData._signupNameInput.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });

            // Enter name and email for signup
            await RegistrationData.EnterUsername("George20");
            await RegistrationData.EnterEmail("George20@gmail.com");

            // Submit signup form
            await RegistrationData.ClickSignupButton();

            // Wait for "Enter Account Information" header
            Assert.True(await RegistrationData.IsEnterAccountInfoHeaderVisibleAsync());

            // Fill out account information
            await RegistrationData.ClickTitleMrRadioAsync();
            await RegistrationData.EnterPasswordAsync("123123");
            await RegistrationData.SelectDay24Async();
            await RegistrationData.SelectMonthMayAsync();
            await RegistrationData.SelectYear1994Async();
            await RegistrationData.ClickNewsletterCheckboxAsync();
            await RegistrationData.ClickOptinCheckboxAsync();

            // Wait for Address Information section
            Assert.True(await RegistrationData.IsAddressInformationVisibleAsync());

            // Fill address details
            await RegistrationData.EnterFirstNameAsync("Georgee");
            await RegistrationData.EnterLastNameAsync("Shkarashvilii");
            await RegistrationData.EnterCompanyAsync("MyCompany LLC");
            await RegistrationData.EnterAddressAsync("123 Main Street");
            await RegistrationData.EnterAddress2Async("Apartment 45");
            await RegistrationData.SelectAustraliaAsync();
            await RegistrationData.EnterStateAsync("New South Wales");
            await RegistrationData.EnterCityAsync("Sydney");
            await RegistrationData.EnterZipCodeAsync("2000");
            await RegistrationData.EnterMobileNumberAsync("+61412345678");

            // Create the account
            await RegistrationData.ClickCreateAccountButtonAsync();

            // Optional: Assert account creation success message is visible
            //Assert.True(await RegistrationData.AccountCreatedHeader.IsVisibleAsync());

            // Verify "Account Created" message is visible
            await RegistrationData.VerifyAccountCreatedIsVisibleAsync();

            // Click Continue button after account creation
            await RegistrationData.ClickContinueButtonAsync();

            // Verify user is logged in and username is visible
            await RegistrationData.VerifyLoggedInAsUsernameVisible();

            // Click "Delete Account" button
           // await RegistrationData.ClickDeleteAccountButtonAsync();

            // Verify "Account Deleted" confirmation message is visible
           // await RegistrationData.VerifyAccountDeletedAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed: {ex.Message}");
                System.Diagnostics.Debugger.Launch();  // IDE-ში გაჩერდება და შეგიძლია გადაამოწმო
                throw; // გამონაკლისის გადაგდება, რომ Xunit-ის ლოგებშიც ჩანდეს
            }
        }
    }
}

















































//using C__Playwright_Test_Project.Driver;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Threading.Tasks;
//using Xunit;
//using Allure.Xunit;
//using Allure.Xunit.Attributes;
//using C__Playwright_Test_Project.Data.data_Registration;
//using Microsoft.Playwright;

//namespace C__Playwright_Test_Project.Tests.Test_registration


//{

//    public class Registration_Test : BrowserFactory 
//    {

//        [AllureSuite("User Registration")]
//        [AllureFeature("Create Account")]
//        [AllureStory("Valid Data Registration")]
//        [Fact]
//        public async Task TestLogin()
//        {
//            var RegistrationData = new Registration_Data(Page);

//            await Page.GotoAsync("https://www.automationexercise.com/");
//            Assert.True(await RegistrationData.logo.IsVisibleAsync());
//            await RegistrationData.ClickSignupLoginLink();
//            Assert.True(await RegistrationData.NewUserSignupHeader.IsVisibleAsync());


//            await RegistrationData._signupNameInput.WaitForAsync(new LocatorWaitForOptions
//            {
//                State = WaitForSelectorState.Visible
//            });

//            await RegistrationData.EnterUsername("George25");
//            await RegistrationData.EnterEmail("George25@gmail.com");






//        }
//    }
//}
