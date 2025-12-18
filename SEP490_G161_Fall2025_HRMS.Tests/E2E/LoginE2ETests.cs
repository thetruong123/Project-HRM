using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;

namespace SEP490_G161_Fall2025_HRMS.Tests.E2E;

public class LoginE2ETests : PageTest
{
    // Note: To run this test, the web application must be running.
    // Update the URL to match your local development environment.
    private const string BaseUrl = "https://localhost:7275";

    [Fact]
    public async Task Login_WithInvalidCredentials_ShowsErrorMessage()
    {
        // 1. Đi tới trang chủ (vì route mặc định của bạn là Login)
        await Page.GotoAsync(BaseUrl);

        await Page.FillAsync("#floatingInput", "invalid@example.com");
        await Page.FillAsync("#floatingPassword", "WrongPassword123!");
        await Page.ClickAsync("button[type='submit']");

        // 2. Sửa lại chỗ này: Kiểm tra URL là BaseUrl (trang chủ) 
        // thay vì bắt buộc phải có /Auth/Login
        await Expect(Page).ToHaveURLAsync(BaseUrl);

        // 3. Kiểm tra thông báo lỗi có hiện ra không
        var alert = Page.Locator(".custom-alert");
        await Expect(alert).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Login_Page_HasCorrectTitle()
    {
        await Page.GotoAsync($"{BaseUrl}/Auth/Login");
        await Expect(Page).ToHaveTitleAsync("Đăng nhập - HRMS VMED");
    }
}

