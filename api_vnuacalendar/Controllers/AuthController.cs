using Microsoft.AspNetCore.Mvc;
using Microsoft.Playwright;

namespace api_vnuacalendar.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : Controller
    {
        [HttpGet("login")]
        public async Task<ActionResult<String>> Login()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            var page = await browser.NewPageAsync();
            await page.GotoAsync("https://vnua.edu.vn");

            var title = await page.TitleAsync();

            return Ok(title);
        }
    }
}
