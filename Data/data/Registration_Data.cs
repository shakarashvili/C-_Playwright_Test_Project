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
    public class Registration_Data 
    {
        private readonly IPage _page;

        public Registration_Data(IPage page)
        {
            _page = page;
        }

        //Locators 

        public ILocator logo => _page.Locator("img[alt='Website for automation practice']");
        public ILocator SignupLoginLink => _page.Locator("a[href='/login']");
        public ILocator NewUserSignupHeader => _page.Locator("//h2[normalize-space()='New User Signup!']");
        public ILocator _signupNameInput => _page.Locator("input[data-qa='signup-name']");
        public ILocator EmailInput => _page.Locator("input[data-qa='signup-email']");
        public ILocator SignupButton => _page.Locator("[data-qa='signup-button']");

        // Verify that 'ENTER ACCOUNT INFORMATION' is visible
        public ILocator EnterAccountInfoHeader => _page.Locator("//h2[contains(@class, 'title') and contains(@class, 'text-center')]//b[text()='Enter Account Information']");

        public ILocator _titleMrRadio => _page.Locator("input[type='radio'][name='title'][id='id_gender1'][value='Mr']");
        public ILocator PasswordInput => _page.Locator("input[data-qa='password']");
        //public ILocator DaysSelect => _page.Locator("select[data-qa='days']");
        //await DaysSelect.SelectOptionAsync("24");

        public ILocator Option24 => _page.Locator("select[data-qa='days'] option[value='24']");
        public ILocator MayOption => _page.Locator("select[data-qa='months'] option[value='5']");
        public ILocator yearOption => _page.Locator("select[data-qa='years'] option[value='1994']");
        public ILocator NewsletterCheckbox => _page.Locator("input#newsletter");
        public ILocator OptinCheckbox => _page.Locator("input#optin");
        public ILocator AddressInformation4 => _page.Locator("//h2[contains(@class, 'title') and contains(., 'Address Information')]");
        public ILocator FirstNameInput => _page.Locator("input[data-qa='first_name']");
        public ILocator LastNameInput => _page.Locator("input[data-qa='last_name']");
        public ILocator CompanyInput => _page.Locator("input[data-qa='company']");
        public ILocator AddressInput => _page.Locator("input[data-qa='address']");
        public ILocator Address2Input => _page.Locator("input[data-qa='address2']");
        public ILocator CountrySelect => _page.Locator("select[data-qa='country']");
        public ILocator StateInput => _page.Locator("input[data-qa='state']");
        public ILocator CityInput => _page.Locator("input[data-qa='city']");
        public ILocator ZipCodeInput => _page.Locator("input[data-qa='zipcode']");
        public ILocator MobileNumberInput => _page.Locator("input[data-qa='mobile_number']");
        public ILocator CreateAccountButton => _page.Locator("button[data-qa='create-account']");

        // Locator for "Account Created!" element
        public ILocator AccountCreatedMessage => _page.Locator("h2[data-qa='account-created']");

        public ILocator ContinueButton => _page.Locator("a[data-qa='continue-button']");

        public ILocator LoggedInAsUsername => _page.Locator("//a[contains(normalize-space(.), 'Logged in as')]");

        public ILocator DeleteAccountButton => _page.Locator("a[href='/delete_account']");

        public ILocator AccountDeletedMessage => _page.Locator("h2[data-qa='account-deleted']");


        // Actions 
        public async Task ClickSignupLoginLink()
        {
            await SignupLoginLink.ClickAsync(); 
        }

        public async Task EnterUsername(string username)
        {
            await _signupNameInput.FillAsync(username);
        }

        public async Task EnterEmail(string username)
        {
            await EmailInput.FillAsync(username);
        }

        public async Task ClickSignupButton()
        {
            await SignupButton.ClickAsync();
        }

        // აქედან გააგრძელე 
        // Checks whether the "Enter Account Information" header is visible on the page.
        // Returns true if visible; otherwise, false.
        public async Task<bool> IsEnterAccountInfoHeaderVisibleAsync()
        {
            return await EnterAccountInfoHeader.IsVisibleAsync();
        }

        // Clicks the "Mr" title radio button to select that gender option.
        public async Task ClickTitleMrRadioAsync()
        {
            await _titleMrRadio.ClickAsync();
        }

        // Enters the specified password into the password input field.
        public async Task EnterPasswordAsync(string password)
        {
            await PasswordInput.FillAsync(password);
        }

        // Selects the day "24" from the day dropdown list.
        public async Task SelectDay24Async()
        {
            await _page.Locator("select[data-qa='days']").SelectOptionAsync("24");
        }

        // Selects the month "May" (value "5") from the month dropdown list.
        public async Task SelectMonthMayAsync()
        {
            await _page.Locator("select[data-qa='months']").SelectOptionAsync("5");
        }

        // Selects the year "1994" from the year dropdown list.
        public async Task SelectYear1994Async()
        {
            await _page.Locator("select[data-qa='years']").SelectOptionAsync("1994");
        }

        // Clicks the newsletter subscription checkbox to toggle subscription.
        public async Task ClickNewsletterCheckboxAsync()
        {
            await NewsletterCheckbox.ClickAsync();
        }

        // Clicks the opt-in checkbox to toggle the opt-in preference.
        public async Task ClickOptinCheckboxAsync()
        {
            await OptinCheckbox.ClickAsync();
        }

        // Checks whether the "Address Information" section header is visible on the page.
        // Returns true if visible; otherwise, false.
        public async Task<bool> IsAddressInformationVisibleAsync()
        {
            return await AddressInformation4.IsVisibleAsync();
        }

        // Enters the given first name into the first name input field.
        public async Task EnterFirstNameAsync(string firstName)
        {
            await FirstNameInput.FillAsync(firstName);
        }

        // Enters the given last name into the last name input field.
        public async Task EnterLastNameAsync(string lastName)
        {
            await LastNameInput.FillAsync(lastName);
        }

        // Enters the company name into the company input field.
        public async Task EnterCompanyAsync(string companyName)
        {
            await CompanyInput.FillAsync(companyName);
        }

        // Enters the primary address into the address input field.
        public async Task EnterAddressAsync(string address)
        {
            await AddressInput.FillAsync(address);
        }

        // Enters the secondary address into the address2 input field.
        public async Task EnterAddress2Async(string address)
        {
            await Address2Input.FillAsync(address);
        }

        // Selects "Australia" from the country dropdown list.
        public async Task SelectAustraliaAsync()
        {
            await CountrySelect.SelectOptionAsync(new SelectOptionValue { Value = "Australia" });
        }

        // Enters the state into the state input field.
        public async Task EnterStateAsync(string state)
        {
            await StateInput.FillAsync(state);
        }

        // Enters the city name into the city input field.
        public async Task EnterCityAsync(string cityName)
        {
            await CityInput.FillAsync(cityName);
        }

        // Enters the ZIP code into the ZIP code input field.
        public async Task EnterZipCodeAsync(string zipcode)
        {
            await ZipCodeInput.FillAsync(zipcode);
        }

        // Enters the mobile number into the mobile number input field.
        public async Task EnterMobileNumberAsync(string mobileNumber)
        {
            await MobileNumberInput.FillAsync(mobileNumber);
        }

        // Clicks the "Create Account" button to submit the registration form.
        public async Task ClickCreateAccountButtonAsync()
        {
            await CreateAccountButton.ClickAsync();
        }


        //

        public async Task VerifyAccountCreatedIsVisibleAsync()
        {
            await Assertions.Expect(AccountCreatedMessage).ToBeVisibleAsync();
        }

        public async Task ClickContinueButtonAsync()
        {
            await ContinueButton.ClickAsync();
        }

        public async Task VerifyLoggedInAsUsernameVisible()
        {
            await Assertions.Expect(LoggedInAsUsername).ToBeVisibleAsync();
        }

        public async Task ClickDeleteAccountButtonAsync()
        {
            await DeleteAccountButton.ClickAsync();
        }

        public async Task VerifyAccountDeletedAsync()
        {
            await Assertions.Expect(AccountDeletedMessage).ToBeVisibleAsync();
        }

    }

} 

