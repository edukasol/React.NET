using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using React.Sample.RazorPage.Common;

namespace React.Sample.RazorPage.Pages.Account
{
    public class Login : PageModel
    {
		[BindProperty] public LoginInputModel Input { get; set; } = new LoginInputModel();
		public bool EnableLocalLogin { get; set; } = true;
		public string ForgotPasswordUrl => string.Empty;

		private IAntiforgery? _antiForgery;
		public IAntiforgery? AntiForgery => _antiForgery ??= HttpContext.GetService<IAntiforgery>();
		public string? AntiForgeryToken => AntiForgery?.GetAndStoreTokens(HttpContext)?.RequestToken;

		public async Task<IActionResult> OnGetAsync(string returnUrl, string local)
		{
			return Page();
		}

		public async Task<IActionResult> OnPostEmailAsync([FromForm, FromBody] LoginInputModel input)
		{
			var model = new UserLoginModel();

			if (this.HttpContext.Request.ContentType == "application/json")
			{
				// Handle client fetch requests
				return new JsonResult(model);
			}

			if (!string.IsNullOrEmpty(model.SSOLoginURL))
			{
				// SSO flow fallback
				return Redirect(model.SSOLoginURL);
			}
			return Page();
		}

		public async Task<IActionResult> OnPostAsync(string returnUrl)
		{
			Input.ReturnUrl ??= returnUrl;

			if (!string.IsNullOrEmpty(Input.Email) && !string.IsNullOrEmpty(Input.Password))
			{
				return Redirect(Input.ReturnUrl);
			}

			// something went wrong, show form with error
			await BuildLoginViewModelAsync(Input);
			return Page();
		}


		private async Task BuildLoginViewModelAsync(LoginInputModel model)
		{
			Input.ReturnUrl = model.ReturnUrl;
			Input.Email = model.Email;
			Input.RememberLogin = model.RememberLogin;
		}



		public class LoginInputModel
		{
			public string Email { get; set; } = string.Empty;
			public string Password { get; set; } = string.Empty;
			public bool RememberLogin { get; set; }
			public string ReturnUrl { get; set; } = string.Empty;
		}

		public class UserLoginModel
		{
			public bool HasPasswordSet { get; set; }
			public string SSOLoginURL { get; set; }
		}
	}
}
