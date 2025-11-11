using System.Threading.Tasks;
using C__Playwright_Test_Project.Driver;
using C__Playwright_Test_Project.Data;
using Xunit;
using C__Playwright_Test_Project.Data.data;

namespace C__Playwright_Test_Project.Tests.tests
{
    public class Contact_Us_Form_Test_Case_6 : BrowserFactory
    {
        [Fact]
        public async Task Verify_Contact_Form_Submission()
        {
            var contactPage = new Contact_Us_Form_Data(Page);

            await contactPage.NavigateToSite();
            await contactPage.GoToContactForm();
            await contactPage.VerifyGetInTouchVisible();

            await contactPage.FillContactForm(
                name: "George",
                email: "George20@gmail.com",
                subject: "Test",
                message: "Test test",
                filePath: "C:\\Users\\user\\Desktop\\testqeisebi.txt"
            );

            await contactPage.SubmitForm();
            await contactPage.VerifySuccessMessageVisible();
            await contactPage.VerifyHomeLogoVisible();
        }
    }
}
