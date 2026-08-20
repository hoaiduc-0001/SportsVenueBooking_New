using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FootballFieldBooking_New.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Email là b?t bu?c")]
            [EmailAddress(ErrorMessage = "Email không h?p l?")]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required(ErrorMessage = "M?t kh?u là b?t bu?c")]
            [StringLength(100, ErrorMessage = "{0} ph?i có ít nh?t {2} và t?i ?a {1} ký t?.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "M?t kh?u")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Xác nh?n m?t kh?u")]
            [Compare("Password", ErrorMessage = "M?t kh?u và xác nh?n m?t kh?u không kh?p.")]
            public string ConfirmPassword { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                var user = new IdentityUser 
                { 
                    UserName = Input.Email, 
                    Email = Input.Email,
                    EmailConfirmed = true // Auto confirm for demo
                };

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    // Add to Customer role by default
                    await _userManager.AddToRoleAsync(user, "Customer");

                    // Auto sign in
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    
                    _logger.LogInformation("User created and signed in.");
                    return LocalRedirect(returnUrl);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
