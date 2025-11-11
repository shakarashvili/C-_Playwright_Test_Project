using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;

namespace C__Playwright_Test_Project.Data.data
{
    public class Contact_Us_Form_Data
    {
        private readonly IPage _page;

        public Contact_Us_Form_Data(IPage page)
        {
            _page = page;
        }

        // Locators
        private ILocator ContactUsLink => _page.GetByText("Contact us");
        private ILocator NameInput => _page.Locator("input[name='name']");
        private ILocator EmailInput => _page.Locator("input[name='email']");
        private ILocator SubjectInput => _page.Locator("input[name='subject']");
        private ILocator MessageInput => _page.Locator("#message");
        private ILocator UploadFile => _page.Locator("input[name='upload_file']");
        private ILocator SubmitButton => _page.Locator("input[name='submit']");
        private ILocator GetInTouchTitle => _page.GetByText("Get In Touch", new() { Exact = true });
        private ILocator SuccessMessage => _page.GetByText("Success! Your details have been submitted successfully.");
        private ILocator HomeLogo => _page.Locator("a > img");

        // Actions
        public async Task NavigateToSite()
        {
            await _page.GotoAsync("https://automationexercise.com/");
        }

        public async Task GoToContactForm()
        {
            await ContactUsLink.ClickAsync();
        }

        public async Task FillContactForm(string name, string email, string subject, string message, string filePath)
        {
            await NameInput.FillAsync(name);
            await EmailInput.FillAsync(email);
            await SubjectInput.FillAsync(subject);
            await MessageInput.FillAsync(message);
            await UploadFile.SetInputFilesAsync(filePath);
        }

        public async Task SubmitForm()
        {
            // ✅ Correct dialog handling
            _page.Dialog += async (_, dialog) =>
            {
                await dialog.AcceptAsync();
            };

            await SubmitButton.ClickAsync();
        }

        // Verifications
        public async Task VerifyGetInTouchVisible()
        {
            Assert.True(await GetInTouchTitle.IsVisibleAsync(), "'GET IN TOUCH' title should be visible.");
        }

        public async Task VerifySuccessMessageVisible()
        {
            Assert.True(await SuccessMessage.IsVisibleAsync(), "'Success! Your details have been submitted successfully.' should be visible.");
        }

        public async Task VerifyHomeLogoVisible()
        {
            Assert.True(await HomeLogo.IsVisibleAsync(), "Home page logo should be visible.");
        }
    }
}
